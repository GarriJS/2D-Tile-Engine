using Engine.DiskModels.Drawing;
using Engine.Graphics.Enums;
using Engine.Graphics.Models;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Moq;
using static EngineTests.RunTime.DrawingTestHelpers;

namespace EngineTests.Graphics
{
	public sealed class SimpleImageTests
	{
		private static SimpleImage CreateImage(TextureRegionMode textureRegionMode = TextureRegionMode.Simple)
		{
			var result = new SimpleImage
			{
				TextureName = "hero",
				Texture = null!,
				TextureRegion = new TextureRegion
				{
					TextureRegionMode = textureRegionMode,
					TextureBox = new Rectangle(0, 0, 16, 16),
					DisplayArea = new SubArea { Width = 16, Height = 16 },
				},
			};

			return result;
		}

		[Fact]
		public void Draw_TintsWithTheColor()
		{
			var drawingService = new Mock<IDrawingService>();
			var image = CreateImage();

			image.Draw(new GameTime(), CreateDrawContext(drawingService), new Vector2(3, 4), Color.Red);

			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), new Vector2(3, 4), new Rectangle(0, 0, 16, 16), Color.Red), Times.Once);
		}

		[Fact]
		public void SetDrawDimensions_CopiesTheDimensions_SoChangingThemLaterDoesNotResizeTheImage()
		{
			var image = CreateImage(TextureRegionMode.Fill);
			var dimensions = new SubArea { Width = 30, Height = 40 };

			image.SetDrawDimensions(dimensions);
			dimensions.Width = 99;

			Assert.Equal((30f, 40f), (image.Dimensions.Width, image.Dimensions.Height));
		}

		[Fact]
		public void SetDrawDimensions_KeepsTheTextureBoxSize_WhenTheRegionIsSimple()
		{
			var image = CreateImage(TextureRegionMode.Simple);

			image.SetDrawDimensions(new SubArea { Width = 30, Height = 40 });

			Assert.Equal((16f, 16f), (image.Dimensions.Width, image.Dimensions.Height));
		}

		[Fact]
		public void Draw_StretchesToTheSetDimensions_WhenTheRegionFills()
		{
			var drawingService = new Mock<IDrawingService>();
			var image = CreateImage(TextureRegionMode.Fill);
			image.SetDrawDimensions(new SubArea { Width = 30, Height = 40 });

			image.Draw(new GameTime(), CreateDrawContext(drawingService), new Vector2(3, 4), Color.White);

			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), new Vector2(3, 4), new Rectangle(0, 0, 16, 16), new Vector2(30, 40), Color.White), Times.Once);
		}

		[Fact]
		public void Draw_AddsTheOffset_ToTheCoordinates()
		{
			var drawingService = new Mock<IDrawingService>();
			var image = CreateImage();

			image.Draw(new GameTime(), CreateDrawContext(drawingService), new Vector2(3, 4), Color.White, new Vector2(10, 20));

			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), new Vector2(13, 24), new Rectangle(0, 0, 16, 16), Color.White), Times.Once);
		}

		[Fact]
		public void ToModel_SavesTheTextureNameAndRegion()
		{
			var image = CreateImage(TextureRegionMode.Fill);
			image.SetDrawDimensions(new SubArea { Width = 30, Height = 40 });

			var result = image.ToModel();

			var model = Assert.IsType<SimpleImageModel>(result);
			Assert.Equal("hero", model.TextureName);
			Assert.Equal(TextureRegionMode.Fill, model.TextureRegion!.TextureRegionMode);
			Assert.Equal(new Rectangle(0, 0, 16, 16), model.TextureRegion.TextureBox);
			Assert.Equal((30f, 40f), (model.TextureRegion.DisplayArea!.Width, model.TextureRegion.DisplayArea.Height));
		}
	}
}
