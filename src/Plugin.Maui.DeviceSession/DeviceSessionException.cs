namespace Plugin.Maui.DeviceSession;

/// <summary>
/// Thrown when device identity or session state cannot be read or updated.
/// </summary>
public sealed class DeviceSessionException : Exception
{
	public DeviceSessionException(DeviceSessionError error, string message, Exception? innerException = null)
		: base(message, innerException)
	{
		Error = error;
	}

	public DeviceSessionError Error { get; }
}
