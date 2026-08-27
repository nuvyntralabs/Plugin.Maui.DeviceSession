using Plugin.Maui.DeviceSession;

namespace DeviceSession.Sample;

public partial class MainPage : ContentPage, IDeviceSessionLogger
{
	readonly IDeviceSession _session;
	readonly List<string> _logLines = [];

	public MainPage()
	{
		InitializeComponent();
		_session = Plugin.Maui.DeviceSession.DeviceSession.Current;
		_session.SessionStarted += OnSessionStarted;
		_session.SessionEnded += OnSessionEnded;
		_session.EnableLogging(true, this);
		Refresh();
	}

	void OnRefreshClicked(object? sender, EventArgs e) => Refresh();

	void OnStartClicked(object? sender, EventArgs e)
	{
		var session = _session.StartSession();
		AppendLog($"StartSession -> {session.SessionId}");
		Refresh();
	}

	void OnEndClicked(object? sender, EventArgs e)
	{
		var ended = _session.EndSession();
		AppendLog(ended is null ? "EndSession -> none" : $"EndSession -> {ended.SessionId}");
		Refresh();
	}

	void OnSimulateTimeoutClicked(object? sender, EventArgs e)
	{
		_session.NotifyBackground();
		AppendLog("Simulated background. Next foreground will rotate if timeout elapsed; forcing rotate via End + Start.");
		_session.EndSession(SessionEndReason.Timeout);
		_session.StartSession();
		Refresh();
	}

	void OnResetClicked(object? sender, EventArgs e)
	{
		var install = _session.ResetInstallation();
		AppendLog($"Reset installation -> {install.InstallationId}");
		Refresh();
	}

	void OnLoggingToggled(object? sender, ToggledEventArgs e)
	{
		_session.EnableLogging(e.Value, this);
		AppendLog(e.Value ? "Logging enabled by user." : "Logging disabled by user.");
	}

	void OnSessionStarted(object? sender, SessionStartedEventArgs e) =>
		MainThread.BeginInvokeOnMainThread(() =>
		{
			AppendLog($"STARTED {e.Session.SessionId} #{e.Session.SessionNumber}");
			Refresh();
		});

	void OnSessionEnded(object? sender, SessionEndedEventArgs e) =>
		MainThread.BeginInvokeOnMainThread(() =>
		{
			AppendLog($"ENDED {e.Session.SessionId} ({e.Reason})");
			Refresh();
		});

	void Refresh()
	{
		var snapshot = _session.Snapshot;
		PlatformLabel.Text = _session.IsSupported
			? $"Platform: {snapshot.Identity.Platform} via {_session.Platform.DeviceIdApi}"
			: "Platform: not supported";

		IdentityLabel.Text =
			$"DeviceId: {snapshot.Identity.DeviceId}{Environment.NewLine}" +
			$"Source: {snapshot.Identity.DeviceIdSource}{Environment.NewLine}" +
			$"{snapshot.Identity.Manufacturer} {snapshot.Identity.Model}{Environment.NewLine}" +
			$"{snapshot.Identity.Name} · {snapshot.Identity.Idiom} · {snapshot.Identity.DeviceType}{Environment.NewLine}" +
			$"OS {snapshot.Identity.OsVersion}";

		var install = snapshot.Installation;
		InstallationLabel.Text =
			$"InstallationId: {install.InstallationId}{Environment.NewLine}" +
			$"First installed: {install.FirstInstalledAt:u}{Environment.NewLine}" +
			$"Version: {install.CurrentAppVersion} ({install.CurrentAppBuild}){Environment.NewLine}" +
			$"Installed as: {install.InstalledAppVersion}{Environment.NewLine}" +
			$"Launches: {install.LaunchCount} · Sessions: {install.SessionCount}{Environment.NewLine}" +
			$"First launch: {install.IsFirstLaunch} · First for version: {install.IsFirstLaunchForCurrentVersion} · Updated: {install.IsUpdated}";

		SessionLabel.Text = snapshot.Session is { } current
			? $"SessionId: {current.SessionId}{Environment.NewLine}" +
			  $"#{current.SessionNumber} · Active: {current.IsActive}{Environment.NewLine}" +
			  $"Started: {current.StartedAt:u}{Environment.NewLine}" +
			  $"Last activity: {current.LastActivityAt:u}{Environment.NewLine}" +
			  $"Duration: {current.GetDuration(snapshot.CapturedAt)}"
			: "No active session.";
	}

	public void Log(DeviceSessionLogLevel level, string message, Exception? exception = null)
	{
		var line = exception is null
			? $"{DateTime.Now:HH:mm:ss} {level}: {message}"
			: $"{DateTime.Now:HH:mm:ss} {level}: {message} ({exception.GetType().Name})";

		MainThread.BeginInvokeOnMainThread(() => AppendLog(line));
	}

	void AppendLog(string line)
	{
		_logLines.Insert(0, line);
		if (_logLines.Count > 40)
			_logLines.RemoveAt(_logLines.Count - 1);

		LogLabel.Text = string.Join(Environment.NewLine, _logLines);
	}
}
