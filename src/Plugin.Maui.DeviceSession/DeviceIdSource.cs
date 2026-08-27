namespace Plugin.Maui.DeviceSession;

/// <summary>
/// Identifies the source of <see cref="DeviceIdentity.DeviceId"/>.
/// </summary>
public enum DeviceIdSource
{
	/// <summary>
	/// Source could not be determined.
	/// </summary>
	Unknown = 0,

	/// <summary>
	/// Android <c>Settings.Secure.ANDROID_ID</c>.
	/// </summary>
	AndroidId = 1,

	/// <summary>
	/// iOS <c>UIDevice.IdentifierForVendor</c>.
	/// </summary>
	IdentifierForVendor = 2,

	/// <summary>
	/// A plugin-generated GUID persisted for this install. Used when no native id is available.
	/// </summary>
	Fallback = 3
}
