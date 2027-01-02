using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Contracts;
using Engine.Graphics.Services;
using Engine.Graphics.Services.Contracts;
using Engine.RunTime.Services.Contracts;
using Moq;
using static EngineTests.Debugging.LoggingTestHelpers;

namespace EngineTests.Graphics
{
	public sealed class AnimationServiceTests
	{
		private readonly Mock<IImageService> _imageService = new();
		private readonly Mock<IRandomService> _randomService = new();

		private AnimationService CreateAnimationService()
		{
			_ = this._imageService.Setup(e => e.GetImageFromModel(It.IsAny<ImageBaseModel>()))
								  .Returns(() => new Mock<IAmAImage>().Object);
			var result = new AnimationService(this._imageService.Object, this._randomService.Object, CreateLoggingService().Object);

			return result;
		}

		private static ImageBaseModel[] CreateFrameModels(int count)
		{
			var result = Enumerable.Range(0, count)
								   .Select(e => (ImageBaseModel)new SimpleImageModel { TextureName = $"frame{e}" })
								   .ToArray();

			return result;
		}

		private static SimpleAnimationModel CreateModel(int frameCount = 3, int currentFrameIndex = 0, int? duration = 100, int? minDuration = null, int? maxDuration = null)
		{
			var result = new SimpleAnimationModel
			{
				CurrentFrameIndex = currentFrameIndex,
				FrameDuration = duration,
				FrameMinDuration = minDuration,
				FrameMaxDuration = maxDuration,
				Frames = CreateFrameModels(frameCount),
			};

			return result;
		}

		[Fact]
		public void GetAnimationFromModelOfT_ReturnsTheRequestedType()
		{
			var animationService = this.CreateAnimationService();

			var result = animationService.GetAnimationFromModel<SimpleAnimation>(CreateModel());

			Assert.NotNull(result);
		}

		[Fact]
		public void GetAnimationFromModelOfT_ThrowsAnInvalidCastException_WhenTheModelBuildsAnotherType()
		{
			var animationService = this.CreateAnimationService();

			var exception = Assert.Throws<InvalidCastException>(() => animationService.GetAnimationFromModel<TriggeredAnimation>(CreateModel()));

			Assert.Contains(nameof(TriggeredAnimation), exception.Message);
		}

		[Fact]
		public void GetAnimationFromModel_ThrowsAnArgumentException_BeforeBuildingFrames_WhenTheModelIsNotAKindTheServiceBuilds()
		{
			var animationService = this.CreateAnimationService();
			var model = new Mock<AnimationBaseModel>().Object;
			model.FrameDuration = 100;
			model.Frames = CreateFrameModels(2);

			var exception = Assert.Throws<ArgumentException>(() => animationService.GetAnimationFromModel(model));

			Assert.Contains("No animation can be built", exception.Message);
			this._imageService.Verify(e => e.GetImageFromModel(It.IsAny<ImageBaseModel>()), Times.Never);
		}

		[Fact]
		public void GetAnimationFromModel_BuildsEveryFrame_AndCopiesTheTiming()
		{
			var animationService = this.CreateAnimationService();
			var model = CreateModel(frameCount: 3, currentFrameIndex: 2, duration: 120);

			var result = animationService.GetAnimationFromModel(model);

			Assert.IsType<SimpleAnimation>(result);
			Assert.Equal(3, result.Frames.Length);
			Assert.Equal(2, result.CurrentFrameIndex);
			Assert.Equal(120, result.CurrentFrameDuration);
			Assert.Equal(0, result.ElapsedFrameDuration);

			foreach (var frameModel in model.Frames!)
				this._imageService.Verify(e => e.GetImageFromModel(frameModel), Times.Once);
		}

		[Fact]
		public void GetAnimationFromModel_PicksTheFirstDurationFromTheRange_WhenThereIsNoFrameDuration()
		{
			var animationService = this.CreateAnimationService();
			_ = this._randomService.Setup(e => e.GetRandomInt(50, 150)).Returns(75);

			var result = animationService.GetAnimationFromModel(CreateModel(duration: null, minDuration: 50, maxDuration: 150));

			Assert.Equal(75, result.CurrentFrameDuration);
			Assert.Equal(50, result.FrameMinDuration);
			Assert.Equal(150, result.FrameMaxDuration);
		}

		[Fact]
		public void GetAnimationFromModel_UsesTheFrameDuration_OverTheRange()
		{
			var animationService = this.CreateAnimationService();

			var result = animationService.GetAnimationFromModel(CreateModel(duration: 40, minDuration: 50, maxDuration: 150));

			Assert.Equal(40, result.CurrentFrameDuration);
			this._randomService.Verify(e => e.GetRandomInt(50, 150), Times.Never);
		}

		[Fact]
		public void GetAnimationFromModel_SeedsTheAnimationsRandomState_FromTheRandomService()
		{
			var animationService = this.CreateAnimationService();
			_ = this._randomService.Setup(e => e.GetRandomState()).Returns(uint.MaxValue);

			var result = animationService.GetAnimationFromModel(CreateModel(minDuration: 50, maxDuration: 150));

			Assert.Equal(uint.MaxValue, result.RandomState);
		}

		[Fact]
		public void GetAnimationFromModel_BuildsATriggeredAnimation_ForATriggeredModel()
		{
			var animationService = this.CreateAnimationService();
			var model = new TriggeredAnimationModel
			{
				CurrentFrameIndex = 1,
				RestingFrameIndex = 1,
				FrameDuration = 100,
				Frames = CreateFrameModels(2),
			};

			var result = animationService.GetAnimationFromModel(model);

			var triggeredAnimation = Assert.IsType<TriggeredAnimation>(result);
			Assert.Equal(1, triggeredAnimation.RestingFrameIndex);
			Assert.False(triggeredAnimation.AnimationIsTriggered);
		}

		[Fact]
		public void GetAnimationFromModel_Throws_WhenTheModelIsNull()
		{
			var animationService = this.CreateAnimationService();

			_ = Assert.Throws<ArgumentNullException>(() => animationService.GetAnimationFromModel(null!));
		}

		public static TheoryData<string, string> InvalidModelCases()
		{
			var result = new TheoryData<string, string>
			{
				{ "null frames", "at least one frame" },
				{ "no frames", "at least one frame" },
				{ "null frame", "frame is missing" },
				{ "current index below range", "current frame index -1" },
				{ "current index above range", "current frame index 3" },
				{ "resting index above range", "resting frame index 3" },
				{ "triggered with one frame", "at least two frames" },
				{ "only a minimum", "both or neither" },
				{ "only a maximum", "both or neither" },
				{ "minimum of zero", "range 0-10" },
				{ "maximum below minimum", "range 50-10" },
				{ "duration of zero", "frame duration 0" },
				{ "no duration", "no frame duration" },
			};

			return result;
		}

		private static AnimationBaseModel CreateInvalidModel(string invalidCase)
		{
			AnimationBaseModel result = invalidCase switch
			{
				"null frames" => new SimpleAnimationModel { FrameDuration = 100, Frames = null! },
				"no frames" => new SimpleAnimationModel { FrameDuration = 100, Frames = [] },
				"null frame" => new SimpleAnimationModel { FrameDuration = 100, Frames = [CreateFrameModels(1)[0], null!] },
				"current index below range" => CreateModel(currentFrameIndex: -1),
				"current index above range" => CreateModel(currentFrameIndex: 3),
				"resting index above range" => new TriggeredAnimationModel { FrameDuration = 100, RestingFrameIndex = 3, Frames = CreateFrameModels(3) },
				"triggered with one frame" => new TriggeredAnimationModel { FrameDuration = 100, RestingFrameIndex = 0, Frames = CreateFrameModels(1) },
				"only a minimum" => CreateModel(minDuration: 10),
				"only a maximum" => CreateModel(maxDuration: 10),
				"minimum of zero" => CreateModel(minDuration: 0, maxDuration: 10),
				"maximum below minimum" => CreateModel(minDuration: 50, maxDuration: 10),
				"duration of zero" => CreateModel(duration: 0),
				"no duration" => CreateModel(duration: null),
				_ => throw new ArgumentOutOfRangeException(nameof(invalidCase)),
			};

			return result;
		}

		[Theory]
		[MemberData(nameof(InvalidModelCases))]
		public void GetAnimationFromModel_ThrowsAClearError_BeforeBuildingAnyFrame_WhenTheModelCannotBePlayed(string invalidCase, string expectedMessage)
		{
			var animationService = this.CreateAnimationService();
			var model = CreateInvalidModel(invalidCase);

			var exception = Assert.Throws<ArgumentException>(() => animationService.GetAnimationFromModel(model));

			Assert.Contains(expectedMessage, exception.Message);
			this._imageService.Verify(e => e.GetImageFromModel(It.IsAny<ImageBaseModel>()), Times.Never);
		}
	}
}
