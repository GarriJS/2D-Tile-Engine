using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Contracts;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime.Models;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;
using static EngineTests.RunTime.DrawingTestHelpers;

namespace EngineTests.Graphics
{
	public class AnimationTests
	{
		private readonly Mock<IRandomService> _randomService = new();
		private readonly DrawContext _drawContext = CreateDrawContext(new Mock<IDrawingService>());

		private static Mock<IAmAImage>[] CreateFrames(int count)
		{
			var result = Enumerable.Range(0, count)
								   .Select(e => new Mock<IAmAImage>())
								   .ToArray();

			return result;
		}

		private Animation CreateAnimation(Mock<IAmAImage>[] frames, int? duration = 100, int? minDuration = null, int? maxDuration = null)
		{
			var result = new Animation
			{
				RandomService = this._randomService.Object,
				CurrentFrameIndex = 0,
				CurrentFrameDuration = duration,
				FrameMinDuration = minDuration,
				FrameMaxDuration = maxDuration,
				ElapsedFrameDuration = 0,
				Frames = [.. frames.Select(e => e.Object)],
			};

			return result;
		}

		private double _totalMilliseconds;

		private GameTime Tick(double elapsedMilliseconds)
		{
			this._totalMilliseconds += elapsedMilliseconds;
			var result = CreateGameTime(elapsedMilliseconds, this._totalMilliseconds);

			return result;
		}

		private void Draw(Animation animation, double elapsedMilliseconds)
		{
			var gameTime = this.Tick(elapsedMilliseconds);
			animation.Draw(gameTime, this._drawContext, Vector2.Zero, Color.White);
		}

		private static void VerifyFrameDrawn(Mock<IAmAImage> frame, Times times)
		{
			frame.Verify(e => e.Draw(It.IsAny<GameTime>(), It.IsAny<DrawContext>(), It.IsAny<Vector2>(), It.IsAny<Color>(), It.IsAny<Vector2>()), times);
		}

		[Fact]
		public void Draw_DrawsTheCurrentFrame_WithoutAdvancing_BeforeTheDurationPasses()
		{
			var frames = CreateFrames(3);
			var animation = this.CreateAnimation(frames);

			this.Draw(animation, 60);

			Assert.Equal(0, animation.CurrentFrameIndex);
			Assert.Equal(60, animation.ElapsedFrameDuration);
			VerifyFrameDrawn(frames[0], Times.Once());
			VerifyFrameDrawn(frames[1], Times.Never());
		}

		[Fact]
		public void Draw_AdvancesToTheNextFrame_OnceTheDurationHasPassed()
		{
			var frames = CreateFrames(3);
			var animation = this.CreateAnimation(frames);

			this.Draw(animation, 60);
			this.Draw(animation, 60);
			this.Draw(animation, 60);

			Assert.Equal(1, animation.CurrentFrameIndex);
			Assert.Equal(80, animation.ElapsedFrameDuration);
			VerifyFrameDrawn(frames[1], Times.Exactly(2));
		}

		[Fact]
		public void Draw_CarriesTheLeftoverTime_IntoTheNextFrame()
		{
			var frames = CreateFrames(3);
			var animation = this.CreateAnimation(frames);

			this.Draw(animation, 130);
			this.Draw(animation, 80);

			Assert.Equal(2, animation.CurrentFrameIndex);
			Assert.Equal(10, animation.ElapsedFrameDuration);
		}

		[Fact]
		public void Draw_AdvancesOnce_WhenDrawnTwiceInTheSameFrame()
		{
			var frames = CreateFrames(3);
			var animation = this.CreateAnimation(frames);
			var gameTime = this.Tick(60);

			animation.Draw(gameTime, this._drawContext, Vector2.Zero, Color.White);
			animation.Draw(gameTime, this._drawContext, Vector2.Zero, Color.White);

			Assert.Equal(0, animation.CurrentFrameIndex);
			Assert.Equal(60, animation.ElapsedFrameDuration);
		}

		[Fact]
		public void Draw_CatchesUpOnTheTimeItWasNotDrawn()
		{
			var frames = CreateFrames(4);
			var animation = this.CreateAnimation(frames);
			this.Draw(animation, 10);

			_ = this.Tick(150);
			this.Draw(animation, 10);

			Assert.Equal(1, animation.CurrentFrameIndex);
			Assert.Equal(70, animation.ElapsedFrameDuration);
		}

		[Fact]
		public void Draw_CatchesUpByAtMostOneLoop_AfterNotBeingDrawnForALongTime()
		{
			var frames = CreateFrames(3);
			_ = this._randomService.Setup(e => e.GetRandomInt(50, 150)).Returns(100);
			var animation = this.CreateAnimation(frames, minDuration: 50, maxDuration: 150);
			this.Draw(animation, 0);

			_ = this.Tick(3_600_000);
			this.Draw(animation, 0);

			this._randomService.Verify(e => e.GetRandomInt(50, 150), Times.Exactly(4));
		}

		[Fact]
		public void Draw_OnlyCountsTheFramesTime_WhenTheGameClockGoesBack()
		{
			var frames = CreateFrames(3);
			var animation = this.CreateAnimation(frames);
			this.Draw(animation, 50);

			animation.Draw(CreateGameTime(20, 20), this._drawContext, Vector2.Zero, Color.White);

			Assert.Equal(0, animation.CurrentFrameIndex);
			Assert.Equal(70, animation.ElapsedFrameDuration);
		}

		[Fact]
		public void Draw_WrapsToTheFirstFrame_AfterTheLastFrame()
		{
			var frames = CreateFrames(2);
			var animation = this.CreateAnimation(frames);
			animation.CurrentFrameIndex = 1;
			animation.ElapsedFrameDuration = 101;

			this.Draw(animation, 16);

			Assert.Equal(0, animation.CurrentFrameIndex);
		}

		[Fact]
		public void Draw_PicksANewRandomDuration_WhenAMinAndMaxAreSet()
		{
			var frames = CreateFrames(2);
			_ = this._randomService.Setup(e => e.GetRandomInt(50, 150)).Returns(75);
			var animation = this.CreateAnimation(frames, minDuration: 50, maxDuration: 150);
			animation.ElapsedFrameDuration = 101;

			this.Draw(animation, 16);

			Assert.Equal(75, animation.CurrentFrameDuration);
		}

		[Fact]
		public void Draw_KeepsTheDuration_WhenNoRangeIsSet()
		{
			var frames = CreateFrames(2);
			var animation = this.CreateAnimation(frames);
			animation.ElapsedFrameDuration = 101;

			this.Draw(animation, 16);

			Assert.Equal(100, animation.CurrentFrameDuration);
			this._randomService.Verify(e => e.GetRandomInt(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
		}

		[Fact]
		public void Draw_NeverAdvances_WhenThereIsNoFrameDuration()
		{
			var frames = CreateFrames(2);
			var animation = this.CreateAnimation(frames, duration: null);

			for (var i = 0; i < 20; i++)
				this.Draw(animation, 1000);

			Assert.Equal(0, animation.CurrentFrameIndex);
		}

		[Fact]
		public void CurrentFrame_ReturnsTheFrameAtTheCurrentIndex()
		{
			var frames = CreateFrames(3);
			var animation = this.CreateAnimation(frames);
			animation.CurrentFrameIndex = 2;

			Assert.Same(frames[2].Object, animation.CurrentFrame);
		}

		[Fact]
		public void Dimensions_ReturnTheCurrentFramesDimensions()
		{
			var frames = CreateFrames(2);
			var dimensions = new SubArea { Width = 5, Height = 6 };
			_ = frames[1].Setup(e => e.Dimensions).Returns(dimensions);
			var animation = this.CreateAnimation(frames);
			animation.CurrentFrameIndex = 1;

			Assert.Same(dimensions, animation.Dimensions);
		}

		[Fact]
		public void SetDrawDimensions_AppliesToEveryFrame()
		{
			var frames = CreateFrames(3);
			var animation = this.CreateAnimation(frames);
			var dimensions = new SubArea { Width = 5, Height = 6 };

			animation.SetDrawDimensions(dimensions);

			foreach (var frame in frames)
				frame.Verify(e => e.SetDrawDimensions(dimensions), Times.Once);
		}

		[Theory]
		[InlineData(false)]
		[InlineData(true)]
		public void ToModel_KeepsEveryFrame_IncludingCompositeImages(bool triggered)
		{
			var frames = CreateFrames(2);
			var simpleImageModel = new SimpleImageModel { TextureName = "simple" };
			var compositeImageModel = new CompositeImageModel { TextureName = "composite" };
			frames[0].Setup(e => e.ToModel()).Returns(simpleImageModel);
			frames[1].Setup(e => e.ToModel()).Returns(compositeImageModel);
			var animation = this.CreateAnimation(frames);

			if (true == triggered)
				animation = new TriggeredAnimation
				{
					RandomService = this._randomService.Object,
					CurrentFrameIndex = 0,
					CurrentFrameDuration = 100,
					FrameMinDuration = null,
					FrameMaxDuration = null,
					ElapsedFrameDuration = 0,
					Frames = animation.Frames,
					RestingFrameIndex = 0,
				};

			var result = Assert.IsAssignableFrom<AnimationModel>(animation.ToModel());

			Assert.Equal<ImageBaseModel>([simpleImageModel, compositeImageModel], result.Frames, ReferenceEqualityComparer.Instance);
		}
	}
}
