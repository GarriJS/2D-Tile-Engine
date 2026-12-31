using Common.DiskModels.Tiling;
using Engine.DiskModels;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.DiskModels.Physics;
using Engine.Graphics.Enums;
using Microsoft.Xna.Framework;

namespace LevelEditorTests.Scenes
{
	/// <summary>
	/// Represents helpers shared by the scene tests.
	/// </summary>
	public static class SceneTestHelpers
	{
		/// <summary>
		/// Creates a disk model type resolver that knows the engine and common disk models.
		/// </summary>
		/// <returns>The resolver.</returns>
		public static DiskModelTypeResolver CreateDiskModelTypeResolver()
		{
			var result = new DiskModelTypeResolver();
			result.RegisterAssembly(typeof(BaseDiskModel).Assembly);
			result.RegisterAssembly(typeof(TileMapModel).Assembly);

			return result;
		}

		/// <summary>
		/// Creates a tile map model with one image graphic.
		/// </summary>
		/// <param name="tileMapName">The tile map name.</param>
		/// <returns>The tile map model.</returns>
		public static TileMapModel CreateTileMapModel(string tileMapName)
		{
			var displayArea = new SubAreaModel
			{
				Width = 32,
				Height = 32,
			};
			var textureBox = new Rectangle
			{
				X = 0,
				Y = 0,
				Width = 16,
				Height = 16,
			};
			var textureRegion = new TextureRegionModel
			{
				TextureRegionType = TextureRegionType.Tile,
				TextureBox = textureBox,
				DisplayArea = displayArea,
			};
			var image = new SimpleImageModel
			{
				TextureName = "grass",
				TextureRegion = textureRegion,
			};
			var graphics = new Dictionary<int, GraphicBaseModel>
			{
				[1] = image,
			};
			var result = new TileMapModel
			{
				TileMapName = tileMapName,
				TileMapLayers = [],
				Graphics = graphics,
			};

			return result;
		}
	}
}
