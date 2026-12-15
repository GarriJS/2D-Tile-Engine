using Engine.DiskModels;
using Engine.DiskModels.Monogame.Converters;
using System.Text.Json;

namespace Common.DiskModels.Tiling.Options
{
	/// <summary>
	/// Contains the serialization options for tiling.
	/// </summary>
	public static class TilingOptions
	{
		/// <summary>
		/// Creates the tile map serialization options.
		/// </summary>
		/// <param name="diskModelTypeResolver">The disk model type resolver.</param>
		/// <returns>The serialization options.</returns>
		public static JsonSerializerOptions CreateTileMapOptions(DiskModelTypeResolver diskModelTypeResolver)
		{
			var result = new JsonSerializerOptions
			{
				Converters = { new RectangleJsonConverter() },
				TypeInfoResolver = diskModelTypeResolver,
				WriteIndented = true
			};

			return result;
		}
	}
}
