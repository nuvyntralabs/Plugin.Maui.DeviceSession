#if !ANDROID && !IOS
namespace Plugin.Maui.DeviceSession;

sealed class PlatformDeviceIdProvider : IDeviceIdProvider
{
	public DeviceIdSource Source => DeviceIdSource.Fallback;

	public string? GetDeviceId() => null;
}
#endif
