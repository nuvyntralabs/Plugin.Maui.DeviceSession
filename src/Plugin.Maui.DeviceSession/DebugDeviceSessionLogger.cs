using System.Diagnostics;

namespace Plugin.Maui.DeviceSession;

/// <summary>
/// Writes plugin diagnostics to <see cref="Debug.WriteLine(string?)"/>.
/// </summary>
public sealed class DebugDeviceSessionLogger : IDeviceSessionLogger
{
	public void Log(DeviceSessionLogLevel level, string message, Exception? exception = null)
	{
		var line = exception is null
			? $"[DeviceSession] {level}: {message}"
			: $"[DeviceSession] {level}: {message}{Environment.NewLine}{exception}";

		Debug.WriteLine(line);
	}
}
