using Engine.Debugging.Models;
using Engine.Physics.Models;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Moq;
using static EngineTests.RunTime.DrawingTestHelpers;

namespace EngineTests.Debugging
{
	public class CountersTests
	{
		private static Position CreatePosition()
		{
			var result = new Position { Coordinates = new Vector2(10, 20) };

			return result;
		}

		[Fact]
		public void FpsCounterDrawDebug_StartsTimingWithoutAReading_OnTheFirstFrame()
		{
			var writingService = new Mock<IWritingService>();
			var counter = new FpsCounter { DrawLayer = 0, LastFrameTime = null, Position = CreatePosition(), Font = null! };

			counter.DrawDebug(CreateGameTime(16, totalMilliseconds: 1000), CreateDrawContext(new Mock<IDrawingService>(), writingService));

			Assert.Equal(1000, counter.LastFrameTime);
			Assert.Equal(string.Empty, counter.FpsText);
		}

		[Fact]
		public void FpsCounterDrawDebug_ReportsFramesPerSecond_FromTheTimeBetweenFrames()
		{
			var writingService = new Mock<IWritingService>();
			var counter = new FpsCounter { DrawLayer = 0, LastFrameTime = 1000, Position = CreatePosition(), Font = null! };

			counter.DrawDebug(CreateGameTime(20, totalMilliseconds: 1020), CreateDrawContext(new Mock<IDrawingService>(), writingService));

			Assert.Equal("FPS: 50", counter.FpsText);
			Assert.Equal(1020, counter.LastFrameTime);
			writingService.Verify(e => e.Draw(It.IsAny<SpriteFont>(), "FPS: 50", new Vector2(10, 20), Color.MonoGameOrange), Times.Once);
		}

		[Fact]
		public void TpsCounterUpdateDebug_ReportsTicksPerSecond_FromTheTimeBetweenTicks()
		{
			var counter = new TpsCounter { DrawLayer = 0, UpdateOrder = 0, LastTickTime = null, Position = CreatePosition(), Font = null! };

			counter.UpdateDebug(CreateGameTime(16, totalMilliseconds: 2000));
			var textAfterFirstTick = counter.TpsText;
			counter.UpdateDebug(CreateGameTime(20, totalMilliseconds: 2020));

			Assert.Equal(string.Empty, textAfterFirstTick);
			Assert.Equal("TPS: 50", counter.TpsText);
			Assert.Equal(2020, counter.LastTickTime);
		}

		[Fact]
		public void TpsCounterDrawDebug_WritesTheTextBelowThePosition()
		{
			var writingService = new Mock<IWritingService>();
			var counter = new TpsCounter { DrawLayer = 0, UpdateOrder = 0, LastTickTime = null, Position = CreatePosition(), Font = null!, TpsText = "TPS: 60" };

			counter.DrawDebug(CreateGameTime(16), CreateDrawContext(new Mock<IDrawingService>(), writingService));

			writingService.Verify(e => e.Draw(It.IsAny<SpriteFont>(), "TPS: 60", new Vector2(10, 40), Color.MonoGameOrange), Times.Once);
		}
	}
}
