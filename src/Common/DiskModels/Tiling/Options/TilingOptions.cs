using Engine.DiskModels;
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
			var result = new JsonSerializerOptions(diskModelTypeResolver.SerializerOptions)
			{
				WriteIndented = true
			};

			return result;
		}
	}
}
