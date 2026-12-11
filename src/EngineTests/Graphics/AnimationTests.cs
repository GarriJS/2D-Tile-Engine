using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Contracts;
using Engine.Physics.Models.SubAreas;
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
				Frames = frames.Select(e => e.Object).ToArray(),
			};

			return result;
		}

		private void Draw(Animation animation, double elapsedMilliseconds)
		{
			animation.Draw(CreateGameTime(elapsedMilliseconds), this._drawContext, Vector2.Zero, Color.White);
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
			Assert.Equal(0, animation.ElapsedFrameDuration);
			VerifyFrameDrawn(frames[1], Times.Once());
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

		[Fact]
		public void Dispose_DisposesEveryFrame()
		{
			var frames = CreateFrames(3);
			var animation = this.CreateAnimation(frames);

			animation.Dispose();

			foreach (var frame in frames)
				frame.Verify(e => e.Dispose(), Times.Once);
		}
	}
}
