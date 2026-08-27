using Microsoft.Maui.Storage;

namespace Plugin.Maui.DeviceSession;

sealed class PreferencesDeviceSessionStore : IDeviceSessionStore
{
	public const string SharedName = "plugin.maui.devicesession";

	public string? GetString(string key)
	{
		try
		{
			return Preferences.ContainsKey(key, SharedName)
				? Preferences.Get(key, default(string), SharedName)
				: null;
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
			Preferences.Set(key, value, SharedName);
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
			Preferences.Remove(key, SharedName);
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
			Preferences.Clear(SharedName);
		}
		catch (Exception ex)
		{
			throw new DeviceSessionException(DeviceSessionError.StoreFailure, "Failed to clear device session state.", ex);
		}
	}
}
