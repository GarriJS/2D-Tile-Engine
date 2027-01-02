using Engine.Controls.Models;
using Engine.Core.Initialization;
using Engine.Core.Modules.Contracts;
using Engine.Debugging.Enums;
using EngineTests.Cameras;
using Moq;
using static EngineTests.Debugging.LoggingTestHelpers;

namespace EngineTests.Core.Initialization
{
	public sealed class StartupControlContextChooserTests
	{
		[Fact]
		public void Choose_ReturnsNull_WhenNoModuleGivesAControlContext()
		{
			var loggingService = CreateLoggingService();
			(IEngineModule, ControlContext?)[] offers = [(new Mock<IEngineModule>().Object, null)];

			var result = StartupControlContextChooser.Choose(offers, loggingService.Object);

			Assert.Null(result);
			loggingService.VerifyNoOtherCalls();
		}

		[Fact]
		public void Choose_ReturnsTheOnlyControlContext_WithoutAWarning()
		{
			var loggingService = CreateLoggingService();
			var controlContext = new PlainControlContext();
			(IEngineModule, ControlContext?)[] offers =
			[
				(new Mock<IEngineModule>().Object, null),
				(new Mock<IEngineModule>().Object, controlContext),
				(new Mock<IEngineModule>().Object, null),
			];

			var result = StartupControlContextChooser.Choose(offers, loggingService.Object);

			Assert.Same(controlContext, result);
			loggingService.VerifyNoOtherCalls();
		}

		[Fact]
		public void Choose_ReturnsTheLastControlContext_AndWarnsForEachOneItReplaces()
		{
			var loggingService = CreateLoggingService();
			var lastControlContext = new PlainControlContext();
			(IEngineModule, ControlContext?)[] offers =
			[
				(new Mock<IEngineModule>().Object, new PlainControlContext()),
				(new Mock<IEngineModule>().Object, new PlainControlContext()),
				(new Mock<IEngineModule>().Object, lastControlContext),
			];

			var result = StartupControlContextChooser.Choose(offers, loggingService.Object);

			Assert.Same(lastControlContext, result);
			loggingService.Verify(e => e.Log(LogLevel.Warn, nameof(StartupControlContextChooser), It.Is<string>(message => message.Contains(nameof(PlainControlContext)))), Times.Exactly(2));
		}
	}
}
