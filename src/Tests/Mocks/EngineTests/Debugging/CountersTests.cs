using Engine.Debugging.Models;
using Engine.Physics.Positions.Models;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Moq;
using static EngineTests.RunTime.DrawingTestHelpers;

namespace EngineTests.Debugging
{
	public sealed class CountersTests
	{
		private static Position CreatePosition()
		{
			var result = new Position { Coordinates = new Vector2(10, 20) };

			return result;
		}

		/// <summary>
		/// Creates a rate meter whose clock reads the given times, in order, then stays on the last.
		/// </summary>
		private static RateMeter CreateRateMeter(params double[] milliseconds)
		{
			var reads = 0;
			var result = new RateMeter
			{
				GetMilliseconds = () => milliseconds[Math.Min(reads++, milliseconds.Length - 1)],
			};

			return result;
		}

		[Fact]
		public void RateMeterTick_HasNoRate_UntilASecondHasPassed()
		{
			var meter = CreateRateMeter(0, 500, 999);

			var changed = meter.Tick() | meter.Tick() | meter.Tick();

			Assert.False(changed);
			Assert.Null(meter.Rate);
		}

		[Fact]
		public void RateMeterTick_AveragesTheTicksOverTheSecond()
		{
			// 25 ticks after the first, 40 milliseconds apart, so the last one ends the second.
			var times = Enumerable.Range(0, 26).Select(e => e * 40.0).ToArray();
			var meter = CreateRateMeter(times);
			var changed = false;

			foreach (var _ in times)
				changed = meter.Tick();

			Assert.True(changed);
			Assert.Equal(25, meter.Rate);
		}

		[Fact]
		public void FpsCounterDrawDebug_WritesNoRate_UntilASecondHasPassed()
		{
			var writingService = new Mock<IWritingService>();
			var counter = new FpsCounter { DrawLayer = 0, RateMeter = CreateRateMeter(0, 16), Position = CreatePosition(), Font = null! };

			counter.DrawDebug(CreateGameTime(16), CreateDrawContext(new Mock<IDrawingService>(), writingService));
			counter.DrawDebug(CreateGameTime(16), CreateDrawContext(new Mock<IDrawingService>(), writingService));

			Assert.Equal(string.Empty, counter.FpsText);
		}

		[Fact]
		public void FpsCounterDrawDebug_ReportsFramesPerSecond_InRealTime_WhateverTheGameTime()
		{
			var writingService = new Mock<IWritingService>();
			var counter = new FpsCounter { DrawLayer = 0, RateMeter = CreateRateMeter(0, 500, 1000), Position = CreatePosition(), Font = null! };

			// The game time says 60 frames a second, but only two frames took a whole second of real time.
			for (var i = 0; i < 3; i++)
				counter.DrawDebug(CreateGameTime(1000.0 / 60), CreateDrawContext(new Mock<IDrawingService>(), writingService));

			Assert.Equal("FPS: 2", counter.FpsText);
			writingService.Verify(e => e.Write(It.IsAny<SpriteFont>(), "FPS: 2", new Vector2(10, 20), Color.MonoGameOrange), Times.Once);
		}

		[Fact]
		public void TpsCounterUpdateDebug_ReportsTicksPerSecond_InRealTime_WhateverTheGameTime()
		{
			var counter = new TpsCounter { DrawLayer = 0, UpdateOrder = 0, RateMeter = CreateRateMeter(0, 250, 500, 750, 1000), Position = CreatePosition(), Font = null! };

			for (var i = 0; i < 5; i++)
				counter.UpdateDebug(CreateGameTime(1000.0 / 60));

			Assert.Equal("TPS: 4", counter.TpsText);
		}

		[Fact]
		public void TpsCounterDrawDebug_WritesTheTextAtItsPosition()
		{
			var writingService = new Mock<IWritingService>();
			var counter = new TpsCounter { DrawLayer = 0, UpdateOrder = 0, RateMeter = CreateRateMeter(0), Position = CreatePosition(), Font = null!, TpsText = "TPS: 60" };

			counter.DrawDebug(CreateGameTime(16), CreateDrawContext(new Mock<IDrawingService>(), writingService));

			writingService.Verify(e => e.Write(It.IsAny<SpriteFont>(), "TPS: 60", new Vector2(10, 20), Color.MonoGameOrange), Times.Once);
		}
	}
}
