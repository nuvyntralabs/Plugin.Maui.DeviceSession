namespace Plugin.Maui.DeviceSession;

/// <summary>
/// Entry point for the DeviceSession plugin when dependency injection is not used.
/// </summary>
public static class DeviceSession
{
	static IDeviceSession? _current;

	/// <summary>
	/// Gets the shared <see cref="IDeviceSession"/> instance.
	/// </summary>
	public static IDeviceSession Current => _current ??= Create(new DeviceSessionOptions());

	/// <summary>
	/// Creates a new instance using MAUI <c>Preferences</c>, <c>DeviceInfo</c>, and <c>AppInfo</c>.
	/// </summary>
	public static IDeviceSession Create(DeviceSessionOptions? options = null)
	{
		options ??= new DeviceSessionOptions();
		IDeviceSessionStore store = options.UseSecureStorage
			? new SecureStorageDeviceSessionStore()
			: new PreferencesDeviceSessionStore();

		return new DeviceSessionImplementation(
			options,
			store,
			SystemClock.Instance,
			new MauiAppVersionProvider(),
			new MauiHardwareInfoProvider(),
			new PlatformDeviceIdProvider());
	}

	/// <summary>
	/// Replaces the shared instance. Intended for tests and custom implementations.
	/// </summary>
	public static void SetDefault(IDeviceSession implementation) =>
		_current = implementation ?? throw new ArgumentNullException(nameof(implementation));

	internal static DeviceSessionImplementation Create(
		DeviceSessionOptions options,
		IDeviceSessionStore store,
		IClock clock,
		IAppVersionProvider appVersion,
		IHardwareInfoProvider hardware,
		IDeviceIdProvider deviceId) =>
		new(options, store, clock, appVersion, hardware, deviceId);
}
