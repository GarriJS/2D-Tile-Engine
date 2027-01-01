using Common.DiskModels.Tiling;
using Common.Tiling.Constants;
using Engine.Core.Files.Models.Contracts;
using Engine.Physics.Positions.Models;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Common.Tiling.Models
{
	/// <summary>
	/// Represents a tile map layer. Each layer is a drawable on its own draw layer, so other drawables can be drawn between the
	/// layers of a map.
	/// </summary>
	public sealed class TileMapLayer : IAmDrawable, ICanBeSerialized<TileMapLayerModel>
	{
		/// <summary>
		/// Gets or sets the layer's number among its map's layers, which is saved.
		/// </summary>
		public required int Layer { get; set; }

		/// <inheritdoc />
		/// <remarks>It is not saved. A map sets it to its own draw layer plus <see cref="Layer"/> when it creates the layer.</remarks>
		public required int DrawLayer { get; set; }

		/// <summary>
		/// Gets the position the tiles are placed at, which is the map's, so the layer moves with its map.
		/// </summary>
		public required Position Position { get; init; }

		private readonly Dictionary<(int row, int col), Tile> _tiles = [];

		/// <summary>
		/// Gets the tiles by row and column.
		/// </summary>
		public IReadOnlyDictionary<(int row, int col), Tile> Tiles => this._tiles;

		/// <summary>
		/// Adds the tile.
		/// </summary>
		/// <param name="tile">The tile.</param>
		public void AddTile(Tile tile)
		{
			this._tiles[(tile.Row, tile.Column)] = tile;
		}

		/// <inheritdoc />
		/// <remarks>
		/// Only the tiles in the cells the draw context's visible area covers are drawn, so the cost of drawing follows the screen
		/// rather than the size of the map. When the visible area is not known, every tile is drawn.
		/// </remarks>
		public void Draw(GameTime gameTime, DrawContext drawContext)
		{
			if (drawContext.VisibleArea is not Rectangle visibleArea)
			{
				this.DrawEachTile(gameTime, drawContext, null);

				return;
			}

			var visibleCells = this.GetVisibleCells(visibleArea);
			var visibleCellCount = (long)visibleCells.Width * visibleCells.Height;

			// Whichever is fewer: looking up each visible cell, or visiting each tile.
			if (visibleCellCount < this._tiles.Count)
				this.DrawEachVisibleCell(gameTime, drawContext, visibleCells);
			else
				this.DrawEachTile(gameTime, drawContext, visibleCells);
		}

		/// <inheritdoc />
		public TileMapLayerModel ToModel()
		{
			var tileModels = this._tiles.Values.Select(e => e.ToModel())
											  .ToArray();
			var result = new TileMapLayerModel
			{
				Layer = this.Layer,
				Tiles = tileModels
			};

			return result;
		}

		/// <summary>
		/// Gets the cells the visible area covers, as columns (X and width) and rows (Y and height). One more column on the left
		/// and one more row above are included, because a tile graphic is drawn from its cell's top left corner, so one up to two
		/// cells big can reach onto the screen from a cell just off it.
		/// </summary>
		/// <param name="visibleArea">The visible area, in world coordinates.</param>
		/// <returns>The visible cells.</returns>
		private Rectangle GetVisibleCells(Rectangle visibleArea)
		{
			var tileSize = TileConstants.TILE_SIZE;
			var firstColumn = (int)MathF.Floor((visibleArea.Left - this.Position.X) / tileSize) - 1;
			var firstRow = (int)MathF.Floor((visibleArea.Top - this.Position.Y) / tileSize) - 1;
			var lastColumn = (int)MathF.Floor((visibleArea.Right - 1 - this.Position.X) / tileSize);
			var lastRow = (int)MathF.Floor((visibleArea.Bottom - 1 - this.Position.Y) / tileSize);
			var result = new Rectangle
			{
				X = firstColumn,
				Y = firstRow,
				Width = lastColumn - firstColumn + 1,
				Height = lastRow - firstRow + 1,
			};

			return result;
		}

		/// <summary>
		/// Draws the tile in each of the cells, where there is one.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="cells">The cells, as columns (X and width) and rows (Y and height).</param>
		private void DrawEachVisibleCell(GameTime gameTime, DrawContext drawContext, Rectangle cells)
		{
			for (var row = cells.Top; row < cells.Bottom; row++)
				for (var column = cells.Left; column < cells.Right; column++)
					if (true == this._tiles.TryGetValue((row, column), out var tile))
						tile.Draw(gameTime, drawContext, this.Position.Coordinates, Color.White);
		}

		/// <summary>
		/// Draws each tile that is in the cells.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="cells">The cells, as columns (X and width) and rows (Y and height), or null to draw every tile.</param>
		private void DrawEachTile(GameTime gameTime, DrawContext drawContext, Rectangle? cells)
		{
			foreach (var tile in this._tiles.Values)
				if ((cells is null) ||
					(true == cells.Value.Contains(tile.Column, tile.Row)))
					tile.Draw(gameTime, drawContext, this.Position.Coordinates, Color.White);
		}
	}
}
