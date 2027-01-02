using Engine.Graphics.Enums;
using Engine.Graphics.Models;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime.Models;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Moq;
using static EngineTests.RunTime.DrawingTestHelpers;

namespace EngineTests.Graphics
{
	public sealed class TextureRegionTests
	{
		private static TextureRegion CreateRegion(TextureRegionMode type, float displayWidth, float displayHeight)
		{
			var result = new TextureRegion
			{
				TextureRegionMode = type,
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
		[InlineData(TextureRegionMode.Simple)]
		[InlineData(TextureRegionMode.Fill)]
		[InlineData(TextureRegionMode.Tile)]
		public void Draw_TintsWithTheColor_ForEveryRegionType(TextureRegionMode type)
		{
			var drawingService = new Mock<IDrawingService>();
			var region = CreateRegion(type, 40, 40);

			region.Draw(CreateDrawContext(drawingService), null!, Vector2.Zero, Color.Red);

			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Vector2>(), It.IsAny<Rectangle>(), It.Is<Color>(c => c != Color.Red)), Times.Never);
			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Vector2>(), It.IsAny<Rectangle>(), It.IsAny<Vector2>(), It.Is<Color>(c => c != Color.Red)), Times.Never);
			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Vector2>(), It.IsAny<Rectangle>(), Color.Red), type == TextureRegionMode.Fill ? Times.Never() : Times.AtLeastOnce());
		}

		[Fact]
		public void Draw_DrawsTheTextureBoxOnce_ForASimpleRegion()
		{
			var drawingService = new Mock<IDrawingService>();
			var region = CreateRegion(TextureRegionMode.Simple, 100, 100);

			region.Draw(CreateDrawContext(drawingService), null!, new Vector2(10, 20), Color.White);

			VerifyTileDrawn(drawingService, new Vector2(10, 20), new Rectangle(4, 8, 16, 16));
			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Vector2>(), It.IsAny<Rectangle>(), It.IsAny<Color>()), Times.Once);
		}

		[Fact]
		public void Draw_StretchesTheTextureBoxToTheDisplayArea_ForAFillRegion()
		{
			var drawingService = new Mock<IDrawingService>();
			var region = CreateRegion(TextureRegionMode.Fill, 50, 60);

			region.Draw(CreateDrawContext(drawingService), null!, new Vector2(10, 20), Color.White);

			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), new Vector2(10, 20), new Rectangle(4, 8, 16, 16), new Vector2(50, 60), Color.White), Times.Once);
		}

		[Fact]
		public void Draw_RepeatsTheTextureBox_ForATileRegionThatDividesEvenly()
		{
			var drawingService = new Mock<IDrawingService>();
			var region = CreateRegion(TextureRegionMode.Tile, 32, 32);

			region.Draw(CreateDrawContext(drawingService), null!, new Vector2(100, 200), Color.White);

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
			var region = CreateRegion(TextureRegionMode.Tile, 40, 16);

			region.Draw(CreateDrawContext(drawingService), null!, Vector2.Zero, Color.White);

			VerifyTileDrawn(drawingService, new Vector2(0, 0), new Rectangle(4, 8, 16, 16));
			VerifyTileDrawn(drawingService, new Vector2(16, 0), new Rectangle(4, 8, 16, 16));
			VerifyTileDrawn(drawingService, new Vector2(32, 0), new Rectangle(4, 8, 8, 16));
			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Vector2>(), It.IsAny<Rectangle>(), It.IsAny<Color>()), Times.Exactly(3));
		}

		[Fact]
		public void Draw_DrawsAPartialRow_WhenTheHeightDoesNotDivideEvenly()
		{
			var drawingService = new Mock<IDrawingService>();
			var region = CreateRegion(TextureRegionMode.Tile, 16, 20);

			region.Draw(CreateDrawContext(drawingService), null!, Vector2.Zero, Color.White);

			VerifyTileDrawn(drawingService, new Vector2(0, 0), new Rectangle(4, 8, 16, 16));
			VerifyTileDrawn(drawingService, new Vector2(0, 16), new Rectangle(4, 8, 16, 4));
			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Vector2>(), It.IsAny<Rectangle>(), It.IsAny<Color>()), Times.Exactly(2));
		}

		[Fact]
		public void Draw_DrawsTheCornerPiece_WhenNeitherSizeDividesEvenly()
		{
			var drawingService = new Mock<IDrawingService>();
			var region = CreateRegion(TextureRegionMode.Tile, 40, 20);

			region.Draw(CreateDrawContext(drawingService), null!, Vector2.Zero, Color.White);

			VerifyTileDrawn(drawingService, new Vector2(0, 0), new Rectangle(4, 8, 16, 16));
			VerifyTileDrawn(drawingService, new Vector2(16, 0), new Rectangle(4, 8, 16, 16));
			VerifyTileDrawn(drawingService, new Vector2(32, 0), new Rectangle(4, 8, 8, 16));
			VerifyTileDrawn(drawingService, new Vector2(0, 16), new Rectangle(4, 8, 16, 4));
			VerifyTileDrawn(drawingService, new Vector2(16, 16), new Rectangle(4, 8, 16, 4));
			VerifyTileDrawn(drawingService, new Vector2(32, 16), new Rectangle(4, 8, 8, 4));
			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Vector2>(), It.IsAny<Rectangle>(), It.IsAny<Color>()), Times.Exactly(6));
		}

		private static DrawContext CreateDrawContextShowing(Mock<IDrawingService> drawingService, Rectangle visibleArea)
		{
			var result = CreateDrawContext(drawingService);
			result.VisibleArea = visibleArea;

			return result;
		}

		[Fact]
		public void Draw_DrawsOnlyTheRepeatsInTheVisibleArea_ForATileRegion()
		{
			var drawingService = new Mock<IDrawingService>();
			var region = CreateRegion(TextureRegionMode.Tile, 64, 64);

			region.Draw(CreateDrawContextShowing(drawingService, new Rectangle(20, 20, 8, 8)), null!, Vector2.Zero, Color.White);

			VerifyTileDrawn(drawingService, new Vector2(16, 16), new Rectangle(4, 8, 16, 16));
			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Vector2>(), It.IsAny<Rectangle>(), It.IsAny<Color>()), Times.Once);
		}

		[Fact]
		public void Draw_SkipsARepeatThatOnlyTouchesTheVisibleArea()
		{
			var drawingService = new Mock<IDrawingService>();
			var region = CreateRegion(TextureRegionMode.Tile, 64, 16);

			// The visible area starts where the second repeat ends and ends where the fourth starts.
			region.Draw(CreateDrawContextShowing(drawingService, new Rectangle(32, 0, 16, 16)), null!, Vector2.Zero, Color.White);

			VerifyTileDrawn(drawingService, new Vector2(32, 0), new Rectangle(4, 8, 16, 16));
			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Vector2>(), It.IsAny<Rectangle>(), It.IsAny<Color>()), Times.Once);
		}

		[Fact]
		public void Draw_DrawsTheCutLastColumn_WhenOnlyItIsVisible()
		{
			var drawingService = new Mock<IDrawingService>();
			var region = CreateRegion(TextureRegionMode.Tile, 40, 16);

			region.Draw(CreateDrawContextShowing(drawingService, new Rectangle(34, 2, 4, 4)), null!, Vector2.Zero, Color.White);

			VerifyTileDrawn(drawingService, new Vector2(32, 0), new Rectangle(4, 8, 8, 16));
			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Vector2>(), It.IsAny<Rectangle>(), It.IsAny<Color>()), Times.Once);
		}

		[Fact]
		public void Draw_UsesTheRegionsCoordinates_WhenCullingRepeats()
		{
			var drawingService = new Mock<IDrawingService>();
			var region = CreateRegion(TextureRegionMode.Tile, 32, 32);

			region.Draw(CreateDrawContextShowing(drawingService, new Rectangle(-100, -100, 90, 90)), null!, new Vector2(-32, -32), Color.White);

			VerifyTileDrawn(drawingService, new Vector2(-32, -32), new Rectangle(4, 8, 16, 16));
			VerifyTileDrawn(drawingService, new Vector2(-16, -32), new Rectangle(4, 8, 16, 16));
			VerifyTileDrawn(drawingService, new Vector2(-32, -16), new Rectangle(4, 8, 16, 16));
			VerifyTileDrawn(drawingService, new Vector2(-16, -16), new Rectangle(4, 8, 16, 16));
			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Vector2>(), It.IsAny<Rectangle>(), It.IsAny<Color>()), Times.Exactly(4));
		}

		[Theory]
		[InlineData(-1000, 0)]
		[InlineData(1000, 0)]
		[InlineData(0, -1000)]
		[InlineData(0, 1000)]
		[InlineData(-1e30f, 1e30f)]
		public void Draw_DrawsNothing_WhenTheTileRegionIsOffScreen(float x, float y)
		{
			var drawingService = new Mock<IDrawingService>();
			var region = CreateRegion(TextureRegionMode.Tile, 64, 64);

			region.Draw(CreateDrawContextShowing(drawingService, new Rectangle(0, 0, 100, 100)), null!, new Vector2(x, y), Color.White);

			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Vector2>(), It.IsAny<Rectangle>(), It.IsAny<Color>()), Times.Never);
		}

		[Fact]
		public void Draw_DrawsNothing_ForATileRegionSmallerThanOneTile()
		{
			var drawingService = new Mock<IDrawingService>();
			var region = CreateRegion(TextureRegionMode.Tile, 0, 0);

			region.Draw(CreateDrawContext(drawingService), null!, Vector2.Zero, Color.White);

			drawingService.Verify(e => e.Draw(It.IsAny<Texture2D>(), It.IsAny<Vector2>(), It.IsAny<Rectangle>(), It.IsAny<Color>()), Times.Never);
		}

		[Fact]
		public void ToModel_CopiesTheRegion()
		{
			var region = CreateRegion(TextureRegionMode.Fill, 50, 60);

			var model = region.ToModel();

			Assert.Equal(TextureRegionMode.Fill, model.TextureRegionMode);
			Assert.Equal(new Rectangle(4, 8, 16, 16), model.TextureBox);
			Assert.Equal((50f, 60f), (model.DisplayArea!.Width, model.DisplayArea.Height));
		}
	}
}
