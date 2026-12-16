using Engine.Debugging.Enums;

namespace Engine.Debugging.Services.Contracts
{
	/// <summary>
	/// Represents a logging service.
	/// </summary>
	public interface ILoggingService
	{
		/// <summary>
		/// Logs a message with the specified level, source, and message. Never throws, and returns without waiting for the
		/// message to be written, so it is safe to call from game code.
		/// </summary>
		/// <param name="level">The log level. Messages below the minimum level of the service are skipped.</param>
		/// <param name="source">The source of the log message, usually the name of the class logging it.</param>
		/// <param name="message">The log message.</param>
		public void Log(LogLevel level, string source, string message);
	}
}
