namespace Plugin.Maui.DeviceSession;

sealed class DeviceSessionImplementation : IDeviceSession
{
	readonly object _gate = new();
	readonly DeviceSessionOptions _options;
	readonly IDeviceSessionStore _store;
	readonly IClock _clock;
	readonly IAppVersionProvider _appVersion;
	readonly IHardwareInfoProvider _hardware;
	readonly IDeviceIdProvider _deviceIdProvider;

	DeviceIdentity _identity;
	InstallationInfo _installation;
	SessionInfo? _session;
	IDeviceSessionLogger? _logger;
	bool _logging;
	bool _launchCounted;

	public DeviceSessionImplementation(
		DeviceSessionOptions options,
		IDeviceSessionStore store,
		IClock clock,
		IAppVersionProvider appVersion,
		IHardwareInfoProvider hardware,
		IDeviceIdProvider deviceIdProvider)
	{
		_options = options ?? throw new ArgumentNullException(nameof(options));
		_store = store ?? throw new ArgumentNullException(nameof(store));
		_clock = clock ?? throw new ArgumentNullException(nameof(clock));
		_appVersion = appVersion ?? throw new ArgumentNullException(nameof(appVersion));
		_hardware = hardware ?? throw new ArgumentNullException(nameof(hardware));
		_deviceIdProvider = deviceIdProvider ?? throw new ArgumentNullException(nameof(deviceIdProvider));

		SessionMutation mutation = default;
		lock (_gate)
		{
			_identity = BuildIdentityLocked();
			_installation = RefreshInstallationLocked(_clock.UtcNow);

			if (_options.StartSessionOnInitialize)
				mutation = EnsureActiveSessionLocked(_clock.UtcNow);
		}

		ApplyMutation(mutation);
		Log(DeviceSessionLogLevel.Information,
			$"Initialized install={_installation.InstallationId} firstLaunch={_installation.IsFirstLaunch} updated={_installation.IsUpdated} session={_session?.SessionId ?? "none"}");
	}

	public bool IsSupported => true;

	public DeviceSessionPlatformInfo Platform => new(
		isSupported: true,
		deviceIdApi: _identity.DeviceIdSource switch
		{
			DeviceIdSource.AndroidId => "ANDROID_ID",
			DeviceIdSource.IdentifierForVendor => "identifierForVendor",
			DeviceIdSource.Fallback => "fallback",
			_ => "unknown"
		},
		hasNativeDeviceId: _identity.DeviceIdSource is DeviceIdSource.AndroidId or DeviceIdSource.IdentifierForVendor);

	public DeviceIdentity Identity
	{
		get
		{
			lock (_gate)
				return _identity;
		}
	}

	public InstallationInfo Installation
	{
		get
		{
			lock (_gate)
				return _installation;
		}
	}

	public SessionInfo? CurrentSession
	{
		get
		{
			lock (_gate)
				return _session;
		}
	}

	public DeviceSessionSnapshot Snapshot
	{
		get
		{
			lock (_gate)
			{
				return new DeviceSessionSnapshot
				{
					Identity = _identity,
					Installation = _installation,
					Session = _session,
					CapturedAt = _clock.UtcNow
				};
			}
		}
	}

	public event EventHandler<SessionStartedEventArgs>? SessionStarted;

	public event EventHandler<SessionEndedEventArgs>? SessionEnded;

	public InstallationInfo RefreshInstallation()
	{
		lock (_gate)
			return _installation = RefreshInstallationLocked(_clock.UtcNow);
	}

	public SessionInfo StartSession()
	{
		SessionInfo session;
		var started = false;

		lock (_gate)
		{
			if (_session is { IsActive: true })
				return _session;

			session = StartSessionLocked(_clock.UtcNow);
			started = true;
		}

		if (started)
			RaiseStarted(session);

		return session;
	}

	public SessionInfo? EndSession(SessionEndReason reason = SessionEndReason.Manual)
	{
		SessionInfo? ended;
		lock (_gate)
			ended = EndSessionLocked(reason, _clock.UtcNow);

		if (ended is not null)
			RaiseEnded(ended, reason);

		return ended;
	}

	public void NotifyForeground()
	{
		SessionMutation mutation;
		lock (_gate)
		{
			var now = _clock.UtcNow;
			mutation = EnsureActiveSessionLocked(now);

			if (_session is { IsActive: true })
				_session = TouchSessionLocked(_session, now);

			_store.Remove(StoreKeys.LastBackgroundAt);
		}

		ApplyMutation(mutation);
	}

	public void NotifyBackground()
	{
		lock (_gate)
		{
			var now = _clock.UtcNow;
			_store.SetDateTimeOffset(StoreKeys.LastBackgroundAt, now);

			if (_session is { IsActive: true })
				_session = TouchSessionLocked(_session, now);

			Log(DeviceSessionLogLevel.Debug, "App backgrounded.");
		}
	}

	public InstallationInfo ResetInstallation()
	{
		SessionInfo? ended;
		SessionInfo? started = null;
		InstallationInfo installation;

		lock (_gate)
		{
			var now = _clock.UtcNow;
			ended = EndSessionLocked(SessionEndReason.Reset, now);
			_store.Clear();
			_launchCounted = false;
			_identity = BuildIdentityLocked();
			installation = _installation = RefreshInstallationLocked(now);

			if (_options.StartSessionOnInitialize)
				started = StartSessionLocked(now);
		}

		if (ended is not null)
			RaiseEnded(ended, SessionEndReason.Reset);

		if (started is not null)
			RaiseStarted(started);

		Log(DeviceSessionLogLevel.Information, $"Installation reset. New install={installation.InstallationId}");
		return installation;
	}

	public void EnableLogging(bool enabled, IDeviceSessionLogger? logger = null)
	{
		lock (_gate)
		{
			_logging = enabled;
			_logger = enabled ? logger ?? _options.Logger ?? new DebugDeviceSessionLogger() : null;
		}
	}

	DeviceIdentity BuildIdentityLocked()
	{
		var source = _deviceIdProvider.Source;
		var deviceId = Normalize(_deviceIdProvider.GetDeviceId());

		if (string.IsNullOrEmpty(deviceId))
		{
			deviceId = Normalize(_store.GetString(StoreKeys.FallbackDeviceId)) ?? NewId();
			_store.SetString(StoreKeys.FallbackDeviceId, deviceId);
			source = DeviceIdSource.Fallback;
		}

		return new DeviceIdentity
		{
			DeviceId = deviceId,
			DeviceIdSource = source,
			Platform = _hardware.Platform,
			Name = _hardware.Name,
			Manufacturer = _hardware.Manufacturer,
			Model = _hardware.Model,
			Idiom = _hardware.Idiom,
			OsVersion = _hardware.OsVersion,
			DeviceType = _hardware.DeviceType
		};
	}

	InstallationInfo RefreshInstallationLocked(DateTimeOffset now)
	{
		var currentVersion = string.IsNullOrWhiteSpace(_appVersion.Version) ? "0.0" : _appVersion.Version.Trim();
		var currentBuild = _appVersion.Build?.Trim() ?? string.Empty;
		var installationId = Normalize(_store.GetString(StoreKeys.InstallationId));
		var isFirstLaunch = false;
		var isFirstLaunchForVersion = false;
		var isUpdated = false;
		string? previousVersion = Normalize(_store.GetString(StoreKeys.PreviousAppVersion));
		var lastUpdatedAt = _store.GetDateTimeOffset(StoreKeys.LastUpdatedAt);
		DateTimeOffset firstInstalledAt;
		string installedAppVersion;
		int launchCount;

		if (string.IsNullOrEmpty(installationId))
		{
			installationId = NewId();
			firstInstalledAt = now;
			installedAppVersion = currentVersion;
			launchCount = 1;
			isFirstLaunch = true;
			isFirstLaunchForVersion = true;

			_store.SetString(StoreKeys.InstallationId, installationId);
			_store.SetDateTimeOffset(StoreKeys.FirstInstalledAt, firstInstalledAt);
			_store.SetString(StoreKeys.InstalledAppVersion, installedAppVersion);
			_store.SetInt32(StoreKeys.LaunchCount, launchCount);
			_launchCounted = true;
		}
		else
		{
			firstInstalledAt = _store.GetDateTimeOffset(StoreKeys.FirstInstalledAt) ?? now;
			installedAppVersion = Normalize(_store.GetString(StoreKeys.InstalledAppVersion)) ?? currentVersion;
			launchCount = _store.GetInt32(StoreKeys.LaunchCount);

			if (!_launchCounted)
			{
				launchCount = Math.Max(launchCount, 0) + 1;
				_store.SetInt32(StoreKeys.LaunchCount, launchCount);
				_launchCounted = true;

				var lastVersion = Normalize(_store.GetString(StoreKeys.LastAppVersion));
				if (!string.IsNullOrEmpty(lastVersion) && !string.Equals(lastVersion, currentVersion, StringComparison.Ordinal))
				{
					isUpdated = true;
					isFirstLaunchForVersion = true;
					previousVersion = lastVersion;
					lastUpdatedAt = now;
					_store.SetString(StoreKeys.PreviousAppVersion, previousVersion);
					_store.SetDateTimeOffset(StoreKeys.LastUpdatedAt, now);
				}
				else if (string.IsNullOrEmpty(lastVersion))
				{
					isFirstLaunchForVersion = true;
				}
			}
			else
			{
				isFirstLaunch = _installation.IsFirstLaunch;
				isFirstLaunchForVersion = _installation.IsFirstLaunchForCurrentVersion;
				isUpdated = _installation.IsUpdated;
				previousVersion = _installation.PreviousAppVersion;
				lastUpdatedAt = _installation.LastUpdatedAt;
			}
		}

		_store.SetString(StoreKeys.LastAppVersion, currentVersion);
		_store.SetDateTimeOffset(StoreKeys.LastLaunchedAt, now);

		return new InstallationInfo
		{
			InstallationId = installationId,
			FirstInstalledAt = firstInstalledAt,
			InstalledAppVersion = installedAppVersion,
			CurrentAppVersion = currentVersion,
			CurrentAppBuild = currentBuild,
			PreviousAppVersion = previousVersion,
			LaunchCount = launchCount,
			SessionCount = _store.GetInt32(StoreKeys.SessionCount),
			IsFirstLaunch = isFirstLaunch,
			IsFirstLaunchForCurrentVersion = isFirstLaunchForVersion,
			IsUpdated = isUpdated,
			LastLaunchedAt = now,
			LastUpdatedAt = lastUpdatedAt
		};
	}

	SessionMutation EnsureActiveSessionLocked(DateTimeOffset now)
	{
		if (_session is { IsActive: true })
		{
			if (!HasTimedOutLocked(now))
				return default;

			var ended = EndSessionLocked(SessionEndReason.Timeout, now);
			var started = StartSessionLocked(now);
			return new SessionMutation(ended, SessionEndReason.Timeout, started);
		}

		if (_options.ResumeSessionAcrossProcessRestarts && TryResumeSessionLocked(now))
			return default;

		return new SessionMutation(null, SessionEndReason.Manual, StartSessionLocked(now));
	}

	void ApplyMutation(SessionMutation mutation)
	{
		if (mutation.Ended is not null)
			RaiseEnded(mutation.Ended, mutation.EndReason);

		if (mutation.Started is not null)
			RaiseStarted(mutation.Started);
	}

	readonly record struct SessionMutation(SessionInfo? Ended, SessionEndReason EndReason, SessionInfo? Started);

	bool TryResumeSessionLocked(DateTimeOffset now)
	{
		var sessionId = Normalize(_store.GetString(StoreKeys.CurrentSessionId));
		if (string.IsNullOrEmpty(sessionId))
			return false;

		if (HasTimedOutLocked(now))
		{
			ClearPersistedSessionLocked();
			return false;
		}

		var startedAt = _store.GetDateTimeOffset(StoreKeys.CurrentSessionStartedAt) ?? now;
		var lastActivity = _store.GetDateTimeOffset(StoreKeys.LastActivityAt) ?? now;
		var number = _store.GetInt32(StoreKeys.CurrentSessionNumber, 1);

		_session = new SessionInfo
		{
			SessionId = sessionId,
			SessionNumber = number,
			StartedAt = startedAt,
			LastActivityAt = lastActivity
		};

		_session = TouchSessionLocked(_session, now);
		Log(DeviceSessionLogLevel.Debug, $"Resumed session {sessionId} #{number}");
		return true;
	}

	SessionInfo StartSessionLocked(DateTimeOffset now)
	{
		var number = _store.GetInt32(StoreKeys.SessionCount) + 1;
		var session = new SessionInfo
		{
			SessionId = NewId(),
			SessionNumber = number,
			StartedAt = now,
			LastActivityAt = now
		};

		_store.SetInt32(StoreKeys.SessionCount, number);
		_store.SetString(StoreKeys.CurrentSessionId, session.SessionId);
		_store.SetDateTimeOffset(StoreKeys.CurrentSessionStartedAt, session.StartedAt);
		_store.SetInt32(StoreKeys.CurrentSessionNumber, number);
		_store.SetDateTimeOffset(StoreKeys.LastActivityAt, now);
		_store.Remove(StoreKeys.LastBackgroundAt);

		_session = session;
		_installation = _installation with { SessionCount = number };

		Log(DeviceSessionLogLevel.Information, $"Session started {session.SessionId} #{number}");
		return session;
	}

	SessionInfo? EndSessionLocked(SessionEndReason reason, DateTimeOffset now)
	{
		if (_session is not { IsActive: true } active)
			return null;

		var ended = new SessionInfo
		{
			SessionId = active.SessionId,
			SessionNumber = active.SessionNumber,
			StartedAt = active.StartedAt,
			LastActivityAt = now,
			EndedAt = now
		};

		_session = null;
		ClearPersistedSessionLocked();
		Log(DeviceSessionLogLevel.Information, $"Session ended {ended.SessionId} ({reason})");
		return ended;
	}

	SessionInfo TouchSessionLocked(SessionInfo session, DateTimeOffset now)
	{
		var touched = new SessionInfo
		{
			SessionId = session.SessionId,
			SessionNumber = session.SessionNumber,
			StartedAt = session.StartedAt,
			LastActivityAt = now,
			EndedAt = session.EndedAt
		};

		_store.SetDateTimeOffset(StoreKeys.LastActivityAt, now);
		return touched;
	}

	void ClearPersistedSessionLocked()
	{
		_store.Remove(StoreKeys.CurrentSessionId);
		_store.Remove(StoreKeys.CurrentSessionStartedAt);
		_store.Remove(StoreKeys.CurrentSessionNumber);
		_store.Remove(StoreKeys.LastActivityAt);
		_store.Remove(StoreKeys.LastBackgroundAt);
	}

	bool HasTimedOutLocked(DateTimeOffset now)
	{
		var reference = _store.GetDateTimeOffset(StoreKeys.LastBackgroundAt)
			?? _store.GetDateTimeOffset(StoreKeys.LastActivityAt)
			?? _session?.LastActivityAt
			?? _session?.StartedAt;

		return reference is { } value && now - value > _options.SessionTimeout;
	}

	void RaiseStarted(SessionInfo session) =>
		SessionStarted?.Invoke(this, new SessionStartedEventArgs(session));

	void RaiseEnded(SessionInfo session, SessionEndReason reason) =>
		SessionEnded?.Invoke(this, new SessionEndedEventArgs(session, reason));

	void Log(DeviceSessionLogLevel level, string message)
	{
		if (!_logging)
			return;

		try
		{
			_logger?.Log(level, message);
		}
		catch
		{
			// Logging must never break identity or session tracking.
		}
	}

	static string NewId() => Guid.NewGuid().ToString("D");

	static string? Normalize(string? value) =>
		string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
