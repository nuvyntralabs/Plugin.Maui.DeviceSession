namespace Plugin.Maui.DeviceSession;

/// <summary>
/// Stable-enough device identity for analytics, support, and install binding.
/// </summary>
public sealed class DeviceIdentity
{
	/// <summary>
	/// Gets the platform device identifier.
	/// Android uses <c>ANDROID_ID</c>. iOS uses <c>identifierForVendor</c>.
	/// The shared <c>net11.0</c> target persists a fallback GUID.
	/// </summary>
	public required string DeviceId { get; init; }

	/// <summary>
	/// Gets which API produced <see cref="DeviceId"/>.
	/// </summary>
	public required DeviceIdSource DeviceIdSource { get; init; }

	/// <summary>
	/// Gets the OS platform name, such as <c>Android</c> or <c>iOS</c>.
	/// </summary>
	public required string Platform { get; init; }

	/// <summary>
	/// Gets the user-visible device name when the OS provides one.
	/// </summary>
	public required string Name { get; init; }

	/// <summary>
	/// Gets the manufacturer, such as <c>Google</c> or <c>Apple</c>.
	/// </summary>
	public required string Manufacturer { get; init; }

	/// <summary>
	/// Gets the device model.
	/// </summary>
	public required string Model { get; init; }

	/// <summary>
	/// Gets the idiom, such as <c>Phone</c> or <c>Tablet</c>.
	/// </summary>
	public required string Idiom { get; init; }

	/// <summary>
	/// Gets the operating system version string.
	/// </summary>
	public required string OsVersion { get; init; }

	/// <summary>
	/// Gets <c>Physical</c> or <c>Virtual</c>.
	/// </summary>
	public required string DeviceType { get; init; }
}
