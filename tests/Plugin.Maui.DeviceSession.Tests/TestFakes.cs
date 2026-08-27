namespace Plugin.Maui.DeviceSession.Tests;

sealed class FakeClock : IClock
{
	public DateTimeOffset UtcNow { get; set; } = new(2026, 8, 27, 10, 0, 0, TimeSpan.Zero);

	public void Advance(TimeSpan duration) => UtcNow += duration;
}

sealed class FakeAppVersion : IAppVersionProvider
{
	public string Version { get; set; } = "1.0.0";

	public string Build { get; set; } = "1";
}

sealed class FakeHardware : IHardwareInfoProvider
{
	public string Name { get; set; } = "Pixel 8";

	public string Manufacturer { get; set; } = "Google";

	public string Model { get; set; } = "husky";

	public string Platform { get; set; } = "Android";

	public string Idiom { get; set; } = "Phone";

	public string OsVersion { get; set; } = "15";

	public string DeviceType { get; set; } = "Physical";
}

sealed class FakeDeviceId : IDeviceIdProvider
{
	public DeviceIdSource Source { get; set; } = DeviceIdSource.AndroidId;

	public string? DeviceId { get; set; } = "android-device-abc";

	public string? GetDeviceId() => DeviceId;
}

static class SessionHarness
{
	public static DeviceSessionImplementation Create(
		IDeviceSessionStore? store = null,
		FakeClock? clock = null,
		FakeAppVersion? version = null,
		FakeHardware? hardware = null,
		FakeDeviceId? deviceId = null,
		Action<DeviceSessionOptions>? configure = null)
	{
		var options = new DeviceSessionOptions();
		configure?.Invoke(options);

		return DeviceSession.Create(
			options,
			store ?? new MemoryDeviceSessionStore(),
			clock ?? new FakeClock(),
			version ?? new FakeAppVersion(),
			hardware ?? new FakeHardware(),
			deviceId ?? new FakeDeviceId());
	}
}
