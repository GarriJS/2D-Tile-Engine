using Common.DiskModels.Tiling;
using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Drawing.Abstract;
using Engine.DiskModels.Drawing.Comparers;
using Engine.Physics.Areas.Models.Contracts;
using Engine.Physics.Positions.Models;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Common.Tiling.Models
{
	/// <summary>
	/// Represents a tileModel map.
	/// </summary>
	public sealed class TileMap : IAmDrawable, IHaveArea, ICanBeSerialized<TileMapModel>
	{
		/// <inheritdoc />
		public required int DrawLayer { get; set; }

		/// <summary>
		/// Gets or sets the tileModel map name.
		/// </summary>
		public required string TileMapName { get; set; }

		/// <inheritdoc />
		public Position Position { get => this.Area.Position; }

		/// <inheritdoc />
		public required IAmAArea Area { get; set; }

		private readonly Dictionary<int, TileMapLayer> _tileMapLayers = [];

		/// <summary>
		/// Gets the tile map layers by layer number.
		/// </summary>
		public IReadOnlyDictionary<int, TileMapLayer> TileMapLayers => this._tileMapLayers;

		/// <summary>
		/// Adds the tile.
		/// </summary>
		/// <param name="layer">The layer of the tile.</param>
		/// <param name="tile">The tile.</param>
		public void AddTile(int layer, Tile tile)
		{
			if (true == this._tileMapLayers.TryGetValue(layer, out var tileMapLayer))
			{
				tileMapLayer.AddTile(tile);

				return;
			}

			tileMapLayer = new TileMapLayer
			{
				Layer = layer
			};
			tileMapLayer.AddTile(tile);
			this._tileMapLayers[layer] = tileMapLayer;
		}

		/// <summary>
		/// Adds a whole layer. Throws if the map already has a layer with the same number.
		/// </summary>
		/// <param name="tileMapLayer">The tile map layer.</param>
		internal void AddLayer(TileMapLayer tileMapLayer)
		{
			this._tileMapLayers.Add(tileMapLayer.Layer, tileMapLayer);
		}

		/// <inheritdoc />
		public void Draw(GameTime gameTime, DrawContext drawContext)
		{
			foreach (var tileMapLayer in this._tileMapLayers.Values)
				tileMapLayer.Draw(gameTime, drawContext, this.Position.Coordinates, Color.White);
		}

		/// <inheritdoc />
		public TileMapModel ToModel()
		{
			var tileMapLayerModels = this._tileMapLayers.Values.Select(e => e.ToModel())
															  .ToArray();
			var tileModels = tileMapLayerModels.SelectMany(e => e.Tiles)
											   .ToArray();
			var uniqueImages = new Dictionary<ImageBaseModel, int>(new ImageModelComparer());
			var tileImageMappings = new Dictionary<int, GraphicBaseModel>();
			var nextId = 1;

			foreach (var tileModel in tileModels)
				if (tileModel.Graphic is ImageBaseModel imageModel)
				{
					if (false == uniqueImages.TryGetValue(imageModel, out var imageId))
					{
						imageId = nextId++;
						uniqueImages[imageModel] = imageId;
						tileImageMappings[imageId] = imageModel;
					}

					tileModel.GraphicId = imageId;
				}

			var result = new TileMapModel
			{
				TileMapName = this.TileMapName,
				TileMapLayers = tileMapLayerModels,
				Graphics = tileImageMappings,
			};

			return result;
		}
	}
}
