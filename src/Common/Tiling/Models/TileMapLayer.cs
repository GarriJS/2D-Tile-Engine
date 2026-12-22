using Common.DiskModels.Tiling;
using Engine.Core.Files.Models.Contract;
using Engine.Physics.Positions.Models;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;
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
		public void Draw(GameTime gameTime, DrawContext drawContext)
		{
			foreach (var tile in this._tiles.Values)
				tile.Draw(gameTime, drawContext, this.Position.Coordinates, Color.White);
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
