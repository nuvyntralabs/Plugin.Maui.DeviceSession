namespace Plugin.Maui.DeviceSession;

/// <summary>
/// Describes how device identity is resolved on the current target.
/// </summary>
public sealed class DeviceSessionPlatformInfo
{
	public DeviceSessionPlatformInfo(bool isSupported, string deviceIdApi, bool hasNativeDeviceId)
	{
		IsSupported = isSupported;
		DeviceIdApi = deviceIdApi;
		HasNativeDeviceId = hasNativeDeviceId;
	}

	/// <summary>
	/// Gets a value indicating whether identity and sessions are available.
	/// </summary>
	public bool IsSupported { get; }

	/// <summary>
	/// Gets the native API name, such as <c>ANDROID_ID</c> or <c>identifierForVendor</c>.
	/// </summary>
	public string DeviceIdApi { get; }

	/// <summary>
	/// Gets a value indicating whether the device id comes from the OS instead of a stored fallback GUID.
	/// </summary>
	public bool HasNativeDeviceId { get; }
}
