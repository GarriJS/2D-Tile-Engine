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
	public class SimpleImageTests
	{
		private static SimpleImage CreateImage()
		{
			var result = new SimpleImage
			{
				TextureName = "hero",
				Texture = null!,
				TextureRegion = new TextureRegion
				{
					TextureRegionType = TextureRegionType.Simple,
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
			var image = CreateImage();
			var dimensions = new SubArea { Width = 30, Height = 40 };

			image.SetDrawDimensions(dimensions);
			dimensions.Width = 99;

			Assert.Equal((30f, 40f), (image.Dimensions.Width, image.Dimensions.Height));
		}
	}
}
