using Common.DiskModels.Tiling;
using Engine.Core.Files.Models.Contract;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Common.Tiling.Models
{
	/// <summary>
	/// Represents a tile map layer.
	/// </summary>
	public sealed class TileMapLayer: IAmSubDrawable, ICanBeSerialized<TileMapLayerModel>
	{
		/// <summary>
		/// Gets or sets the layer.
		/// </summary>
		public required int Layer { get; set; }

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
		public void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			foreach (var tile in this._tiles.Values)
				tile.Draw(gameTime, drawContext, coordinates, color, offset);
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
	}
}
