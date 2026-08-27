namespace Plugin.Maui.DeviceSession.Tests;

public sealed class InstallationTests
{
	[Fact]
	public void FirstLaunch_CreatesStableInstallation()
	{
		var session = SessionHarness.Create();

		Assert.False(string.IsNullOrWhiteSpace(session.Installation.InstallationId));
		Assert.True(session.Installation.IsFirstLaunch);
		Assert.True(session.Installation.IsFirstLaunchForCurrentVersion);
		Assert.False(session.Installation.IsUpdated);
		Assert.Equal("1.0.0", session.Installation.InstalledAppVersion);
		Assert.Equal("1.0.0", session.Installation.CurrentAppVersion);
		Assert.Equal(1, session.Installation.LaunchCount);
		Assert.Equal("android-device-abc", session.Identity.DeviceId);
		Assert.Equal(DeviceIdSource.AndroidId, session.Identity.DeviceIdSource);
	}

	[Fact]
	public void SecondProcess_ReusesInstallationAndIncrementsLaunchCount()
	{
		var store = new MemoryDeviceSessionStore();
		var first = SessionHarness.Create(store);
		var installId = first.Installation.InstallationId;

		var second = SessionHarness.Create(store);

		Assert.Equal(installId, second.Installation.InstallationId);
		Assert.False(second.Installation.IsFirstLaunch);
		Assert.False(second.Installation.IsFirstLaunchForCurrentVersion);
		Assert.False(second.Installation.IsUpdated);
		Assert.Equal(2, second.Installation.LaunchCount);
	}

	[Fact]
	public void VersionChange_MarksUpdate()
	{
		var store = new MemoryDeviceSessionStore();
		SessionHarness.Create(store, version: new FakeAppVersion { Version = "1.0.0" });

		var updated = SessionHarness.Create(store, version: new FakeAppVersion { Version = "1.1.0" });

		Assert.False(updated.Installation.IsFirstLaunch);
		Assert.True(updated.Installation.IsUpdated);
		Assert.True(updated.Installation.IsFirstLaunchForCurrentVersion);
		Assert.Equal("1.0.0", updated.Installation.PreviousAppVersion);
		Assert.Equal("1.0.0", updated.Installation.InstalledAppVersion);
		Assert.Equal("1.1.0", updated.Installation.CurrentAppVersion);
		Assert.NotNull(updated.Installation.LastUpdatedAt);
	}

	[Fact]
	public void MissingNativeDeviceId_PersistsFallback()
	{
		var store = new MemoryDeviceSessionStore();
		var deviceId = new FakeDeviceId { DeviceId = null, Source = DeviceIdSource.AndroidId };

		var first = SessionHarness.Create(store, deviceId: deviceId);
		var second = SessionHarness.Create(store, deviceId: deviceId);

		Assert.Equal(DeviceIdSource.Fallback, first.Identity.DeviceIdSource);
		Assert.False(string.IsNullOrWhiteSpace(first.Identity.DeviceId));
		Assert.Equal(first.Identity.DeviceId, second.Identity.DeviceId);
		Assert.False(first.Platform.HasNativeDeviceId);
	}

	[Fact]
	public void ResetInstallation_CreatesNewInstallAndKeepsNativeDeviceId()
	{
		var session = SessionHarness.Create();
		var originalInstall = session.Installation.InstallationId;
		var deviceId = session.Identity.DeviceId;

		var reset = session.ResetInstallation();

		Assert.NotEqual(originalInstall, reset.InstallationId);
		Assert.True(reset.IsFirstLaunch);
		Assert.Equal(1, reset.LaunchCount);
		Assert.Equal(deviceId, session.Identity.DeviceId);
	}

	[Fact]
	public void RefreshInstallation_DoesNotIncrementLaunchCountTwice()
	{
		var session = SessionHarness.Create();

		session.RefreshInstallation();
		session.RefreshInstallation();

		Assert.Equal(1, session.Installation.LaunchCount);
	}

	[Fact]
	public void Options_RejectsNonPositiveTimeout()
	{
		Assert.Throws<ArgumentOutOfRangeException>(() =>
			new DeviceSessionOptions { SessionTimeout = TimeSpan.Zero });
	}
}
