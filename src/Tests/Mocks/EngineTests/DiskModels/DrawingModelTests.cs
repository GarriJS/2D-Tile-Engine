using Engine.DiskModels.Drawing;
using Engine.DiskModels.Physics;
using Engine.Graphics.Enums;
using Microsoft.Xna.Framework;

namespace EngineTests.DiskModels
{
	public class DrawingModelTests
	{
		private static TextureRegionModel CreateRegion(int width = 16, float? displayWidth = null)
		{
			var result = new TextureRegionModel
			{
				TextureRegionType = TextureRegionType.Tile,
				TextureBox = new Rectangle(0, 0, width, 16),
				DisplayArea = displayWidth is null ? null! : new SubAreaModel { Width = displayWidth.Value, Height = 16 },
			};

			return result;
		}

		private static SimpleImageModel CreateImage(int width = 16)
		{
			var region = CreateRegion(width);
			var result = new SimpleImageModel
			{
				TextureName = "hero",
				TextureRegion = region,
			};

			return result;
		}

		[Fact]
		public void TextureRegionGetDimensions_UsesTheDisplayArea_WhenThereIsOne()
		{
			var region = CreateRegion(displayWidth: 40);

			var result = region.GetDimensions();

			Assert.Equal((40f, 16f), (result.Width, result.Height));
		}

		[Fact]
		public void TextureRegionGetDimensions_FallsBackToTheTextureBox_WhenThereIsNoDisplayArea()
		{
			var region = CreateRegion(width: 24);

			var result = region.GetDimensions();

			Assert.Equal((24f, 16f), (result.Width, result.Height));
		}

		[Fact]
		public void TextureRegionEquals_ReturnsTrue_ForMatchingRegions()
		{
			Assert.True(CreateRegion(displayWidth: 40).Equals(CreateRegion(displayWidth: 40)));
			Assert.True(CreateRegion().Equals(CreateRegion()));
		}

		[Fact]
		public void TextureRegionEquals_ReturnsFalse_WhenAnythingDiffers()
		{
			var region = CreateRegion(displayWidth: 40);

			Assert.False(region.Equals(CreateRegion(width: 8, displayWidth: 40)));
			Assert.False(region.Equals(CreateRegion(displayWidth: 41)));
			Assert.False(region.Equals(CreateRegion()));
			Assert.False(CreateRegion().Equals(region));
			Assert.False(region.Equals(null));
			Assert.False(region.Equals("region"));
		}

		[Fact]
		public void SimpleImageEquals_IgnoresTheTextureNameCase()
		{
			var first = new SimpleImageModel { TextureName = "Grass", TextureRegion = CreateRegion() };
			var second = new SimpleImageModel { TextureName = "grass", TextureRegion = CreateRegion() };

			Assert.True(first.Equals(second));
		}

		[Fact]
		public void SimpleImageEquals_ReturnsFalse_WhenTheTextureOrRegionDiffers()
		{
			var image = new SimpleImageModel { TextureName = "grass", TextureRegion = CreateRegion() };

			Assert.False(image.Equals(new SimpleImageModel { TextureName = "stone", TextureRegion = CreateRegion() }));
			Assert.False(image.Equals(new SimpleImageModel { TextureName = "grass", TextureRegion = CreateRegion(width: 8) }));
			Assert.False(image.Equals(new SimpleImageModel { TextureName = "grass", TextureRegion = null! }));
			Assert.False(image.Equals(null));
		}

		[Fact]
		public void SimpleImageGetDimensions_ReturnsTheRegionDimensions()
		{
			var image = new SimpleImageModel { TextureName = "grass", TextureRegion = CreateRegion(displayWidth: 40) };

			var result = image.GetDimensions();

			Assert.Equal((40f, 16f), (result.Width, result.Height));
		}

		[Fact]
		public void SimpleImageSetDrawDimensions_ReplacesTheRegionDisplayArea()
		{
			var image = new SimpleImageModel { TextureName = "grass", TextureRegion = CreateRegion() };
			var dimensions = new SubAreaModel { Width = 50, Height = 60 };

			image.SetDrawDimensions(dimensions);

			Assert.Same(dimensions, image.TextureRegion.DisplayArea);
		}

		[Fact]
		public void CompositeImageGetDimensions_IsEmpty_WhenThereAreNoRegions()
		{
			var nothing = new CompositeImageModel { TextureName = "panel", TextureRegions = null! };
			var noRows = new CompositeImageModel { TextureName = "panel", TextureRegions = [] };

			Assert.Equal((0f, 0f), (nothing.GetDimensions().Width, nothing.GetDimensions().Height));
			Assert.Equal((0f, 0f), (noRows.GetDimensions().Width, noRows.GetDimensions().Height));
		}

		[Fact]
		public void CompositeImageGetDimensions_AddsUpTheWidthOfTheWidestRow()
		{
			var image = new CompositeImageModel
			{
				TextureName = "panel",
				TextureRegions =
				[
					[CreateRegion(displayWidth: 10), CreateRegion(displayWidth: 20)],
					[CreateRegion(displayWidth: 10), CreateRegion(displayWidth: 20), CreateRegion(displayWidth: 30)],
				],
			};

			var result = image.GetDimensions();

			Assert.Equal(60f, result.Width);
		}

		[Fact]
		public void CompositeImageGetDimensions_AddsUpTheHeightOfTheRows()
		{
			var image = new CompositeImageModel
			{
				TextureName = "panel",
				TextureRegions =
				[
					[CreateRegion(), CreateRegion(), CreateRegion()],
					[CreateRegion(), CreateRegion(), CreateRegion()],
					[CreateRegion(), CreateRegion(), CreateRegion()],
				],
			};

			var result = image.GetDimensions();

			Assert.Equal((48f, 48f), (result.Width, result.Height));
		}

		[Fact]
		public void AnimationGetDimensions_UsesTheFirstFrame()
		{
			var animation = new AnimationModel
			{
				Frames = [CreateImage(width: 16), CreateImage(width: 32)],
			};

			var result = animation.GetDimensions();

			Assert.Equal((16f, 16f), (result.Width, result.Height));
		}

		[Fact]
		public void AnimationGetDimensions_IsEmpty_WhenThereAreNoFrames()
		{
			var nothing = new AnimationModel { Frames = null };
			var noFrames = new AnimationModel { Frames = [] };

			var nothingResult = nothing.GetDimensions();
			var noFramesResult = noFrames.GetDimensions();

			Assert.Equal((0f, 0f), (nothingResult.Width, nothingResult.Height));
			Assert.Equal((0f, 0f), (noFramesResult.Width, noFramesResult.Height));
		}

		[Fact]
		public void AnimationSetDrawDimensions_SizesEveryFrame_WithAnAreaOfItsOwn()
		{
			var first = CreateImage();
			var second = CreateImage();
			var animation = new AnimationModel
			{
				Frames = [first, second],
			};

			animation.SetDrawDimensions(new SubAreaModel { Width = 40, Height = 20 });

			var firstArea = first.TextureRegion!.DisplayArea!;
			var secondArea = second.TextureRegion!.DisplayArea!;
			Assert.Equal((40f, 20f), (firstArea.Width, firstArea.Height));
			Assert.Equal((40f, 20f), (secondArea.Width, secondArea.Height));
			Assert.NotSame(firstArea, secondArea);
		}

		[Fact]
		public void SubAreaModelGetHashCode_Matches_WhenModelsAreEqual()
		{
			var first = new SubAreaModel { Width = 4, Height = 8 };
			var second = new SubAreaModel { Width = 4, Height = 8 };

			Assert.True(first.Equals(second));
			Assert.Equal(first.GetHashCode(), second.GetHashCode());
		}

		[Fact]
		public void TextureRegionModelGetHashCode_Matches_WhenModelsAreEqualAndDisplayAreaIsSet()
		{
			var first = CreateRegion(displayWidth: 40);
			var second = CreateRegion(displayWidth: 40);

			Assert.True(first.Equals(second));
			Assert.Equal(first.GetHashCode(), second.GetHashCode());
		}

		[Fact]
		public void TextureRegionModelGetHashCode_IsStable_WhenDisplayAreaChanges()
		{
			var region = CreateRegion();
			var before = region.GetHashCode();

			region.DisplayArea = new SubAreaModel { Width = 99, Height = 99 };

			Assert.Equal(before, region.GetHashCode());
		}

		[Fact]
		public void SimpleImageModelGetHashCode_Matches_WhenTextureNamesDifferOnlyByCase()
		{
			var first = new SimpleImageModel { TextureName = "Grass", TextureRegion = CreateRegion() };
			var second = new SimpleImageModel { TextureName = "GRASS", TextureRegion = CreateRegion() };

			Assert.True(first.Equals(second));
			Assert.Equal(first.GetHashCode(), second.GetHashCode());
		}
	}
}
