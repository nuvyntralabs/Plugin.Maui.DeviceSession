namespace Plugin.Maui.DeviceSession;

interface IAppVersionProvider
{
	string Version { get; }

	string Build { get; }
}
