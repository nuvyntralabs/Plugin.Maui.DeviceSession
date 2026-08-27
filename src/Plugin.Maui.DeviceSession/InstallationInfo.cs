namespace Plugin.Maui.DeviceSession;

/// <summary>
/// Identity and counters for this app installation.
/// </summary>
public sealed record InstallationInfo
{
	/// <summary>
	/// Gets the GUID created on first launch of this install.
	/// Survives updates. Reset when the app is uninstalled or its data is cleared.
	/// </summary>
	public required string InstallationId { get; init; }

	/// <summary>
	/// Gets when this install was first recorded.
	/// </summary>
	public required DateTimeOffset FirstInstalledAt { get; init; }

	/// <summary>
	/// Gets the app version string present when the install was first recorded.
	/// </summary>
	public required string InstalledAppVersion { get; init; }

	/// <summary>
	/// Gets the app version string for this process.
	/// </summary>
	public required string CurrentAppVersion { get; init; }

	/// <summary>
	/// Gets the app build string for this process.
	/// </summary>
	public required string CurrentAppBuild { get; init; }

	/// <summary>
	/// Gets the version observed before the latest update, if any.
	/// </summary>
	public string? PreviousAppVersion { get; init; }

	/// <summary>
	/// Gets how many times the app process has been initialized with this plugin.
	/// </summary>
	public required int LaunchCount { get; init; }

	/// <summary>
	/// Gets how many sessions have been started for this install.
	/// </summary>
	public required int SessionCount { get; init; }

	/// <summary>
	/// Gets a value indicating whether this process is the first launch after install or data reset.
	/// </summary>
	public required bool IsFirstLaunch { get; init; }

	/// <summary>
	/// Gets a value indicating whether this process is the first launch of the current app version.
	/// </summary>
	public required bool IsFirstLaunchForCurrentVersion { get; init; }

	/// <summary>
	/// Gets a value indicating whether the app version changed since the previous launch.
	/// </summary>
	public required bool IsUpdated { get; init; }

	/// <summary>
	/// Gets when this process recorded a launch.
	/// </summary>
	public required DateTimeOffset LastLaunchedAt { get; init; }

	/// <summary>
	/// Gets when a version change was last recorded, if any.
	/// </summary>
	public DateTimeOffset? LastUpdatedAt { get; init; }
}
