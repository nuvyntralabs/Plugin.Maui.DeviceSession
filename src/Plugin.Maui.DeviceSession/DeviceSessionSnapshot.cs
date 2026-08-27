namespace Plugin.Maui.DeviceSession;

/// <summary>
/// Combined identity, installation, and session payload suitable for analytics or backend registration.
/// </summary>
public sealed class DeviceSessionSnapshot
{
	/// <summary>
	/// Gets the device identity.
	/// </summary>
	public required DeviceIdentity Identity { get; init; }

	/// <summary>
	/// Gets the installation record.
	/// </summary>
	public required InstallationInfo Installation { get; init; }

	/// <summary>
	/// Gets the current session, if one is open.
	/// </summary>
	public SessionInfo? Session { get; init; }

	/// <summary>
	/// Gets when this snapshot was captured.
	/// </summary>
	public required DateTimeOffset CapturedAt { get; init; }
}
