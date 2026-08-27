namespace Plugin.Maui.DeviceSession.Tests;

public sealed class SessionTests
{
	[Fact]
	public void Initialize_StartsSessionByDefault()
	{
		var session = SessionHarness.Create();

		Assert.NotNull(session.CurrentSession);
		Assert.True(session.CurrentSession!.IsActive);
		Assert.Equal(1, session.CurrentSession.SessionNumber);
		Assert.Equal(1, session.Installation.SessionCount);
		Assert.Equal(session.CurrentSession.SessionId, session.Snapshot.Session?.SessionId);
	}

	[Fact]
	public void StartSessionOnInitializeFalse_LeavesSessionClosed()
	{
		var session = SessionHarness.Create(configure: options => options.StartSessionOnInitialize = false);

		Assert.Null(session.CurrentSession);
		Assert.Equal(0, session.Installation.SessionCount);
	}

	[Fact]
	public void ForegroundWithinTimeout_ContinuesSession()
	{
		var clock = new FakeClock();
		var session = SessionHarness.Create(clock: clock);
		var sessionId = session.CurrentSession!.SessionId;

		session.NotifyBackground();
		clock.Advance(TimeSpan.FromMinutes(10));
		session.NotifyForeground();

		Assert.Equal(sessionId, session.CurrentSession!.SessionId);
		Assert.Equal(1, session.Installation.SessionCount);
	}

	[Fact]
	public void ForegroundAfterTimeout_RotatesSession()
	{
		var clock = new FakeClock();
		var endedReasons = new List<SessionEndReason>();
		var startedIds = new List<string>();
		var session = SessionHarness.Create(clock: clock, configure: options =>
			options.SessionTimeout = TimeSpan.FromMinutes(30));

		session.SessionEnded += (_, e) => endedReasons.Add(e.Reason);
		session.SessionStarted += (_, e) => startedIds.Add(e.Session.SessionId);

		var firstId = session.CurrentSession!.SessionId;
		session.NotifyBackground();
		clock.Advance(TimeSpan.FromMinutes(31));
		session.NotifyForeground();

		Assert.NotEqual(firstId, session.CurrentSession!.SessionId);
		Assert.Equal(2, session.CurrentSession.SessionNumber);
		Assert.Contains(SessionEndReason.Timeout, endedReasons);
		Assert.Contains(session.CurrentSession.SessionId, startedIds);
	}

	[Fact]
	public void ProcessRestartWithinTimeout_ResumesSession()
	{
		var store = new MemoryDeviceSessionStore();
		var clock = new FakeClock();
		var first = SessionHarness.Create(store, clock);
		var sessionId = first.CurrentSession!.SessionId;

		first.NotifyBackground();
		clock.Advance(TimeSpan.FromMinutes(5));

		var second = SessionHarness.Create(store, clock);

		Assert.Equal(sessionId, second.CurrentSession!.SessionId);
		Assert.Equal(1, second.Installation.SessionCount);
	}

	[Fact]
	public void ProcessRestartAfterTimeout_StartsNewSession()
	{
		var store = new MemoryDeviceSessionStore();
		var clock = new FakeClock();
		var first = SessionHarness.Create(store, clock);
		var sessionId = first.CurrentSession!.SessionId;

		first.NotifyBackground();
		clock.Advance(TimeSpan.FromMinutes(45));

		var second = SessionHarness.Create(store, clock);

		Assert.NotEqual(sessionId, second.CurrentSession!.SessionId);
		Assert.Equal(2, second.Installation.SessionCount);
	}

	[Fact]
	public void ResumeDisabled_AlwaysStartsNewSession()
	{
		var store = new MemoryDeviceSessionStore();
		var clock = new FakeClock();
		var first = SessionHarness.Create(store, clock, configure: options =>
			options.ResumeSessionAcrossProcessRestarts = false);
		var sessionId = first.CurrentSession!.SessionId;

		clock.Advance(TimeSpan.FromSeconds(5));
		var second = SessionHarness.Create(store, clock, configure: options =>
			options.ResumeSessionAcrossProcessRestarts = false);

		Assert.NotEqual(sessionId, second.CurrentSession!.SessionId);
	}

	[Fact]
	public void EndThenStart_CreatesNewSession()
	{
		var session = SessionHarness.Create();
		var first = session.CurrentSession!;

		var ended = session.EndSession();
		var next = session.StartSession();

		Assert.NotNull(ended);
		Assert.False(ended!.IsActive);
		Assert.NotNull(ended.EndedAt);
		Assert.NotEqual(first.SessionId, next.SessionId);
		Assert.Equal(2, next.SessionNumber);
	}

	[Fact]
	public void StartSession_IsIdempotentWhileActive()
	{
		var session = SessionHarness.Create();
		var first = session.StartSession();
		var second = session.StartSession();

		Assert.Equal(first.SessionId, second.SessionId);
		Assert.Equal(1, session.Installation.SessionCount);
	}

	[Fact]
	public void EndSession_WhenNoneActive_ReturnsNull()
	{
		var session = SessionHarness.Create(configure: options => options.StartSessionOnInitialize = false);

		Assert.Null(session.EndSession());
	}

	[Fact]
	public void NotifyForeground_StartsSessionWhenClosed()
	{
		var session = SessionHarness.Create(configure: options => options.StartSessionOnInitialize = false);

		session.NotifyForeground();

		Assert.NotNull(session.CurrentSession);
		Assert.Equal(1, session.CurrentSession!.SessionNumber);
	}

	[Fact]
	public void Snapshot_IncludesIdentityInstallationAndSession()
	{
		var session = SessionHarness.Create();
		var snapshot = session.Snapshot;

		Assert.Equal("android-device-abc", snapshot.Identity.DeviceId);
		Assert.Equal(session.Installation.InstallationId, snapshot.Installation.InstallationId);
		Assert.Equal(session.CurrentSession!.SessionId, snapshot.Session!.SessionId);
		Assert.True(snapshot.CapturedAt >= session.CurrentSession.StartedAt);
	}

	[Fact]
	public void SessionDuration_UsesEndedAtWhenClosed()
	{
		var clock = new FakeClock();
		var session = SessionHarness.Create(clock: clock);
		var startedAt = session.CurrentSession!.StartedAt;

		clock.Advance(TimeSpan.FromMinutes(3));
		var ended = session.EndSession();

		Assert.Equal(TimeSpan.FromMinutes(3), ended!.GetDuration());
		Assert.Equal(startedAt, ended.StartedAt);
	}

	[Fact]
	public void ResetInstallation_EndsSessionAndStartsReplacement()
	{
		var ended = new List<SessionEndReason>();
		var session = SessionHarness.Create();
		session.SessionEnded += (_, e) => ended.Add(e.Reason);
		var oldSession = session.CurrentSession!.SessionId;

		session.ResetInstallation();

		Assert.Contains(SessionEndReason.Reset, ended);
		Assert.NotEqual(oldSession, session.CurrentSession!.SessionId);
		Assert.Equal(1, session.Installation.SessionCount);
	}
}
