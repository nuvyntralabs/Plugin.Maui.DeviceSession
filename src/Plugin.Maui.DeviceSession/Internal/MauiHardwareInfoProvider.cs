using Microsoft.Maui.Devices;

namespace Plugin.Maui.DeviceSession;

sealed class MauiHardwareInfoProvider : IHardwareInfoProvider
{
	public string Name => DeviceInfo.Current.Name;

	public string Manufacturer => DeviceInfo.Current.Manufacturer;

	public string Model => DeviceInfo.Current.Model;

	public string Platform => DeviceInfo.Current.Platform.ToString();

	public string Idiom => DeviceInfo.Current.Idiom.ToString();

	public string OsVersion => DeviceInfo.Current.VersionString;

	public string DeviceType => DeviceInfo.Current.DeviceType.ToString();
}
