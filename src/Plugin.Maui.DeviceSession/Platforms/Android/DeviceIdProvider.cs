using Android.Provider;
using AndroidApp = Android.App.Application;

namespace Plugin.Maui.DeviceSession;

sealed class PlatformDeviceIdProvider : IDeviceIdProvider
{
	public DeviceIdSource Source => DeviceIdSource.AndroidId;

	public string? GetDeviceId()
	{
		var resolver = AndroidApp.Context?.ContentResolver;
		return resolver is null ? null : Settings.Secure.GetString(resolver, Settings.Secure.AndroidId);
	}
}
