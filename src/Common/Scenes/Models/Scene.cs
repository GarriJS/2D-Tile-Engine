using Common.Tiling.Models;

namespace Common.Scenes.Models
{
	/// <summary>
	/// Represents a level being played or edited: its tile map, and the name the map was saved under.
	/// </summary>
	public sealed class Scene
	{
		/// <summary>
		/// Gets or sets the scene name.
		/// </summary>
		public required string SceneName { get; set; }

		/// <summary>
		/// Gets or sets the tile map.
		/// </summary>
		public required TileMap TileMap { get; set; }

		/// <summary>
		/// Gets or sets the name the tile map was loaded from or last saved as, if it has been.
		/// </summary>
		public string SavedTileMapName { get; set; }
	}
}
