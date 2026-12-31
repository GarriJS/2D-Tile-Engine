using Common.Scenes.Models;
using Common.Tiling.Models;
using Engine.Core.Contracts;
using LevelEditor.Scenes.Models;

namespace LevelEditor.Scenes.Services.Contracts
{
	/// <summary>
	/// Owns the level being edited: creates, sets and unloads it, and puts back the editing controls and panels around it.
	/// </summary>
	public interface ISceneEditService : ILoadContent
	{
		/// <summary>
		/// Gets the current scene.
		/// </summary>
		public Scene CurrentScene { get; }

		/// <summary>
		/// Gets the component that places tiles.
		/// </summary>
		public AddTileComponent AddTileComponent { get; }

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
	}
}
