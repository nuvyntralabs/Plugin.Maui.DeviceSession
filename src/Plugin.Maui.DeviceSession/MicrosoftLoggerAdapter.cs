using Microsoft.Extensions.Logging;

namespace Plugin.Maui.DeviceSession;

sealed class MicrosoftLoggerAdapter(ILogger logger) : IDeviceSessionLogger
{
	public void Log(DeviceSessionLogLevel level, string message, Exception? exception = null)
	{
		logger.Log(ToLogLevel(level), exception, "{Message}", message);
	}

	static LogLevel ToLogLevel(DeviceSessionLogLevel level) => level switch
	{
		DeviceSessionLogLevel.Trace => LogLevel.Trace,
		DeviceSessionLogLevel.Debug => LogLevel.Debug,
		DeviceSessionLogLevel.Information => LogLevel.Information,
		DeviceSessionLogLevel.Warning => LogLevel.Warning,
		DeviceSessionLogLevel.Error => LogLevel.Error,
		_ => LogLevel.Information
	};
}
