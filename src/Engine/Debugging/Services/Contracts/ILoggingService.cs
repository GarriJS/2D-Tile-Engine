using Engine.Debugging.Enums;
using System;

namespace Engine.Debugging.Services.Contracts
{
	/// <summary>
	/// Writes messages to the game's log, tagged with a level and the source that wrote them. Logging never throws or waits,
	/// so game code can log freely.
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

		/// <summary>
		/// Logs the exception's message as an error, then gives the exception back to be thrown. Used where a model cannot be
		/// built, so the reason is in the log even when something catches the exception:
		/// <c>throw this._loggingService.LogAsError(nameof(Source), new ArgumentException(...));</c>
		/// </summary>
		/// <typeparam name="TException">The exception type.</typeparam>
		/// <param name="source">The source of the error, usually the name of the class that throws.</param>
		/// <param name="exception">The exception.</param>
		/// <returns>The exception, unchanged.</returns>
		public TException LogAsError<TException>(string source, TException exception) where TException : Exception;
	}
}
