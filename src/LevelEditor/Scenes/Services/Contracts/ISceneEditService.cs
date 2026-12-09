using Common.Controls.CursorInteractions.Models;
using Common.DiskModels.Tiling;
using Common.DiskModels.UserInterface;
using Common.Scenes.Models;
using Common.Tiling.Models;
using Common.UserInterface.Models;
using Engine.Core.Contracts;
using LevelEditor.Scenes.Models;

namespace LevelEditor.Scenes.Services.Contracts
{
	/// <summary>
	/// Represents a scene edit service.
	/// </summary>
	public interface ISceneEditService : ILoadContent
	{
		/// <summary>
		/// Gets the current scene.
		/// </summary>
		public Scene CurrentScene { get; }

		/// <summary>
		/// Gets the add tile Block.
		/// </summary>
		public AddTileComponent AddTileComponent { get; }

		/// <summary>
		/// Gets the tile grid user interface zone.
		/// </summary>
		/// <returns>The user interface zone.</returns>
		public UiZone GetTileGridUserInterfaceZone();

		/// <summary>
		/// Gets the saved levels zone, listing the tile maps currently on disk.
		/// </summary>
		/// <returns>The user interface zone model.</returns>
		public UiZoneModel GetSavedLevelsZoneModel();

		/// <summary>
		/// Rebuilds the saved levels zone.
		/// </summary>
		public void RefreshSavedLevelsZone();

		/// <summary>
		/// Determines whether a tile map has been saved under the name.
		/// </summary>
		/// <param name="tileMapName">The tile map name.</param>
		/// <returns>A value indicating whether the tile map exists.</returns>
		public bool SavedTileMapExists(string tileMapName);

		/// <summary>
		/// Creates a new scene.
		/// </summary>
		/// <param name="setCurrent">A value indicating whether to set the new scene as the current scene.</param>
		/// <param name="sceneName">The scene name.</param>
		/// <returns>The new scene.</returns>
		public Scene CreateNewScene(bool setCurrent, string sceneName = null);

		/// <summary>
		/// Creates a new scene.
		/// </summary>
		/// <param name="setCurrent">A value indicating whether to set the new scene as the current scene.</param>
		/// <param name="tileMap">The tile map of the scene.</param>
		/// <param name="sceneName">The scene name.</param>
		/// <returns>The new scene.</returns>
		public Scene CreateNewScene(bool setCurrent, TileMap tileMap, string sceneName = null);

		/// <summary>
		/// Saves the scene.
		/// </summary>
		/// <param name="scene">The scene.</param>
		/// <returns>A value indicating whether the scene was saved or not.</returns>
		public bool SaveScene(Scene scene);

		/// <summary>
		/// Restores the scene editing controls.
		/// </summary>
		public void RestoreSceneEditControls();

		/// <summary>
		/// Unloads the current scene along with its editing user interface.
		/// </summary>
		public void UnloadCurrentScene();

        /// <summary>
        /// Sets the current scene.
        /// </summary>
        /// <param name="scene"></param>
        public void SetCurrentScene(Scene scene);

		/// <summary>
		/// Loads the tile map model.
		/// </summary>
		/// <param name="tileMapName">The tile map name.</param>
		/// <returns>The tile map model.</returns>
		public TileMapModel LoadTileMapModel(string tileMapName);
	}
}
