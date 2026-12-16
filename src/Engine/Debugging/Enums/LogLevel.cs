namespace Engine.Debugging.Enums
{
	/// <summary>
	/// Represents how important a log message is, from least to most, so messages below a minimum can be skipped.
	/// </summary>
	public enum LogLevel
	{
		/// <summary>
		/// Fine detail, only useful when following the code step by step.
		/// </summary>
		Trace = 0,

		/// <summary>
		/// Detail that helps when debugging, such as a change that turned out to do nothing.
		/// </summary>
		Debug = 1,

		/// <summary>
		/// Normal events worth a record.
		/// </summary>
		Info = 2,

		/// <summary>
		/// Something unexpected that the game recovered from, such as a duplicate name that was skipped.
		/// </summary>
		Warn = 3,

		/// <summary>
		/// Something that failed, such as content that could not be loaded.
		/// </summary>
		Error = 4,
	}
}
