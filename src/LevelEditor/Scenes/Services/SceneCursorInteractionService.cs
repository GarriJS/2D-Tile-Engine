using BaseContent.BaseContentConstants.Fonts;
using BaseContent.BaseContentConstants.Images;
using Common.Tiling.Services.Contracts;
using Common.UserInterface.Enums;
using Common.UserInterface.Layout;
using Common.UserInterface.Models;
using Common.UserInterface.Nodes;
using Common.UserInterface.Services.Contracts;
using Engine.Core.Files.Services.Contracts;
using Engine.Graphics.Enum;
using LevelEditor.Core.Constants;
using LevelEditor.Scenes.Services.Contracts;
using LevelEditor.UserInterface;
using System;

namespace LevelEditor.Scenes.Services
{
	/// <summary>
	/// Represents cursor interaction scene service.
	/// </summary>
	/// <remarks>
	/// Initializes a new instance of the cursor interaction scene service.
	/// </remarks>
	/// <param name="sceneEditService">The scene edit service.</param>
	/// <param name="tileMapStorageService">The tile map storage service.</param>
	/// <param name="sceneEditorPanelService">The scene editor panel service.</param>
	/// <param name="tileService">The tile service.</param>
	/// <param name="uiService">The ui service.</param>
	/// <param name="jsonService">The json service.</param>
	public sealed class SceneCursorInteractionService(ISceneEditService sceneEditService, ITileMapStorageService tileMapStorageService, ISceneEditorPanelService sceneEditorPanelService, ITileService tileService, IUiService uiService, IJsonService jsonService) : ISceneCursorInteractionService
	{
		private readonly ISceneEditService _sceneEditService = sceneEditService;
		private readonly ITileMapStorageService _tileMapStorageService = tileMapStorageService;
		private readonly ISceneEditorPanelService _sceneEditorPanelService = sceneEditorPanelService;
		private readonly ITileService _tileService = tileService;
		private readonly IUiService _uiService = uiService;
		private readonly IJsonService _jsonService = jsonService;

		/// <summary>
		/// The save scene modal name.
		/// </summary>
		private const string SaveSceneModalName = "Save Scene Modal";

		/// <summary>
		/// The save scene name input name.
		/// </summary>
		private const string SaveSceneInputName = "Save Scene Modal Editor Element";

		/// <summary>
		/// The existing name the user has been asked to confirm overwriting.
		/// </summary>
		private string _pendingOverwriteName;

		/// <summary>
		/// Process the unload scene button click event.
		/// </summary>
		/// <param name="node">The clicked node.</param>
		public void ProcessUnloadSceneButtonClickEvent(UiNode node)
		{
			this._sceneEditService.UnloadCurrentScene();
		}

		/// <summary>
		/// Process the create scene button click event.
		/// </summary>
		/// <param name="node">The clicked node.</param>
		public void ProcessCreateSceneButtonClickEvent(UiNode node)
		{
			_ = this._sceneEditService.CreateNewScene(setCurrent: true, node.Id);
		}

		/// <summary>
		/// Process the load scene button click event.
		/// </summary>
		/// <param name="node">The clicked node.</param>
		public void ProcessLoadSceneButtonClickEvent(UiNode node)
		{
			var tileMapModel = this._tileMapStorageService.LoadTileMapModel(node.Id);
			if (tileMapModel is null)
				return;

			var tileMap = this._tileService.GetTileMapFromModel(tileMapModel);
			var scene = this._sceneEditService.CreateNewScene(true, tileMap, node.Id);
			scene.SavedTileMapName = node.Id;
		}

		/// <summary>
		/// Process the toggle tile grid click event.
		/// </summary>
		/// <param name="node">The clicked node.</param>
		public void ProcessToggleTileGridClickEvent(UiNode node)
		{
			this._sceneEditService.AddTileComponent.ToggleBackgroundGraphic();
		}

		/// <summary>
		/// Process the save scene button click event.
		/// </summary>
		/// <param name="node">The clicked node.</param>
		public void ProcessSaveSceneButtonClickEvent(UiNode node)
		{
			if (this._uiService.Screen.Find(SaveSceneInputName) is not UiTextInputNode nameInput)
				return;

			var currentScene = this._sceneEditService.CurrentScene;

			if (currentScene is null)
				return;

			var typedName = nameInput.Text ?? string.Empty;
			var name = typedName.Trim();

			if (false == this._jsonService.IsValidFileName(name))
			{
				this.ReopenSaveSceneModal("Invalid name", typedName);

				return;
			}

			// Ask once before replacing a different level. File names are not case sensitive.
			if ((false == string.Equals(name, currentScene.SavedTileMapName, StringComparison.OrdinalIgnoreCase)) &&
				(false == string.Equals(name, this._pendingOverwriteName, StringComparison.OrdinalIgnoreCase)) &&
				(true == this._tileMapStorageService.SavedTileMapExists(name)))
			{
				this.ReopenSaveSceneModal("Overwrite map?", typedName);
				this._pendingOverwriteName = name;

				return;
			}

			var priorSceneName = currentScene.SceneName;
			var priorTileMapName = currentScene.TileMap.TileMapName;
			currentScene.SceneName = name;
			currentScene.TileMap.TileMapName = name;

			var tileMapModel = currentScene.TileMap.ToModel();

			if (false == this._tileMapStorageService.SaveTileMap(tileMapModel))
			{
				currentScene.SceneName = priorSceneName;
				currentScene.TileMap.TileMapName = priorTileMapName;
				this.ReopenSaveSceneModal("Save failed", typedName);

				return;
			}

			currentScene.SavedTileMapName = name;
			this._pendingOverwriteName = null;
			this.CloseModal();
			this._sceneEditorPanelService.RefreshSavedLevelsPanel();
		}

		/// <summary>
		/// Replaces the save scene modal with one showing a message, keeping the typed name.
		/// </summary>
		/// <param name="title">The message to show as the title.</param>
		/// <param name="name">The typed name.</param>
		private void ReopenSaveSceneModal(string title, string name)
		{
			this._pendingOverwriteName = null;
			this.CloseModal();
			this.OpenSaveSceneModal(title, name);
		}

		/// <summary>
		/// Process the close save scene modal click event.
		/// </summary>
		/// <param name="node">The clicked node.</param>
		public void ProcessCloseSaveSceneModalClickEvent(UiNode node)
		{
			this.CloseModal();
		}

		/// <summary>
		/// Closes the modal and returns to the scene editing controls.
		/// </summary>
		private void CloseModal()
		{
			if (false == this._uiService.Remove(SaveSceneModalName))
				return;

			// Typing in the modal may have replaced the control context.
			this._sceneEditService.RestoreSceneEditControls();
		}

		/// <summary>
		/// Opens the save scene modal.
		/// </summary>
		/// <param name="node">The clicked node.</param>
		public void ProcessOpenSaveSceneModalClickEvent(UiNode node)
		{
			if (this._sceneEditService.CurrentScene is null)
				return;

			if (this._uiService.Screen.Find(SaveSceneModalName) is not null)
				return;

			this._pendingOverwriteName = null;
			this.OpenSaveSceneModal("Name Scene", string.Empty);
		}

		/// <summary>
		/// Builds and shows the save scene modal.
		/// </summary>
		/// <param name="title">The title.</param>
		/// <param name="name">The text to start the name input with.</param>
		private void OpenSaveSceneModal(string title, string name)
		{
			var titleLabel = LevelEditorUiFactory.Label("Save Scene Modal Element", title);
			var titleRow = LevelEditorUiFactory.Row("Save Scene Modal Title Row", UiJustify.Center, 0, titleLabel);

			var nameInputBackground = LevelEditorUiFactory.PaletteImage(PaletteColors.Hex_1C121C);
			var nameInputActiveBackground = LevelEditorUiFactory.PaletteImage(PaletteColors.Hex_1E6F50);
			var inputRowBackground = LevelEditorUiFactory.PaletteImage(PaletteColors.Hex_1C121C);
			var nameInput = new TextInputNodeModel
			{
				Id = SaveSceneInputName,
				Text = name,
				MaxCharacters = 15,
				FontName = FontNames.MonoBold,
				TextColor = PaletteColors.Hex_BF6F4A,
				Background = nameInputBackground,
				ActiveBackground = nameInputActiveBackground
			};
			var inputRow = new PanelNodeModel
			{
				Id = "Save Scene Modal Input Row",
				Direction = UiDirection.Row,
				Padding = new UiEdges(8, 6, 8, 6),
				Align = UiAlign.Center,
				Background = inputRowBackground,
				Children = [nameInput]
			};
			nameInput.Background = null;

			var buttons = LevelEditorUiFactory.Row(
				"Save Scene Modal Buttons Row",
				UiJustify.SpaceBetween,
				20,
				LevelEditorUiFactory.TextButton("Save Scene Back Button", "Back", UiEventName.CloseSaveSceneModalClick, 120, 48),
				LevelEditorUiFactory.TextButton("Save Scene Confirm Button", "Confirm", UiEventName.SaveSceneClick, 120, 48));

			var saveSceneModalModel = LevelEditorUiFactory.Frame(
				SaveSceneModalName,
				UiAnchor.Center,
				LevelEditorUiFactory.Card("Save Scene Modal Card", UiDirection.Column, 16, new UiEdges(20, 18, 20, 18), titleRow, inputRow, buttons));
			_ = this._uiService.ShowModal(saveSceneModalModel);
		}
	}
}
