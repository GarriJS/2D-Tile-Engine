using Engine.Graphics.Models;
using Engine.Graphics.Models.Contracts;
using Engine.RunTime.Models;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;
using static EngineTests.RunTime.DrawingTestHelpers;

namespace EngineTests.Graphics
{
	public class TriggeredAnimationTests
	{
		private readonly DrawContext _drawContext = CreateDrawContext(new Mock<IDrawingService>());

		private static TriggeredAnimation CreateAnimation(int frameCount, int restingFrameIndex = 0)
		{
			var frames = Enumerable.Range(0, frameCount)
								   .Select(e => new Mock<IAmAImage>().Object)
								   .ToArray();
			var result = new TriggeredAnimation
			{
				RandomService = new Mock<IRandomService>().Object,
				CurrentFrameIndex = restingFrameIndex,
				CurrentFrameDuration = 100,
				FrameMinDuration = null,
				FrameMaxDuration = null,
				ElapsedFrameDuration = 0,
				Frames = frames,
				RestingFrameIndex = restingFrameIndex,
			};

			return result;
		}

		private double _totalMilliseconds;

		private void Draw(TriggeredAnimation animation, double elapsedMilliseconds)
		{
			this._totalMilliseconds += elapsedMilliseconds;
			var gameTime = CreateGameTime(elapsedMilliseconds, this._totalMilliseconds);
			animation.Draw(gameTime, this._drawContext, Vector2.Zero, Color.White);
		}

		[Fact]
		public void AnimationIsTriggered_IsFalse_WhileShowingTheRestingFrame()
		{
			var animation = CreateAnimation(3);

			Assert.False(animation.AnimationIsTriggered);
		}

		[Fact]
		public void TriggerAnimation_MovesPastTheRestingFrame()
		{
			var animation = CreateAnimation(3);

			animation.TriggerAnimation();

			Assert.Equal(1, animation.CurrentFrameIndex);
			Assert.True(animation.AnimationIsTriggered);
		}

		[Fact]
		public void TriggerAnimation_WrapsToTheFirstFrame_WhenTheRestingFrameIsTheLast()
		{
			var animation = CreateAnimation(3, restingFrameIndex: 2);

			animation.TriggerAnimation();

			Assert.Equal(0, animation.CurrentFrameIndex);
		}

		[Fact]
		public void TriggerAnimation_IsIgnored_WhileAlreadyTriggered()
		{
			var animation = CreateAnimation(4);
			animation.TriggerAnimation();
			animation.ElapsedFrameDuration = 50;

			animation.TriggerAnimation();

			Assert.Equal(1, animation.CurrentFrameIndex);
			Assert.Equal(50, animation.ElapsedFrameDuration);
		}

		[Fact]
		public void TriggerAnimation_Restarts_WhenResetIsAllowed()
		{
			var animation = CreateAnimation(4);
			animation.CurrentFrameIndex = 2;
			animation.ElapsedFrameDuration = 50;

			animation.TriggerAnimation(allowReset: true);

			Assert.Equal(1, animation.CurrentFrameIndex);
			Assert.Equal(0, animation.ElapsedFrameDuration);
		}

		[Fact]
		public void ResetTriggeredAnimation_ReturnsToTheRestingFrame()
		{
			var animation = CreateAnimation(3);
			animation.TriggerAnimation();
			animation.ElapsedFrameDuration = 50;

			animation.ResetTriggeredAnimation();

			Assert.Equal(0, animation.CurrentFrameIndex);
			Assert.Equal(0, animation.ElapsedFrameDuration);
			Assert.False(animation.AnimationIsTriggered);
		}

		[Fact]
		public void Draw_StaysOnTheRestingFrame_WhenNotTriggered()
		{
			var animation = CreateAnimation(3);

			for (var i = 0; i < 10; i++)
				this.Draw(animation, 1000);

			Assert.Equal(0, animation.CurrentFrameIndex);
		}

		[Fact]
		public void Draw_PlaysThroughTheFramesOnce_AndReturnsToTheRestingFrame()
		{
			var animation = CreateAnimation(3);
			animation.TriggerAnimation();
			var visitedFrames = new List<int> { animation.CurrentFrameIndex };

			for (var i = 0; i < 20; i++)
			{
				this.Draw(animation, 60);

				if (visitedFrames[^1] != animation.CurrentFrameIndex)
					visitedFrames.Add(animation.CurrentFrameIndex);
			}

			Assert.Equal([1, 2, 0], visitedFrames);
			Assert.False(animation.AnimationIsTriggered);
		}

		[Fact]
		public void Draw_StopsOnTheRestingFrame_WhenCatchingUp()
		{
			var animation = CreateAnimation(3);
			animation.TriggerAnimation();
			this.Draw(animation, 0);

			this._totalMilliseconds += 10_000;
			this.Draw(animation, 0);

			Assert.Equal(0, animation.CurrentFrameIndex);
			Assert.Equal(0, animation.ElapsedFrameDuration);
		}

		[Fact]
		public void Draw_OnlyCountsTimeFromTheTrigger_WhenTheRestingAnimationWasNotDrawn()
		{
			var animation = CreateAnimation(3);
			this.Draw(animation, 16);
			this._totalMilliseconds += 10_000;

			animation.TriggerAnimation();
			this.Draw(animation, 16);

			Assert.Equal(1, animation.CurrentFrameIndex);
			Assert.Equal(16, animation.ElapsedFrameDuration);
		}

		[Fact]
		public void ToModel_CopiesTheRestingFrameAndCurrentState()
		{
			var animation = CreateAnimation(0, restingFrameIndex: 0);
			animation.CurrentFrameIndex = 0;

			var model = Assert.IsType<Engine.DiskModels.Drawing.TriggeredAnimationModel>(animation.ToModel());

			Assert.Equal(0, model.RestingFrameIndex);
			Assert.Equal(100, model.FrameDuration);
			Assert.Empty(model.Frames!);
		}
	}
}
