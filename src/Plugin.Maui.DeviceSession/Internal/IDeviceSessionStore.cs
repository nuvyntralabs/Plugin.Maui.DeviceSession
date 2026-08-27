namespace Plugin.Maui.DeviceSession;

interface IDeviceSessionStore
{
	string? GetString(string key);

	void SetString(string key, string value);

	void Remove(string key);

	void Clear();
}
