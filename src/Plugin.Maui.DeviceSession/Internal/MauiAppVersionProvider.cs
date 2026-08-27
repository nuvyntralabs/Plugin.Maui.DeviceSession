using Microsoft.Maui.ApplicationModel;

namespace Plugin.Maui.DeviceSession;

sealed class MauiAppVersionProvider : IAppVersionProvider
{
	public string Version => AppInfo.Current.VersionString;

	public string Build => AppInfo.Current.BuildString;
}
