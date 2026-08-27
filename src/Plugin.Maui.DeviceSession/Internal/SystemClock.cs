namespace Plugin.Maui.DeviceSession;

sealed class SystemClock : IClock
{
	public static SystemClock Instance { get; } = new();

	public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
