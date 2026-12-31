using Common.UserInterface.Models;

namespace LevelEditor.Scenes.Services.Contracts
{
	/// <summary>
	/// Builds, shows and hides the level editor's side panels: the tile grid controls, the saved levels list and the
	/// spritesheet buttons.
	/// </summary>
	public interface ISceneEditorPanelService
	{
		/// <summary>
		/// Gets the tile grid panel.
		/// </summary>
		/// <returns>The panel model.</returns>
		public PanelNodeModel GetTileGridPanelModel();

		/// <summary>
		/// Gets the saved levels panel, listing the tile maps currently on disk.
		/// </summary>
		/// <returns>The panel model.</returns>
		public PanelNodeModel GetSavedLevelsPanelModel();

		/// <summary>
		/// Rebuilds the saved levels panel.
		/// </summary>
		public void RefreshSavedLevelsPanel();

		/// <summary>
		/// Adds the panels used while editing a scene.
		/// </summary>
		public void ShowSceneEditPanels();

		/// <summary>
		/// Removes the panels used while editing a scene.
		/// </summary>
		public void HideSceneEditPanels();
	}
}
