using Engine.Core.Fonts.Services.Contracts;
using Engine.Core.State;
using Engine.Debugging.Constants;
using Engine.Debugging.Services;
using Engine.Debugging.Services.Contracts;
using Engine.Physics.Positions.Services.Contracts;
using Engine.RunTime.Services.Contracts;
using Moq;

namespace EngineTests.Debugging
{
	public class DebugServiceTests
	{
		private static DebugService CreateService(GameStateService gameStateService, bool startInDebugMode)
		{
			var result = new DebugService(
				new Mock<IRuntimeWorldDrawService>().Object,
				new Mock<IRuntimeOverlaidDrawService>().Object,
				new Mock<IRuntimeUpdateService>().Object,
				gameStateService,
				new Mock<IFontService>().Object,
				new Mock<IPositionService>().Object,
				startInDebugMode);

			return result;
		}

		[Theory]
		[InlineData(true)]
		[InlineData(false)]
		public void ConfigureService_CreatesTheDebugFlag_WithTheStartingValue(bool startInDebugMode)
		{
			var gameStateService = new GameStateService(new Mock<ILoggingService>().Object);
			var service = CreateService(gameStateService, startInDebugMode);

			service.ConfigureService();

			Assert.True(gameStateService.CheckGameStateFlagValue(DebugConstants.DEBUG_FLAG_NAME, out var debugModeActive));
			Assert.Equal(startInDebugMode, debugModeActive);
		}

		[Fact]
		public void PostLoadInitialize_DoesNothing_WhenThereIsNoDebugFont()
		{
			var gameStateService = new GameStateService(new Mock<ILoggingService>().Object);
			var service = CreateService(gameStateService, startInDebugMode: true);
			service.ConfigureService();

			var exception = Record.Exception(service.PostLoadInitialize);

			Assert.Null(exception);
		}

		[Fact]
		public void ToggleDebugFlag_DoesNotThrow_WhenThereIsNoDebugFont()
		{
			var gameStateService = new GameStateService(new Mock<ILoggingService>().Object);
			var service = CreateService(gameStateService, startInDebugMode: false);
			service.ConfigureService();
			service.PostLoadInitialize();

			var exception = Record.Exception(() => gameStateService.ChangeGameStateFlagState(DebugConstants.DEBUG_FLAG_NAME, true));

			Assert.Null(exception);
		}
	}
}
