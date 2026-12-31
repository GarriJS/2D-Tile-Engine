using Common.Tiling.Models;
using Engine.Graphics.Models.Contracts;
using Engine.Physics.Areas.Models;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.Physics.Positions.Models;
using Engine.RunTime.Models;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;

namespace CommonTests.Tiling
{
	public class TileMapTests
	{
		private static TileMap CreateTileMap(int drawLayer = 0, float x = 0, float y = 0)
		{
			var area = new SimpleArea
			{
				Width = 0,
				Height = 0,
				Position = new Position { Coordinates = new Vector2(x, y) },
			};
			var result = new TileMap
			{
				TileMapName = "test",
				DrawLayer = drawLayer,
				Area = area,
			};

			return result;
		}

		private static Tile CreateTile(int row, int column, IAmAGraphic? graphic = null)
		{
			var result = new Tile
			{
				Row = row,
				Column = column,
				Area = new SubArea { Width = 32, Height = 32 },
				Graphic = graphic ?? new Mock<IAmAGraphic>().Object,
			};

			return result;
		}

		[Fact]
		public void AddTile_CreatesALayer_OnTheMapsDrawLayerPlusTheLayerNumber()
		{
			var tileMap = CreateTileMap(drawLayer: 10);

			tileMap.AddTile(2, CreateTile(0, 0));

			Assert.Equal(12, tileMap.TileMapLayers[2].DrawLayer);
		}

		[Fact]
		public void AddTile_CreatesALayer_ThatSharesTheMapsPosition()
		{
			var tileMap = CreateTileMap();

			tileMap.AddTile(1, CreateTile(0, 0));

			Assert.Same(tileMap.Position, tileMap.TileMapLayers[1].Position);
		}

		[Fact]
		public void AddTile_AddsEachNewLayerToTheDrawables_Once()
		{
			var tileMap = CreateTileMap();

			tileMap.AddTile(1, CreateTile(0, 0));
			tileMap.AddTile(1, CreateTile(0, 1));
			tileMap.AddTile(2, CreateTile(0, 0));

			Assert.Equal([tileMap.TileMapLayers[1], tileMap.TileMapLayers[2]], tileMap.Drawables);
		}

		[Fact]
		public void LayerDraw_PlacesTheTilesAtTheMapsPosition_AfterTheMapMoves()
		{
			var graphic = new Mock<IAmAGraphic>();
			var tileMap = CreateTileMap();
			tileMap.AddTile(1, CreateTile(0, 0, graphic.Object));
			var drawContext = new DrawContext(new Mock<IDrawingService>().Object, null!, null!);

			tileMap.Position.Coordinates = new Vector2(100, 200);
			tileMap.TileMapLayers[1].Draw(new GameTime(), drawContext);

			graphic.Verify(e => e.Draw(It.IsAny<GameTime>(), drawContext, new Vector2(100, 200), Color.White, Vector2.Zero), Times.Once);
		}
	}
}
