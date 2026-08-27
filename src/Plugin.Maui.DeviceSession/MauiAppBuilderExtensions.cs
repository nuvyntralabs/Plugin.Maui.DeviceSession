using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Hosting;
using Microsoft.Maui.LifecycleEvents;

namespace Plugin.Maui.DeviceSession;

/// <summary>
/// Registers the DeviceSession plugin with the MAUI dependency injection container.
/// </summary>
public static class MauiAppBuilderExtensions
{
	/// <summary>
	/// Adds <see cref="IDeviceSession"/> as a singleton and wires Android/iOS foreground hooks.
	/// </summary>
	/// <example>
	/// <code>
	/// builder.UseDeviceSession(options =>
	/// {
	///     options.EnableLogging = true;
	///     options.SessionTimeout = TimeSpan.FromMinutes(30);
	/// });
	/// </code>
	/// </example>
	public static MauiAppBuilder UseDeviceSession(this MauiAppBuilder builder, Action<DeviceSessionOptions>? configure = null)
	{
		ArgumentNullException.ThrowIfNull(builder);

		var options = new DeviceSessionOptions();
		configure?.Invoke(options);

		builder.Services.AddSingleton(options);
		builder.Services.AddSingleton<IDeviceSession>(services =>
		{
			options.Logger ??= CreateLoggerAdapter(services);
			var session = DeviceSession.Create(options);
			DeviceSession.SetDefault(session);
			return session;
		});
		builder.Services.AddTransient<IMauiInitializeService, DeviceSessionInitializer>();

		builder.ConfigureLifecycleEvents(events =>
		{
#if ANDROID
			events.AddAndroid(android =>
			{
				android.OnResume(_ => DeviceSession.Current.NotifyForeground());
				android.OnPause(_ => DeviceSession.Current.NotifyBackground());
			});
#elif IOS
			events.AddiOS(ios =>
			{
				ios.OnActivated(_ => DeviceSession.Current.NotifyForeground());
				ios.DidEnterBackground(_ => DeviceSession.Current.NotifyBackground());
			});
#endif
		});

		return builder;
	}

	internal static IDeviceSessionLogger? CreateLoggerAdapter(IServiceProvider serviceProvider)
	{
		var factory = serviceProvider.GetService<ILoggerFactory>();
		return factory is null ? null : new MicrosoftLoggerAdapter(factory.CreateLogger("Plugin.Maui.DeviceSession"));
	}
}
