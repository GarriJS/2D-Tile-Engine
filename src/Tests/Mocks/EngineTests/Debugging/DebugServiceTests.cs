using Engine.Core.Fonts.Services.Contracts;
using Engine.Core.State;
using Engine.Debugging.Constants;
using Engine.Debugging.Services;
using Engine.Debugging.Services.Contracts;
using Engine.Physics.Positions.Services.Contracts;
using Engine.RunTime.Models.Contracts;
using Engine.RunTime.Services.Contracts;
using Moq;

namespace EngineTests.Debugging
{
	public class DebugServiceTests
	{
		private static DebugService CreateService(GameStateService gameStateService, bool startInDebugMode)
		{
			var result = CreateService(gameStateService, new Mock<IRuntimeWorldDrawService>().Object, new Mock<IRuntimeOverlaidDrawService>().Object, new Mock<IRuntimeUpdateService>().Object, startInDebugMode);

			return result;
		}

		private static DebugService CreateService(GameStateService gameStateService, IRuntimeWorldDrawService runtimeWorldDrawService, IRuntimeOverlaidDrawService runtimeOverlaidDrawService, IRuntimeUpdateService runtimeUpdateService, bool startInDebugMode)
		{
			var result = new DebugService(
				runtimeWorldDrawService,
				runtimeOverlaidDrawService,
				runtimeUpdateService,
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
		public void ConfigureService_AddsTheRuntimes_WhenDebugModeStartsOn()
		{
			var gameStateService = new GameStateService(new Mock<ILoggingService>().Object);
			var runtimeWorldDrawService = new Mock<IRuntimeWorldDrawService>();
			var runtimeOverlaidDrawService = new Mock<IRuntimeOverlaidDrawService>();
			var runtimeUpdateService = new Mock<IRuntimeUpdateService>();
			var service = CreateService(gameStateService, runtimeWorldDrawService.Object, runtimeOverlaidDrawService.Object, runtimeUpdateService.Object, startInDebugMode: true);

			service.ConfigureService();

			runtimeWorldDrawService.Verify(e => e.AddDrawable(service.DebugDrawRuntime), Times.Once);
			runtimeOverlaidDrawService.Verify(e => e.AddDrawable(service.DebugOverlaidDrawRuntime), Times.Once);
			runtimeUpdateService.Verify(e => e.AddUpdateable(service.DebugUpdateRuntime), Times.Once);
		}

		[Fact]
		public void ConfigureService_DoesNotAddTheRuntimes_WhenDebugModeStartsOff()
		{
			var gameStateService = new GameStateService(new Mock<ILoggingService>().Object);
			var runtimeWorldDrawService = new Mock<IRuntimeWorldDrawService>();
			var runtimeOverlaidDrawService = new Mock<IRuntimeOverlaidDrawService>();
			var runtimeUpdateService = new Mock<IRuntimeUpdateService>();
			var service = CreateService(gameStateService, runtimeWorldDrawService.Object, runtimeOverlaidDrawService.Object, runtimeUpdateService.Object, startInDebugMode: false);

			service.ConfigureService();

			runtimeWorldDrawService.Verify(e => e.AddDrawable(It.IsAny<IAmDrawable>()), Times.Never);
			runtimeOverlaidDrawService.Verify(e => e.AddDrawable(It.IsAny<IAmDrawable>()), Times.Never);
			runtimeUpdateService.Verify(e => e.AddUpdateable(It.IsAny<IAmUpdateable>()), Times.Never);
		}

		[Fact]
		public void ToggleDebugFlag_AddsAndRemovesTheRuntimes()
		{
			var gameStateService = new GameStateService(new Mock<ILoggingService>().Object);
			var runtimeWorldDrawService = new Mock<IRuntimeWorldDrawService>();
			var runtimeOverlaidDrawService = new Mock<IRuntimeOverlaidDrawService>();
			var runtimeUpdateService = new Mock<IRuntimeUpdateService>();
			var service = CreateService(gameStateService, runtimeWorldDrawService.Object, runtimeOverlaidDrawService.Object, runtimeUpdateService.Object, startInDebugMode: false);
			service.ConfigureService();

			_ = gameStateService.ChangeGameStateFlagState(DebugConstants.DEBUG_FLAG_NAME, true);
			_ = gameStateService.ChangeGameStateFlagState(DebugConstants.DEBUG_FLAG_NAME, false);

			runtimeWorldDrawService.Verify(e => e.AddDrawable(service.DebugDrawRuntime), Times.Once);
			runtimeWorldDrawService.Verify(e => e.RemoveDrawable(service.DebugDrawRuntime), Times.Once);
			runtimeOverlaidDrawService.Verify(e => e.AddDrawable(service.DebugOverlaidDrawRuntime), Times.Once);
			runtimeOverlaidDrawService.Verify(e => e.RemoveDrawable(service.DebugOverlaidDrawRuntime), Times.Once);
			runtimeUpdateService.Verify(e => e.AddUpdateable(service.DebugUpdateRuntime), Times.Once);
			runtimeUpdateService.Verify(e => e.RemoveUpdateable(service.DebugUpdateRuntime), Times.Once);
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
