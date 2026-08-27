namespace Plugin.Maui.DeviceSession;

/// <summary>
/// Raised when a session becomes active.
/// </summary>
public sealed class SessionStartedEventArgs : EventArgs
{
	public SessionStartedEventArgs(SessionInfo session)
	{
		Session = session ?? throw new ArgumentNullException(nameof(session));
	}

	/// <summary>
	/// Gets the session that just started.
	/// </summary>
	public SessionInfo Session { get; }
}
