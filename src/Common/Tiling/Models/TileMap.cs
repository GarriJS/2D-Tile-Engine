using Common.DiskModels.Tiling;
using Engine.Core.Files.Models.Contracts;
using Engine.DiskModels.Drawing.Abstract;
using Engine.DiskModels.Drawing.Comparers;
using Engine.Physics.Areas.Models.Contracts;
using Engine.Physics.Positions.Models;
using Engine.Physics.Positions.Models.Contracts;
using Engine.RunTime.Models.Contracts;
using System.Collections.Generic;
using System.Linq;

namespace Common.Tiling.Models
{
	/// <summary>
	/// Represents a grid of tiles in stacked layers, all sharing the map's position.
	/// </summary>
	/// <remarks>
	/// It is drawn as a group: each layer is its own drawable, so add the map to a draw service with
	/// <c>AddDrawableGroup</c>. Add the map again after a tile creates a new layer.
	/// </remarks>
	public sealed class TileMap : IHaveDrawables, IHavePosition, ICanBeSerialized<TileMapModel>
	{
		/// <summary>
		/// Gets or sets the draw layer of the map's layer 0. Each layer draws on this plus its <see cref="TileMapLayer.Layer"/>.
		/// </summary>
		/// <remarks>
		/// A layer's draw layer is set when the layer is created, so changing this later does not move existing layers.
		/// </remarks>
		public required int DrawLayer { get; set; }

		/// <summary>
		/// Gets or sets the tile map name.
		/// </summary>
		public required string TileMapName { get; set; }

		/// <inheritdoc />
		public Position Position { get => this.Area.Position; }

		/// <summary>
		/// Gets the area.
		/// </summary>
		/// <remarks>It can only be given when the map is built, as its layers share its position.</remarks>
		public required IAmAArea Area { get; init; }

		private readonly Dictionary<int, TileMapLayer> _tileMapLayers = [];

		/// <summary>
		/// The layers as drawables, kept alongside <see cref="_tileMapLayers"/> so reading <see cref="Drawables"/> allocates
		/// nothing.
		/// </summary>
		private readonly List<IAmDrawable> _drawables = [];

		/// <summary>
		/// Gets the tile map layers by layer number.
		/// </summary>
		public IReadOnlyDictionary<int, TileMapLayer> TileMapLayers => this._tileMapLayers;

		/// <inheritdoc />
		public IReadOnlyList<IAmDrawable> Drawables { get => this._drawables; }

		/// <summary>
		/// Adds the tile, creating its layer if the map does not have it yet.
		/// </summary>
		/// <remarks>A new layer is not drawn until the map is added to the draw service again.</remarks>
		/// <param name="layer">The layer of the tile.</param>
		/// <param name="tile">The tile.</param>
		public void AddTile(int layer, Tile tile)
		{
			if (false == this._tileMapLayers.TryGetValue(layer, out var tileMapLayer))
			{
				tileMapLayer = this.CreateLayer(layer);
				this.AddLayer(tileMapLayer);
			}

			tileMapLayer.AddTile(tile);
		}

		/// <summary>
		/// Creates an empty layer placed at the map's position, on the map's draw layer plus the layer number. It is not added to
		/// the map.
		/// </summary>
		/// <param name="layer">The layer number.</param>
		/// <returns>The tile map layer.</returns>
		internal TileMapLayer CreateLayer(int layer)
		{
			var tileMapLayer = new TileMapLayer
			{
				Layer = layer,
				DrawLayer = this.DrawLayer + layer,
				Position = this.Position,
			};

			return tileMapLayer;
		}

		/// <summary>
		/// Adds a whole layer, which should come from <see cref="CreateLayer"/> so it shares the map's position. Throws if the
		/// map already has a layer with the same number.
		/// </summary>
		/// <param name="tileMapLayer">The tile map layer.</param>
		internal void AddLayer(TileMapLayer tileMapLayer)
		{
			this._tileMapLayers.Add(tileMapLayer.Layer, tileMapLayer);
			this._drawables.Add(tileMapLayer);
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
