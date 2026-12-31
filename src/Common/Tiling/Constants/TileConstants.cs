using Engine.Physics.Areas.Models.SubAreas;

namespace Common.Tiling.Constants
{
	/// <summary>
	/// Contains the size every tile is, in pixels. Tile maps, the tile grid and tile placement all assume it.
	/// </summary>
	public static class TileConstants
	{
		/// <summary>
		/// Gets the tile size.
		/// </summary>
		public static int TILE_SIZE { get; } = 32;

		/// <summary>
		/// Gets the tile area.
		/// </summary>
		/// <remarks>Each read gets a new area, as areas can be changed and one shared area would change every tile's.</remarks>
		public static SubArea TILE_AREA
		{
			get => new()
			{
				Width = TILE_SIZE,
				Height = TILE_SIZE,
			};
		}
	}
}
