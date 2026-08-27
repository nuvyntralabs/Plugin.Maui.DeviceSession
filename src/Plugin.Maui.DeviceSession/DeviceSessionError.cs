namespace Plugin.Maui.DeviceSession;

/// <summary>
/// Classifies a <see cref="DeviceSessionException"/>.
/// </summary>
public enum DeviceSessionError
{
	/// <summary>
	/// The operation is not valid in the current state.
	/// </summary>
	InvalidOperation = 0,

	/// <summary>
	/// Persisted state could not be read or written.
	/// </summary>
	StoreFailure = 1
}
