using Common.UserInterface.Enums;
using Common.UserInterface.Layout;
using Common.UserInterface.Models;
using Common.UserInterface.Services.Contracts;
using LevelEditor.Core.Constants;
using LevelEditor.LevelEditorContent.Images.Manifests;
using LevelEditor.Scenes.Services.Contracts;
using LevelEditor.Spritesheets.Services;
using LevelEditor.Spritesheets.Services.Contracts;
using LevelEditor.UserInterface;

namespace LevelEditor.Scenes.Services
{
	/// <summary>
	/// Represents a scene editor panel service.
	/// </summary>
	/// <remarks>
	/// Initializes a new instance of the scene editor panel service.
	/// </remarks>
	/// <param name="uiService">The ui service.</param>
	/// <param name="tileMapStorageService">The tile map storage service.</param>
	/// <param name="spritesheetButtonService">The spritesheet button service.</param>
	public sealed class SceneEditorPanelService(IUiService uiService, ITileMapStorageService tileMapStorageService, ISpritesheetButtonService spritesheetButtonService) : ISceneEditorPanelService
	{
		private readonly IUiService _uiService = uiService;
		private readonly ITileMapStorageService _tileMapStorageService = tileMapStorageService;
		private readonly ISpritesheetButtonService _spritesheetButtonService = spritesheetButtonService;

		/// <summary>
		/// The tile grid panel name.
		/// </summary>
		public const string TileGridPanelName = "Tile Grid User Interface Panel";

		/// <summary>
		/// The saved levels panel name.
		/// </summary>
		public const string SavedLevelsPanelName = "Saved Levels Panel";

		/// <summary>
		/// The name of the spritesheet whose tiles are offered while editing a scene.
		/// </summary>
		private const string DefaultSpritesheetName = "dark_grass_simplified";

		/// <summary>
		/// The width of a saved level button, in pixels.
		/// </summary>
		private const int SavedLevelButtonWidth = 200;

		/// <summary>
		/// The height of a saved level button, in pixels.
		/// </summary>
		private const int SavedLevelButtonHeight = 48;

		/// <summary>
		/// The height the saved levels panel grows to before its list scrolls, in pixels.
		/// </summary>
		private const int SavedLevelsMaxHeight = 400;

		/// <summary>
		/// Gets the tile grid panel.
		/// </summary>
		/// <returns>The panel model.</returns>
		public PanelNodeModel GetTileGridPanelModel()
		{
			var toggleButton = LevelEditorUiFactory.Button("Toggle Tile Grid Button", DarkBlueButtonsManifest.UnpressedTabButton, DarkBlueButtonsManifest.PressedTabButton, UiEventName.ToggleTileGridClick);

			var frame = LevelEditorUiFactory.Frame(
				TileGridPanelName,
				UiAnchor.BottomRight,
				LevelEditorUiFactory.Card(
					"Toggle Tile Grid Row",
					UiDirection.Row,
					16,
					new UiEdges(16, 8, 8, 8),
					LevelEditorUiFactory.Label("Create Element Label", "Toggle Tile Grid"),
					toggleButton));

			return frame;
		}

		/// <summary>
		/// Gets the saved levels panel, listing the tile maps currently on disk.
		/// </summary>
		/// <returns>The panel model.</returns>
		public PanelNodeModel GetSavedLevelsPanelModel()
		{
			var header = LevelEditorUiFactory.Row(
				"Levels Header",
				UiJustify.Center,
				0,
				LevelEditorUiFactory.Label("Saved Levels Element", "Saved Levels"));
			var savedTileMapButtons = this.GetSavedTileMapButtons();
			var list = new PanelNodeModel
			{
				Id = "Saved Levels List",
				Direction = UiDirection.Column,
				Gap = 6,
				Align = UiAlign.Center,
				Scrollable = true,
				Children = savedTileMapButtons
			};
			var card = LevelEditorUiFactory.Card("Saved Levels Card", UiDirection.Column, 12, new UiEdges(16, 14, 16, 14), header, list);

			// The list scrolls when there are more levels than fit.
			var frame = LevelEditorUiFactory.Frame(SavedLevelsPanelName, UiAnchor.BottomLeft, card);
			frame.MaxHeight = SavedLevelsMaxHeight;

			return frame;
		}

		/// <summary>
		/// Rebuilds the saved levels panel.
		/// </summary>
		public void RefreshSavedLevelsPanel()
		{
			var savedLevelsPanelModel = this.GetSavedLevelsPanelModel();

			_ = this._uiService.Remove(SavedLevelsPanelName);
			_ = this._uiService.AddPanel(savedLevelsPanelModel);
		}

		/// <summary>
		/// Adds the panels used while editing a scene.
		/// </summary>
		public void ShowSceneEditPanels()
		{
			var spritesheetPanelModel = this._spritesheetButtonService.GetSpritesheetPanelModel(DefaultSpritesheetName);
			var tileGridPanelModel = this.GetTileGridPanelModel();

			_ = this._uiService.AddPanel(spritesheetPanelModel);
			_ = this._uiService.AddPanel(tileGridPanelModel);
		}

		/// <summary>
		/// Removes the panels used while editing a scene.
		/// </summary>
		public void HideSceneEditPanels()
		{
			_ = this._uiService.Remove(SpritesheetButtonService.SpritesheetPanelName);
			_ = this._uiService.Remove(TileGridPanelName);
		}

		/// <summary>
		/// Gets a button for each saved tile map.
		/// </summary>
		/// <returns>The buttons.</returns>
		private UiNodeModel[] GetSavedTileMapButtons()
		{
			var savedTileMapNames = this._tileMapStorageService.GetSavedTileMapNames();
			var buttons = new UiNodeModel[savedTileMapNames.Length];

			for (var i = 0; i < savedTileMapNames.Length; i++)
				buttons[i] = LevelEditorUiFactory.TextButton(savedTileMapNames[i], savedTileMapNames[i], UiEventName.LoadSceneClick, SavedLevelButtonWidth, SavedLevelButtonHeight);

			return buttons;
		}
	}
}
