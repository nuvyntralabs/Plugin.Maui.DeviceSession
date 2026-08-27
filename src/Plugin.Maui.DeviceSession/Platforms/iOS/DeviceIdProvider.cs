using UIKit;

namespace Plugin.Maui.DeviceSession;

sealed class PlatformDeviceIdProvider : IDeviceIdProvider
{
	public DeviceIdSource Source => DeviceIdSource.IdentifierForVendor;

	public string? GetDeviceId() =>
		UIDevice.CurrentDevice.IdentifierForVendor?.AsString();
}
