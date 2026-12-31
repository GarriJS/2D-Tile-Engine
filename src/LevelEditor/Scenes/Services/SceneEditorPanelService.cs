using Common.UserInterface.Enums;
using Common.UserInterface.Layout;
using Common.UserInterface.Models;
using Common.UserInterface.Services.Contracts;
using Engine.Graphics.Services.Contracts;
using LevelEditor.Core.Constants;
using LevelEditor.LevelEditorContent.Images.Manifests;
using LevelEditor.Scenes.Services.Contracts;
using LevelEditor.Spritesheets.Services;
using LevelEditor.Spritesheets.Services.Contracts;
using LevelEditor.UserInterface;

namespace LevelEditor.Scenes.Services
{
	/// <summary>
	/// Builds the level editor's panels as user interface models and adds them to or removes them from the screen.
	/// </summary>
	/// <param name="uiService">The ui service.</param>
	/// <param name="tileMapStorageService">The tile map storage service.</param>
	/// <param name="spritesheetButtonService">The spritesheet button service.</param>
	/// <param name="imageService">The image service, which builds button images to measure them.</param>
	public sealed class SceneEditorPanelService(IUiService uiService, ITileMapStorageService tileMapStorageService, ISpritesheetButtonService spritesheetButtonService, IImageService imageService) : ISceneEditorPanelService
	{
		private readonly IUiService _uiService = uiService;
		private readonly ITileMapStorageService _tileMapStorageService = tileMapStorageService;
		private readonly ISpritesheetButtonService _spritesheetButtonService = spritesheetButtonService;
		private readonly IImageService _imageService = imageService;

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

		/// <inheritdoc />
		public PanelNodeModel GetTileGridPanelModel()
		{
			var toggleButton = LevelEditorUiFactory.Button(this._imageService, "Toggle Tile Grid Button", DarkBlueButtonsManifest.UnpressedTabButton, DarkBlueButtonsManifest.PressedTabButton, UiEventName.ToggleTileGridClick);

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

		/// <inheritdoc />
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

		/// <inheritdoc />
		public void RefreshSavedLevelsPanel()
		{
			var savedLevelsPanelModel = this.GetSavedLevelsPanelModel();

			_ = this._uiService.Remove(SavedLevelsPanelName);
			_ = this._uiService.AddPanel(savedLevelsPanelModel);
		}

		/// <inheritdoc />
		public void ShowSceneEditPanels()
		{
			var spritesheetPanelModel = this._spritesheetButtonService.GetSpritesheetPanelModel(DefaultSpritesheetName);
			var tileGridPanelModel = this.GetTileGridPanelModel();

			_ = this._uiService.AddPanel(spritesheetPanelModel);
			_ = this._uiService.AddPanel(tileGridPanelModel);
		}

		/// <inheritdoc />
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
