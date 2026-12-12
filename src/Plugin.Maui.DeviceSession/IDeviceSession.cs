namespace Plugin.Maui.DeviceSession;

/// <summary>
/// Device identity plus app installation and session management.
/// </summary>
public interface IDeviceSession
{
	/// <summary>
	/// Gets a value indicating whether the plugin can resolve identity and sessions on this target.
	/// Always <c>true</c> for Android, iOS, and the shared <c>net11.0</c> surface.
	/// </summary>
	bool IsSupported { get; }

	/// <summary>
	/// Gets the native device-id API used on this platform.
	/// </summary>
	DeviceSessionPlatformInfo Platform { get; }

	/// <summary>
	/// Gets the hardware/vendor identity for this device.
	/// </summary>
	DeviceIdentity Identity { get; }

	/// <summary>
	/// Gets the current app-install record (survives updates, resets on uninstall or data clear).
	/// </summary>
	InstallationInfo Installation { get; }

	/// <summary>
	/// Gets the active session, or <c>null</c> when no session is open.
	/// </summary>
	SessionInfo? CurrentSession { get; }

	/// <summary>
	/// Gets a point-in-time payload of identity, installation, and session.
	/// </summary>
	DeviceSessionSnapshot Snapshot { get; }

	/// <summary>
	/// Raised after a session becomes active.
	/// </summary>
	event EventHandler<SessionStartedEventArgs>? SessionStarted;

	/// <summary>
	/// Raised after a session is closed.
	/// </summary>
	event EventHandler<SessionEndedEventArgs>? SessionEnded;

	/// <summary>
	/// Recomputes installation flags (first launch, update) from the current app version.
	/// Launch count increments once per process.
	/// </summary>
	InstallationInfo RefreshInstallation();

	/// <summary>
	/// Starts a session if none is active. Returns the current session otherwise.
	/// </summary>
	SessionInfo StartSession();

	/// <summary>
	/// Ends the current session. Returns <c>null</c> when nothing was active.
	/// </summary>
	SessionInfo? EndSession(SessionEndReason reason = SessionEndReason.Manual);

	/// <summary>
	/// Called when the app returns to the foreground. Rotates the session when the timeout elapsed.
	/// </summary>
	void NotifyForeground();

	/// <summary>
	/// Called when the app moves to the background. Does not end the session.
	/// </summary>
	void NotifyBackground();

	/// <summary>
	/// Clears persisted installation and session state and creates a new install record.
	/// Native device IDs are unchanged.
	/// </summary>
	InstallationInfo ResetInstallation();

	/// <summary>
	/// Enables or disables plugin diagnostics.
	/// </summary>
	void EnableLogging(bool enabled, IDeviceSessionLogger? logger = null);
}
