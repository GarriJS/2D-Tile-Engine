using Engine.Debugging.Services.Contracts;
using Moq;

namespace EngineTests.Debugging
{
	/// <summary>
	/// Helpers shared by the tests that need a logging service.
	/// </summary>
	internal static class LoggingTestHelpers
	{
		/// <summary>
		/// Creates a logging service mock whose <see cref="ILoggingService.LogAsError{TException}"/> gives the exception back,
		/// as the real one does. A plain mock gives back null, so <c>throw loggingService.LogAsError(...)</c> would throw a
		/// <see cref="NullReferenceException"/> instead of the exception.
		/// </summary>
		/// <returns>The logging service mock.</returns>
		internal static Mock<ILoggingService> CreateLoggingService()
		{
			var result = new Mock<ILoggingService>();
			result.Setup(e => e.LogAsError(It.IsAny<string>(), It.IsAny<AnyException>()))
				  .Returns(new InvocationFunc(e => e.Arguments[1]));

			return result;
		}
	}
}
