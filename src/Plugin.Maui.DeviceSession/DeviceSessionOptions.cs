namespace Plugin.Maui.DeviceSession;

/// <summary>
/// Shared configuration applied when the plugin is registered with <c>UseDeviceSession</c>.
/// </summary>
public sealed class DeviceSessionOptions
{
	/// <summary>
	/// Default background timeout used by analytics-style session rotation (30 minutes).
	/// </summary>
	public static readonly TimeSpan DefaultSessionTimeout = TimeSpan.FromMinutes(30);

	TimeSpan _sessionTimeout = DefaultSessionTimeout;

	/// <summary>
	/// Gets or sets a value indicating whether plugin logging starts enabled.
	/// </summary>
	public bool EnableLogging { get; set; }

	/// <summary>
	/// Gets or sets a custom logger. When <c>null</c>, the plugin uses Microsoft.Extensions.Logging if available, otherwise a debug logger.
	/// </summary>
	public IDeviceSessionLogger? Logger { get; set; }

	/// <summary>
	/// Gets or sets how long the app may stay in the background before the next foreground starts a new session.
	/// Must be greater than zero. Default is 30 minutes.
	/// </summary>
	public TimeSpan SessionTimeout
	{
		get => _sessionTimeout;
		set
		{
			if (value <= TimeSpan.Zero)
				throw new ArgumentOutOfRangeException(nameof(value), "SessionTimeout must be greater than zero.");

			_sessionTimeout = value;
		}
	}

	/// <summary>
	/// Gets or sets a value indicating whether a session is opened when the plugin is constructed.
	/// Default is <c>true</c>.
	/// </summary>
	public bool StartSessionOnInitialize { get; set; } = true;

	/// <summary>
	/// Gets or sets a value indicating whether a session stored from a previous process is resumed
	/// when the last background/activity time is still inside <see cref="SessionTimeout"/>.
	/// Default is <c>true</c>.
	/// </summary>
	public bool ResumeSessionAcrossProcessRestarts { get; set; } = true;

	/// <summary>
	/// When <c>true</c>, identifiers are stored in MAUI <c>SecureStorage</c> instead of
	/// <c>Preferences</c>. Default is <c>false</c>. Use this for high-assurance apps;
	/// identifiers are still not secrets, but they are harder to tamper with.
	/// </summary>
	public bool UseSecureStorage { get; set; }
}
