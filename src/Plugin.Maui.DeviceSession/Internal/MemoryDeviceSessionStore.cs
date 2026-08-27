namespace Plugin.Maui.DeviceSession;

sealed class MemoryDeviceSessionStore : IDeviceSessionStore
{
	readonly Dictionary<string, string> _values = new(StringComparer.Ordinal);

	public string? GetString(string key) =>
		_values.TryGetValue(key, out var value) ? value : null;

	public void SetString(string key, string value) => _values[key] = value;

	public void Remove(string key) => _values.Remove(key);

	public void Clear() => _values.Clear();
}
