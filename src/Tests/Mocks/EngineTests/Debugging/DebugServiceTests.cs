using Engine.Core.Fonts.Services.Contracts;
using Engine.Debugging.Services;
using Engine.Physics.Positions.Services.Contracts;
using Engine.RunTime.Models.Contracts;
using Engine.RunTime.Services.Contracts;
using Moq;

namespace EngineTests.Debugging
{
	public sealed class DebugServiceTests
	{
		private static DebugService CreateService(bool startInDebugMode)
		{
			var result = CreateService(new Mock<IRuntimeWorldDrawService>().Object, new Mock<IRuntimeOverlaidDrawService>().Object, new Mock<IRuntimeUpdateService>().Object, startInDebugMode);

			return result;
		}

		private static DebugService CreateService(IRuntimeWorldDrawService runtimeWorldDrawService, IRuntimeOverlaidDrawService runtimeOverlaidDrawService, IRuntimeUpdateService runtimeUpdateService, bool startInDebugMode)
		{
			var result = new DebugService(
				runtimeWorldDrawService,
				runtimeOverlaidDrawService,
				runtimeUpdateService,
				new Mock<IFontService>().Object,
				new Mock<IPositionService>().Object,
				startInDebugMode);

			return result;
		}

		[Theory]
		[InlineData(true)]
		[InlineData(false)]
		public void Configure_SetsDebugMode_ToTheStartingValue(bool startInDebugMode)
		{
			var service = CreateService(startInDebugMode);

			service.Configure();

			Assert.Equal(startInDebugMode, service.IsDebugMode);
		}

		[Fact]
		public void IsDebugMode_IsOff_BeforeTheServiceIsConfigured()
		{
			var service = CreateService(startInDebugMode: true);

			Assert.False(service.IsDebugMode);
		}

		[Fact]
		public void Configure_AddsTheRuntimes_WhenDebugModeStartsOn()
		{
			var runtimeWorldDrawService = new Mock<IRuntimeWorldDrawService>();
			var runtimeOverlaidDrawService = new Mock<IRuntimeOverlaidDrawService>();
			var runtimeUpdateService = new Mock<IRuntimeUpdateService>();
			var service = CreateService(runtimeWorldDrawService.Object, runtimeOverlaidDrawService.Object, runtimeUpdateService.Object, startInDebugMode: true);

			service.Configure();

			runtimeWorldDrawService.Verify(e => e.AddDrawable(service.DebugDrawRuntime), Times.Once);
			runtimeOverlaidDrawService.Verify(e => e.AddDrawable(service.DebugOverlaidDrawRuntime), Times.Once);
			runtimeUpdateService.Verify(e => e.AddUpdateable(service.DebugUpdateRuntime), Times.Once);
		}

		[Fact]
		public void Configure_DoesNotAddTheRuntimes_WhenDebugModeStartsOff()
		{
			var runtimeWorldDrawService = new Mock<IRuntimeWorldDrawService>();
			var runtimeOverlaidDrawService = new Mock<IRuntimeOverlaidDrawService>();
			var runtimeUpdateService = new Mock<IRuntimeUpdateService>();
			var service = CreateService(runtimeWorldDrawService.Object, runtimeOverlaidDrawService.Object, runtimeUpdateService.Object, startInDebugMode: false);

			service.Configure();

			runtimeWorldDrawService.Verify(e => e.AddDrawable(It.IsAny<IAmDrawable>()), Times.Never);
			runtimeOverlaidDrawService.Verify(e => e.AddDrawable(It.IsAny<IAmDrawable>()), Times.Never);
			runtimeUpdateService.Verify(e => e.AddUpdateable(It.IsAny<IAmUpdateable>()), Times.Never);
		}

		[Fact]
		public void SetDebugMode_AddsAndRemovesTheRuntimes()
		{
			var runtimeWorldDrawService = new Mock<IRuntimeWorldDrawService>();
			var runtimeOverlaidDrawService = new Mock<IRuntimeOverlaidDrawService>();
			var runtimeUpdateService = new Mock<IRuntimeUpdateService>();
			var service = CreateService(runtimeWorldDrawService.Object, runtimeOverlaidDrawService.Object, runtimeUpdateService.Object, startInDebugMode: false);
			service.Configure();

			service.SetDebugMode(true);
			var isOnAfterTurningOn = service.IsDebugMode;
			service.SetDebugMode(false);

			Assert.True(isOnAfterTurningOn);
			Assert.False(service.IsDebugMode);
			runtimeWorldDrawService.Verify(e => e.AddDrawable(service.DebugDrawRuntime), Times.Once);
			runtimeWorldDrawService.Verify(e => e.RemoveDrawable(service.DebugDrawRuntime), Times.Once);
			runtimeOverlaidDrawService.Verify(e => e.AddDrawable(service.DebugOverlaidDrawRuntime), Times.Once);
			runtimeOverlaidDrawService.Verify(e => e.RemoveDrawable(service.DebugOverlaidDrawRuntime), Times.Once);
			runtimeUpdateService.Verify(e => e.AddUpdateable(service.DebugUpdateRuntime), Times.Once);
			runtimeUpdateService.Verify(e => e.RemoveUpdateable(service.DebugUpdateRuntime), Times.Once);
		}

		[Fact]
		public void SetDebugMode_DoesNothing_WhenTheValueIsUnchanged()
		{
			var runtimeWorldDrawService = new Mock<IRuntimeWorldDrawService>();
			var service = CreateService(runtimeWorldDrawService.Object, new Mock<IRuntimeOverlaidDrawService>().Object, new Mock<IRuntimeUpdateService>().Object, startInDebugMode: true);
			service.Configure();

			service.SetDebugMode(true);

			runtimeWorldDrawService.Verify(e => e.AddDrawable(service.DebugDrawRuntime), Times.Once);
		}

		[Fact]
		public void Prepare_DoesNothing_WhenThereIsNoDebugFont()
		{
			var service = CreateService(startInDebugMode: true);
			service.Configure();

			var exception = Record.Exception(service.Prepare);

			Assert.Null(exception);
		}

		[Fact]
		public void SetDebugMode_DoesNotThrow_WhenThereIsNoDebugFont()
		{
			var service = CreateService(startInDebugMode: false);
			service.Configure();
			service.Prepare();

			var exception = Record.Exception(() => service.SetDebugMode(true));

			Assert.Null(exception);
		}
	}
}
