namespace Plugin.Maui.DeviceSession;

/// <summary>
/// Raised when a session is closed.
/// </summary>
public sealed class SessionEndedEventArgs : EventArgs
{
	public SessionEndedEventArgs(SessionInfo session, SessionEndReason reason)
	{
		Session = session ?? throw new ArgumentNullException(nameof(session));
		Reason = reason;
	}

	/// <summary>
	/// Gets the session that just ended.
	/// </summary>
	public SessionInfo Session { get; }

	/// <summary>
	/// Gets why the session ended.
	/// </summary>
	public SessionEndReason Reason { get; }
}
