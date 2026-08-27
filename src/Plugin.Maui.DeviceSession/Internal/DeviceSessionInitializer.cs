using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Hosting;

namespace Plugin.Maui.DeviceSession;

sealed class DeviceSessionInitializer : IMauiInitializeService
{
	public void Initialize(IServiceProvider services)
	{
		var options = services.GetService<DeviceSessionOptions>() ?? new DeviceSessionOptions();
		var session = services.GetService<IDeviceSession>() ?? DeviceSession.Current;

		if (options.EnableLogging)
		{
			var logger = options.Logger
				?? MauiAppBuilderExtensions.CreateLoggerAdapter(services)
				?? new DebugDeviceSessionLogger();
			session.EnableLogging(true, logger);
		}
	}
}
