using System.Globalization;

namespace Plugin.Maui.DeviceSession;

static class StoreExtensions
{
	public static int GetInt32(this IDeviceSessionStore store, string key, int defaultValue = 0)
	{
		var raw = store.GetString(key);
		return int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
			? value
			: defaultValue;
	}

	public static void SetInt32(this IDeviceSessionStore store, string key, int value) =>
		store.SetString(key, value.ToString(CultureInfo.InvariantCulture));

	public static DateTimeOffset? GetDateTimeOffset(this IDeviceSessionStore store, string key)
	{
		var raw = store.GetString(key);
		return DateTimeOffset.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var value)
			? value
			: null;
	}

	public static void SetDateTimeOffset(this IDeviceSessionStore store, string key, DateTimeOffset value) =>
		store.SetString(key, value.ToString("o", CultureInfo.InvariantCulture));
}
