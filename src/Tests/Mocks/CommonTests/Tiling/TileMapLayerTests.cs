using Common.Tiling.Constants;
using Common.Tiling.Models;
using Engine.Graphics.Models.Contracts;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.Physics.Positions.Models;
using Engine.RunTime.Models;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;

namespace CommonTests.Tiling
{
	public sealed class TileMapLayerTests
	{
		private static TileMapLayer CreateLayer(float x = 0, float y = 0)
		{
			var result = new TileMapLayer
			{
				Layer = 0,
				DrawLayer = 0,
				Position = new Position { Coordinates = new Vector2(x, y) },
			};

			return result;
		}

		/// <summary>
		/// Adds a tile at each of the cells, all sharing one graphic that records the cell of each tile drawn.
		/// </summary>
		/// <param name="layer">The layer.</param>
		/// <param name="cells">The cells, as row and column.</param>
		/// <returns>The cells drawn, filled in as the layer draws.</returns>
		private static List<(int row, int column)> AddRecordingTiles(TileMapLayer layer, IEnumerable<(int row, int column)> cells)
		{
			var drawnCells = new List<(int row, int column)>();
			var graphic = new Mock<IAmAGraphic>();
			graphic.Setup(e => e.Draw(It.IsAny<GameTime>(), It.IsAny<DrawContext>(), It.IsAny<Vector2>(), It.IsAny<Color>(), It.IsAny<Vector2>()))
				   .Callback<GameTime, DrawContext, Vector2, Color, Vector2>((_, _, _, _, offset) => drawnCells.Add(((int)offset.Y / TileConstants.TILE_SIZE, (int)offset.X / TileConstants.TILE_SIZE)));

			foreach (var (row, column) in cells)
			{
				var tile = new Tile
				{
					Row = row,
					Column = column,
					Area = new SubArea { Width = 32, Height = 32 },
					Graphic = graphic.Object,
				};
				layer.AddTile(tile);
			}

			return drawnCells;
		}

		private static IEnumerable<(int row, int column)> GetGrid(int first, int last)
		{
			for (var row = first; row <= last; row++)
				for (var column = first; column <= last; column++)
					yield return (row, column);
		}

		private static DrawContext CreateDrawContext(Rectangle? visibleArea)
		{
			var result = new DrawContext(new Mock<IDrawingService>().Object, null!, null!)
			{
				VisibleArea = visibleArea,
			};

			return result;
		}

		[Fact]
		public void Draw_DrawsEveryTile_WhenTheVisibleAreaIsNotKnown()
		{
			var layer = CreateLayer();
			var drawnCells = AddRecordingTiles(layer, GetGrid(0, 5));

			layer.Draw(new GameTime(), CreateDrawContext(null));

			Assert.Equal(36, drawnCells.Count);
		}

		[Fact]
		public void Draw_DrawsTheVisibleCellsAndOneMoreAboveAndLeft_WhenTheLayerHasMoreTilesThanVisibleCells()
		{
			var layer = CreateLayer();
			var drawnCells = AddRecordingTiles(layer, GetGrid(0, 9));

			// Cells 2 and 3 across and down are on screen, so 1 to 3 are drawn: 9 cells, far fewer than the 100 tiles.
			layer.Draw(new GameTime(), CreateDrawContext(new Rectangle(64, 64, 64, 64)));

			Assert.Equal(GetGrid(1, 3).OrderBy(e => e), drawnCells.OrderBy(e => e));
		}

		[Fact]
		public void Draw_DrawsOnlyTheTilesInTheVisibleCells_WhenTheLayerHasFewerTilesThanVisibleCells()
		{
			var layer = CreateLayer();
			var drawnCells = AddRecordingTiles(layer, [(0, 0), (2, 2), (9, 9)]);

			layer.Draw(new GameTime(), CreateDrawContext(new Rectangle(64, 64, 64, 64)));

			Assert.Equal([(2, 2)], drawnCells);
		}

		[Fact]
		public void Draw_FindsTheVisibleCells_FromTheLayersPosition()
		{
			var layer = CreateLayer(1000, 1000);
			var drawnCells = AddRecordingTiles(layer, [(0, 0)]);

			layer.Draw(new GameTime(), CreateDrawContext(new Rectangle(0, 0, 100, 100)));
			var drawnAtTheOrigin = drawnCells.Count;
			layer.Draw(new GameTime(), CreateDrawContext(new Rectangle(1000, 1000, 100, 100)));

			Assert.Equal(0, drawnAtTheOrigin);
			Assert.Equal([(0, 0)], drawnCells);
		}
	}
}
