namespace Plugin.Maui.DeviceSession;

interface IHardwareInfoProvider
{
	string Name { get; }

	string Manufacturer { get; }

	string Model { get; }

	string Platform { get; }

	string Idiom { get; }

	string OsVersion { get; }

	string DeviceType { get; }
}
