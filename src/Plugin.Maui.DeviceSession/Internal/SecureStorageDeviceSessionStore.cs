using Microsoft.Maui.Storage;

namespace Plugin.Maui.DeviceSession;

sealed class SecureStorageDeviceSessionStore : IDeviceSessionStore
{
	const string Prefix = "plugin.maui.devicesession.";
	const string IndexKey = Prefix + "keys";

	public string? GetString(string key)
	{
		try
		{
			return SecureStorage.Default.GetAsync(Prefix + key).GetAwaiter().GetResult();
		}
		catch (Exception ex)
		{
			throw new DeviceSessionException(DeviceSessionError.StoreFailure, $"Failed to read '{key}'.", ex);
		}
	}

	public void SetString(string key, string value)
	{
		try
		{
			SecureStorage.Default.SetAsync(Prefix + key, value).GetAwaiter().GetResult();
			Track(key);
		}
		catch (Exception ex)
		{
			throw new DeviceSessionException(DeviceSessionError.StoreFailure, $"Failed to write '{key}'.", ex);
		}
	}

	public void Remove(string key)
	{
		try
		{
			SecureStorage.Default.Remove(Prefix + key);
			Untrack(key);
		}
		catch (Exception ex)
		{
			throw new DeviceSessionException(DeviceSessionError.StoreFailure, $"Failed to remove '{key}'.", ex);
		}
	}

	public void Clear()
	{
		try
		{
			foreach (var key in ReadIndex())
			{
				SecureStorage.Default.Remove(Prefix + key);
			}

			SecureStorage.Default.Remove(IndexKey);
		}
		catch (Exception ex)
		{
			throw new DeviceSessionException(DeviceSessionError.StoreFailure, "Failed to clear device session state.", ex);
		}
	}

	void Track(string key)
	{
		var keys = ReadIndex();
		if (keys.Add(key))
		{
			SecureStorage.Default.SetAsync(IndexKey, string.Join('\n', keys)).GetAwaiter().GetResult();
		}
	}

	void Untrack(string key)
	{
		var keys = ReadIndex();
		if (keys.Remove(key))
		{
			SecureStorage.Default.SetAsync(IndexKey, string.Join('\n', keys)).GetAwaiter().GetResult();
		}
	}

	HashSet<string> ReadIndex()
	{
		var raw = SecureStorage.Default.GetAsync(IndexKey).GetAwaiter().GetResult();
		if (string.IsNullOrWhiteSpace(raw))
		{
			return [];
		}

		return raw.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
			.ToHashSet(StringComparer.Ordinal);
	}
}
