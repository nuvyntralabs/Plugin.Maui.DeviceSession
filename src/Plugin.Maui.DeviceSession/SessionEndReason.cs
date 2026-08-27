namespace Plugin.Maui.DeviceSession;

/// <summary>
/// Why an open session was closed.
/// </summary>
public enum SessionEndReason
{
	/// <summary>
	/// <see cref="IDeviceSession.EndSession"/> was called.
	/// </summary>
	Manual = 0,

	/// <summary>
	/// The app stayed in the background longer than <see cref="DeviceSessionOptions.SessionTimeout"/>.
	/// </summary>
	Timeout = 1,

	/// <summary>
	/// Installation state was reset.
	/// </summary>
	Reset = 2
}
