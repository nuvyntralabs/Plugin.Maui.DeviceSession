namespace Plugin.Maui.DeviceSession;

interface IDeviceIdProvider
{
	DeviceIdSource Source { get; }

	string? GetDeviceId();
}
