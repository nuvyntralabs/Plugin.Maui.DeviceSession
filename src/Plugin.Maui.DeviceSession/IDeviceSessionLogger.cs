namespace Plugin.Maui.DeviceSession;

/// <summary>
/// Receives diagnostic messages from the DeviceSession plugin.
/// </summary>
public interface IDeviceSessionLogger
{
	void Log(DeviceSessionLogLevel level, string message, Exception? exception = null);
}
