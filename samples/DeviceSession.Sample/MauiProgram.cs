using Microsoft.Extensions.Logging;
using Plugin.Maui.DeviceSession;

namespace DeviceSession.Sample;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseDeviceSession(options =>
			{
				options.EnableLogging = true;
				options.SessionTimeout = TimeSpan.FromMinutes(30);
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
