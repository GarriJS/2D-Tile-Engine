using Common.DiskModels.Tiling;

namespace LevelEditor.Scenes.Services.Contracts
{
	/// <summary>
	/// Saves, loads and lists the tile maps the level editor works on, by name.
	/// </summary>
	public interface ITileMapStorageService
	{
		/// <summary>
		/// Gets the names of the tile maps saved on disk.
		/// </summary>
		/// <returns>The saved tile map names.</returns>
		public string[] GetSavedTileMapNames();

		/// <summary>
		/// Determines whether a tile map has been saved under the name.
		/// </summary>
		/// <param name="tileMapName">The tile map name.</param>
		/// <returns>A value indicating whether the tile map exists.</returns>
		public bool SavedTileMapExists(string tileMapName);

		/// <summary>
		/// Saves the tile map model under its own tile map name.
		/// </summary>
		/// <param name="tileMapModel">The tile map model.</param>
		/// <returns>A value indicating whether the tile map model was saved.</returns>
		public bool SaveTileMap(TileMapModel tileMapModel);

		/// <summary>
		/// Loads the tile map model.
		/// </summary>
		/// <param name="tileMapName">The tile map name.</param>
		/// <returns>The tile map model, or null when the file is missing or cannot be read.</returns>
		public TileMapModel LoadTileMapModel(string tileMapName);
	}
}
