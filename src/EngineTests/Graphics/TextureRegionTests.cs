using Engine.Graphics.Enums;
using Engine.Graphics.Models;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Moq;

namespace EngineTests.Graphics
{
	public class TextureRegionTests
	{
		private static TextureRegion CreateRegion(TextureRegionType type, float displayWidth, float displayHeight)
		{
			var result = new TextureRegion
			{
				TextureRegionType = type,
				TextureBox = new Rectangle(4, 8, 16, 16),
				DisplayArea = new SubArea { Width = displayWidth, Height = displayHeight },
			};

			return result;
		}

		private static void VerifyTileDrawn(Mock<IDrawingService> drawingService, Vector2 position, Rectangle source)
		{
			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), position, source, Color.White), Times.Once);
		}

		[Theory]
		[InlineData(TextureRegionType.Simple)]
		[InlineData(TextureRegionType.Fill)]
		[InlineData(TextureRegionType.Tile)]
		public void Draw_TintsWithTheColor_ForEveryRegionType(TextureRegionType type)
		{
			var drawingService = new Mock<IDrawingService>();
			var region = CreateRegion(type, 40, 40);

			region.Draw(drawingService.Object, null!, Vector2.Zero, Color.Red);

			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Vector2>(), It.IsAny<Rectangle>(), It.Is<Color>(c => c != Color.Red)), Times.Never);
			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Vector2>(), It.IsAny<Rectangle>(), It.IsAny<Vector2>(), It.Is<Color>(c => c != Color.Red)), Times.Never);
			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Vector2>(), It.IsAny<Rectangle>(), Color.Red), type == TextureRegionType.Fill ? Times.Never() : Times.AtLeastOnce());
		}

		[Fact]
		public void Draw_DrawsTheTextureBoxOnce_ForASimpleRegion()
		{
			var drawingService = new Mock<IDrawingService>();
			var region = CreateRegion(TextureRegionType.Simple, 100, 100);

			region.Draw(drawingService.Object, null!, new Vector2(10, 20), Color.White);

			VerifyTileDrawn(drawingService, new Vector2(10, 20), new Rectangle(4, 8, 16, 16));
			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Vector2>(), It.IsAny<Rectangle>(), It.IsAny<Color>()), Times.Once);
		}

		[Fact]
		public void Draw_StretchesTheTextureBoxToTheDisplayArea_ForAFillRegion()
		{
			var drawingService = new Mock<IDrawingService>();
			var region = CreateRegion(TextureRegionType.Fill, 50, 60);

			region.Draw(drawingService.Object, null!, new Vector2(10, 20), Color.White);

			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), new Vector2(10, 20), new Rectangle(4, 8, 16, 16), new Vector2(50, 60), Color.White), Times.Once);
		}

		[Fact]
		public void Draw_RepeatsTheTextureBox_ForATileRegionThatDividesEvenly()
		{
			var drawingService = new Mock<IDrawingService>();
			var region = CreateRegion(TextureRegionType.Tile, 32, 32);

			region.Draw(drawingService.Object, null!, new Vector2(100, 200), Color.White);

			var source = new Rectangle(4, 8, 16, 16);
			VerifyTileDrawn(drawingService, new Vector2(100, 200), source);
			VerifyTileDrawn(drawingService, new Vector2(116, 200), source);
			VerifyTileDrawn(drawingService, new Vector2(100, 216), source);
			VerifyTileDrawn(drawingService, new Vector2(116, 216), source);
			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Vector2>(), It.IsAny<Rectangle>(), It.IsAny<Color>()), Times.Exactly(4));
		}

		[Fact]
		public void Draw_DrawsAPartialColumn_WhenTheWidthDoesNotDivideEvenly()
		{
			var drawingService = new Mock<IDrawingService>();
			var region = CreateRegion(TextureRegionType.Tile, 40, 16);

			region.Draw(drawingService.Object, null!, Vector2.Zero, Color.White);

			VerifyTileDrawn(drawingService, new Vector2(0, 0), new Rectangle(4, 8, 16, 16));
			VerifyTileDrawn(drawingService, new Vector2(16, 0), new Rectangle(4, 8, 16, 16));
			VerifyTileDrawn(drawingService, new Vector2(32, 0), new Rectangle(4, 8, 8, 16));
			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Vector2>(), It.IsAny<Rectangle>(), It.IsAny<Color>()), Times.Exactly(3));
		}

		[Fact]
		public void Draw_DrawsAPartialRow_WhenTheHeightDoesNotDivideEvenly()
		{
			var drawingService = new Mock<IDrawingService>();
			var region = CreateRegion(TextureRegionType.Tile, 16, 20);

			region.Draw(drawingService.Object, null!, Vector2.Zero, Color.White);

			VerifyTileDrawn(drawingService, new Vector2(0, 0), new Rectangle(4, 8, 16, 16));
			VerifyTileDrawn(drawingService, new Vector2(0, 16), new Rectangle(4, 8, 16, 4));
			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Vector2>(), It.IsAny<Rectangle>(), It.IsAny<Color>()), Times.Exactly(2));
		}

		[Fact]
		public void Draw_DrawsTheCornerPiece_WhenNeitherSizeDividesEvenly()
		{
			var drawingService = new Mock<IDrawingService>();
			var region = CreateRegion(TextureRegionType.Tile, 40, 20);

			region.Draw(drawingService.Object, null!, Vector2.Zero, Color.White);

			VerifyTileDrawn(drawingService, new Vector2(0, 0), new Rectangle(4, 8, 16, 16));
			VerifyTileDrawn(drawingService, new Vector2(16, 0), new Rectangle(4, 8, 16, 16));
			VerifyTileDrawn(drawingService, new Vector2(32, 0), new Rectangle(4, 8, 8, 16));
			VerifyTileDrawn(drawingService, new Vector2(0, 16), new Rectangle(4, 8, 16, 4));
			VerifyTileDrawn(drawingService, new Vector2(16, 16), new Rectangle(4, 8, 16, 4));
			VerifyTileDrawn(drawingService, new Vector2(32, 16), new Rectangle(4, 8, 8, 4));
			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Vector2>(), It.IsAny<Rectangle>(), It.IsAny<Color>()), Times.Exactly(6));
		}

		[Fact]
		public void Draw_DrawsNothing_ForATileRegionSmallerThanOneTile()
		{
			var drawingService = new Mock<IDrawingService>();
			var region = CreateRegion(TextureRegionType.Tile, 0, 0);

			region.Draw(drawingService.Object, null!, Vector2.Zero, Color.White);

			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Vector2>(), It.IsAny<Rectangle>(), It.IsAny<Color>()), Times.Never);
		}

		[Fact]
		public void ToModel_CopiesTheRegion()
		{
			var region = CreateRegion(TextureRegionType.Fill, 50, 60);

			var model = region.ToModel();

			Assert.Equal(TextureRegionType.Fill, model.TextureRegionType);
			Assert.Equal(new Rectangle(4, 8, 16, 16), model.TextureBox);
			Assert.Equal((50f, 60f), (model.DisplayArea!.Width, model.DisplayArea.Height));
		}
	}
}
