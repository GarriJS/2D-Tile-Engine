using Engine.DiskModels.Drawing;
using Engine.DiskModels.Physics;
using Engine.Graphics.Enums;
using Microsoft.Xna.Framework;
using System.Text.Json;

namespace EngineTests.DiskModels
{
	public sealed class DrawingModelTests
	{
		private static TextureRegionModel CreateRegion(int width = 16, float? displayWidth = null)
		{
			var result = new TextureRegionModel
			{
				TextureRegionMode = TextureRegionMode.Tile,
				TextureBox = new Rectangle(0, 0, width, 16),
				DisplayArea = displayWidth is null ? null! : new SubAreaModel { Width = displayWidth.Value, Height = 16 },
			};

			return result;
		}

		[Fact]
		public void TextureRegionMode_IsSavedByName()
		{
			var json = JsonSerializer.Serialize(TextureRegionMode.Fill);

			Assert.Equal("\"Fill\"", json);
		}

		[Theory]
		[InlineData("\"Tile\"")]
		[InlineData("2")]
		public void TextureRegionMode_Loads_FromItsNameOrTheNumberOlderSavesUsed(string json)
		{
			var result = JsonSerializer.Deserialize<TextureRegionMode>(json);

			Assert.Equal(TextureRegionMode.Tile, result);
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
