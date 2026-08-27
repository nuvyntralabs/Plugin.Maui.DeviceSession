namespace Plugin.Maui.DeviceSession;

/// <summary>
/// A single app session. Sessions rotate after <see cref="DeviceSessionOptions.SessionTimeout"/> in the background.
/// </summary>
public sealed class SessionInfo
{
	/// <summary>
	/// Gets the unique identifier for this session.
	/// </summary>
	public required string SessionId { get; init; }

	/// <summary>
	/// Gets the 1-based session number for this installation.
	/// </summary>
	public required int SessionNumber { get; init; }

	/// <summary>
	/// Gets when the session started.
	/// </summary>
	public required DateTimeOffset StartedAt { get; init; }

	/// <summary>
	/// Gets the last foreground or background activity recorded for this session.
	/// </summary>
	public required DateTimeOffset LastActivityAt { get; init; }

	/// <summary>
	/// Gets when the session ended, or <c>null</c> while it is active.
	/// </summary>
	public DateTimeOffset? EndedAt { get; init; }

	/// <summary>
	/// Gets a value indicating whether the session is still open.
	/// </summary>
	public bool IsActive => EndedAt is null;

	/// <summary>
	/// Gets the elapsed time through <see cref="EndedAt"/>, <paramref name="utcNow"/>, or <see cref="LastActivityAt"/>.
	/// </summary>
	public TimeSpan GetDuration(DateTimeOffset? utcNow = null) =>
		(EndedAt ?? utcNow ?? LastActivityAt) - StartedAt;
}
