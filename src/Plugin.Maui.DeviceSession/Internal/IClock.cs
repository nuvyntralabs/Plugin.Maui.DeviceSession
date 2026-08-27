namespace Plugin.Maui.DeviceSession;

interface IClock
{
	DateTimeOffset UtcNow { get; }
}
