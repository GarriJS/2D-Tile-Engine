using BaseContent.BaseContentConstants.Images;
using Common.Controls.Cursors.Constants;
using Common.Controls.Cursors.Services.Contracts;
using Common.DiskModels.Tiling;
using Common.DiskModels.Tiling.Options;
using Common.Scenes.Models;
using Common.UserInterface.Enums;
using Common.UserInterface.Layout;
using Common.UserInterface.Models;
using Common.UserInterface.Services.Contracts;
using Common.Tiling.Models;
using Engine.Controls.Services.Contracts;
using Engine.Core.Files.Services.Contracts;
using Engine.DiskModels;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Physics;
using Engine.Graphics.Enum;
using Engine.Physics.Services.Contracts;
using Engine.RunTime.Services.Contracts;
using LevelEditor.Controls.Contexts;
using LevelEditor.Core.Constants;
using LevelEditor.LevelEditorContent;
using LevelEditor.LevelEditorContent.Images.Manifests;
using LevelEditor.Scenes.Models;
using LevelEditor.Scenes.Services.Contracts;
using LevelEditor.Spritesheets.Services;
using LevelEditor.Spritesheets.Services.Contracts;
using LevelEditor.UserInterface;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;

namespace LevelEditor.Scenes.Services
{
    /// <summary>
    /// Represents a scene edit service.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the scene edit service.
    /// </remarks>
    /// <param name="gameServices">The game services.</param>
    /// <param name="areaService">The area service.</param>
    /// <param name="jsonService">The json service.</param>
    /// <param name="runtimeDrawService">The runtime draw service.</param>
    /// <param name="spritesheetButtonService">The spritesheet button service.</param>
    /// <param name="uiService">The ui service.</param>
    /// <param name="controlService">The control service.</param>
    /// <param name="graphicsDeviceService">The graphics device service.</param>
    /// <param name="diskModelTypeResolver">The disk model type resolver.</param>
    /// <param name="editorState">The editor state.</param>
    /// <param name="cursorService">The cursor service.</param>
    public class SceneEditService(GameServiceContainer gameServices, IAreaService areaService, IJsonService jsonService, IRuntimeDrawService runtimeDrawService, ISpritesheetButtonService spritesheetButtonService, IUiService uiService, IControlService controlService, IGraphicsDeviceService graphicsDeviceService, DiskModelTypeResolver diskModelTypeResolver, EditorState editorState, ICursorService cursorService) : ISceneEditService
    {
		readonly private GameServiceContainer _gameServices = gameServices;
		readonly private IAreaService _areaService = areaService;
		readonly private IJsonService _jsonService = jsonService;
		readonly private IRuntimeDrawService _runtimeDrawService = runtimeDrawService;
		readonly private ISpritesheetButtonService _spritesheetButtonService = spritesheetButtonService;
		readonly private IUiService _uiService = uiService;
		readonly private IControlService _controlService = controlService;
		readonly private IGraphicsDeviceService _graphicsDeviceService = graphicsDeviceService;
		readonly private JsonSerializerOptions _tileMapOptions = TilingOptions.CreateTileMapOptions(diskModelTypeResolver);
		readonly private EditorState _editorState = editorState;
		readonly private ICursorService _cursorService = cursorService;

		/// <summary>
		/// The tile grid panel name.
		/// </summary>
		private const string TileGridPanelName = "Tile Grid User Interface Panel";

		/// <summary>
		/// The saved levels panel name.
		/// </summary>
		public const string SavedLevelsPanelName = "Saved Levels Panel";

        /// <summary>
        /// Gets the current scene.
        /// </summary>
        public Scene CurrentScene { get; private set; }

        /// <summary>
        /// Gets the add tile Block.
        /// </summary>
        public AddTileComponent AddTileComponent { get; private set; }

        /// <summary>
        /// Loads the content.
        /// </summary>
        public void LoadContent()
        {
            this.AddTileComponent = new AddTileComponent(this._gameServices);
        }

        /// <summary>
        /// Gets the tile grid panel.
        /// </summary>
        /// <returns>The panel model.</returns>
        public PanelNodeModel GetTileGridPanelModel()
        {
            var toggleButton = LevelEditorUiFactory.Button("Toggle Tile Grid Button", DarkBlueButtonsManifest.UnpressedTabButton, DarkBlueButtonsManifest.PressedTabButton, UiEventName.ToggleTileGridClick);
            toggleButton.Margin = new UiEdges(0, 0, 10, 0);
            var toggleRow = LevelEditorUiFactory.PanelRow(
                TileGridPanelName,
                UiJustify.End,
                LevelEditorUiFactory.Label("Create Element Label", "Toggle Tile Grid", new UiEdges(10, 0, 5, 0)),
                toggleButton);
            toggleRow.Anchor = UiAnchor.BottomRight;
            toggleRow.Margin = new UiEdges(10, 10, 10, 10);

            return toggleRow;
        }

        /// <summary>
        /// Gets the saved levels panel, listing the tile maps currently on disk.
        /// </summary>
        /// <returns>The panel model.</returns>
        public PanelNodeModel GetSavedLevelsPanelModel()
        {
            var header = LevelEditorUiFactory.PanelRow(
                "Levels Header",
                UiJustify.Center,
                LevelEditorUiFactory.Label("Saved Levels Element", "Saved Levels", new UiEdges(10, 10, 10, 10)));

            return new PanelNodeModel
            {
                Id = SavedLevelsPanelName,
                Anchor = UiAnchor.BottomLeft,
                Margin = new UiEdges(10, 10, 10, 10),
                MaxHeight = 400,
                Direction = UiDirection.Column,
                Align = UiAlign.Stretch,
                Children =
                [
                    header,
                    new PanelNodeModel
                    {
                        Id = "Saved Levels List",
                        Direction = UiDirection.Column,
                        Align = UiAlign.Stretch,
                        Scrollable = true,
                        Children = this.GetSavedTileMapButtons()
                    }
                ]
            };
        }

        /// <summary>
        /// Rebuilds the saved levels panel.
        /// </summary>
        public void RefreshSavedLevelsPanel()
        {
            _ = this._uiService.Remove(SavedLevelsPanelName);
            _ = this._uiService.AddPanel(this.GetSavedLevelsPanelModel());
        }

        /// <summary>
        /// Determines whether a tile map has been saved under the name.
        /// </summary>
        /// <param name="tileMapName">The tile map name.</param>
        /// <returns>A value indicating whether the tile map exists.</returns>
        public bool SavedTileMapExists(string tileMapName)
        {
            var filePath = this._jsonService.GetJsonFilePath(ContentManagerParams.ContentManagerName, "TileMaps", tileMapName);

            return File.Exists(filePath);
        }

        /// <summary>
        /// Gets a button for each saved tile map.
        /// </summary>
        /// <returns>The buttons.</returns>
        private UiNodeModel[] GetSavedTileMapButtons()
        {
            var savedTileMapNames = this.GetSavedTileMapNames();
            var buttons = new UiNodeModel[savedTileMapNames.Length];

            for (var i = 0; i < savedTileMapNames.Length; i++)
                buttons[i] = LevelEditorUiFactory.PanelRow(
                    $"{savedTileMapNames[i]} row",
                    UiJustify.Start,
                    LevelEditorUiFactory.TextButton(savedTileMapNames[i], savedTileMapNames[i], UiEventName.LoadSceneClick, 200, 50, new UiEdges(0, 5, 0, 5)));

            return buttons;
        }

        /// <summary>
        /// Creates a new scene.
        /// </summary>
        /// <param name="setCurrent">A value indicating whether to set the new scene as the current scene.</param>
        /// <param name="sceneName">The scene name.</param>
        /// <returns>The new scene.</returns>
        public Scene CreateNewScene(bool setCurrent, string sceneName = null)
        {
            var areaModel = new AreaModel
            {
                Position = new PositionModel
                {
                    X = 0,
                    Y = 0,
                },
                Width = 0,
                Height = 0,
            };
            var area = this._areaService.GetAreaFromModel(areaModel);
            var tileMap = new TileMap
            {
                TileMapName = $"Test TileMap",
                Area = area,
                DrawLayer = 1,
            };
            var result = this.CreateNewScene(setCurrent, tileMap, sceneName);

            return result;
        }

        /// <summary>
        /// Creates a new scene.
        /// </summary>
        /// <param name="setCurrent">A value indicating whether to set the new scene as the current scene.</param>
        /// <param name="tileMap">The tile map of the scene.</param>
        /// <param name="sceneName">The scene name.</param>
        /// <returns>The new scene.</returns>
        public Scene CreateNewScene(bool setCurrent, TileMap tileMap, string sceneName = null)
        {
            var scene = new Scene
            {
                TileMap = tileMap,
                SceneName = sceneName,
            };

            if (true == setCurrent)
                this.SetCurrentScene(scene);

            return scene;
        }

        /// <summary>
        /// Saves the scene.
        /// </summary>
        /// <param name="scene">The scene.</param>
        /// <returns>A value indicating whether the scene was saved or not.</returns>
        public bool SaveScene(Scene scene)
        {
            var tileMapName = scene?.TileMap?.TileMapName;

            if (false == this._jsonService.IsValidFileName(tileMapName))
            {
                Debug.WriteLine($"Saving failed, invalid tile map name: '{tileMapName}'");

                return false;
            }

            try
            {
                var filePath = this._jsonService.GetJsonFilePath(ContentManagerParams.ContentManagerName, "TileMaps", tileMapName, createDirectoryIfDoesNotExist: true);
                var serializer = new ModelSerializer<TileMapModel>();
                serializer.Serialize(filePath, scene.TileMap.ToModel(), this._tileMapOptions);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Saving failed for '{tileMapName}': {ex.Message}");

                return false;
            }

            return true;
        }

        /// <summary>
        /// Restores the scene editing controls.
        /// </summary>
        public void RestoreSceneEditControls()
        {
            this._controlService.SetControlContext(new SceneEditControlContext(this._gameServices));
        }

        /// <summary>
        /// Unloads the current scene along with its editing user interface.
        /// </summary>
        public void UnloadCurrentScene()
        {
            if (this.CurrentScene is null)
                return;

            this._runtimeDrawService.RemoveDrawable(this.CurrentScene.TileMap);
            _ = this._uiService.Remove(SpritesheetButtonService.SpritesheetPanelName);
            _ = this._uiService.Remove(TileGridPanelName);

            if (true == this.AddTileComponent.BackgroundGraphicActive)
                this.AddTileComponent.ToggleBackgroundGraphic();

            this._editorState.AddTileParameters = null;

            if (true == this._cursorService.Cursors.TryGetValue(CommonCursorNames.BasicCursorName, out var basicCursor))
                this._cursorService.CursorControlComponent.SetPrimaryCursor(basicCursor, maintainHoverState: true);

            this._cursorService.CursorControlComponent.ClearSecondaryCursors();
            this._controlService.SetControlContext(new LevelEditorStartControlContext(this._gameServices));
            this.CurrentScene = null;
        }

        /// <summary>
        /// Sets the current scene.
        /// </summary>
        /// <param name="scene"></param>
        public void SetCurrentScene(Scene scene)
        {
            _ = this._uiService.AddPanel(this._spritesheetButtonService.GetSpritesheetPanelModel("dark_grass_simplified"));
            _ = this._uiService.AddPanel(this.GetTileGridPanelModel());
            this._controlService.SetControlContext(new SceneEditControlContext(this._gameServices));
            if (this.CurrentScene?.TileMap is not null)
                this._runtimeDrawService.RemoveDrawable(this.CurrentScene.TileMap);

            this._runtimeDrawService.AddDrawable(scene.TileMap);
            var simpleImageModel = new SimpleImageModel
            {
                TextureName = "tile_grid_light",
                TextureRegion = new TextureRegionModel
                {
                    TextureRegionType = TextureRegionType.Tile,
                    TextureBox = new Rectangle
                    {
                        X = 0,
                        Y = 0,
                        Width = 320,
                        Height = 320
                    },
                    DisplayArea = new SubAreaModel
                    {
                        Width = this._graphicsDeviceService.GraphicsDevice.Viewport.Width,
                        Height = this._graphicsDeviceService.GraphicsDevice.Viewport.Height
                    }
                }
            };
            this.AddTileComponent.SetBackgroundGraphic(simpleImageModel);

            if (false == this.AddTileComponent.BackgroundGraphicActive)
                this.AddTileComponent.ToggleBackgroundGraphic();

            this.CurrentScene = scene;
        }

        /// <summary>
        /// Loads the tile map model.
        /// </summary>
        /// <param name="tileMapName">The tile map name.</param>
        /// <returns>The tile map model.</returns>
        public TileMapModel LoadTileMapModel(string tileMapName)
        {
            var serializer = new ModelSerializer<TileMapModel>();
            using var tileMapStream = this._jsonService.GetJsonFileStream(ContentManagerParams.ContentManagerName, "TileMaps", tileMapName);
            var tileMapModel = serializer.Deserialize(tileMapStream, this._tileMapOptions);

            return tileMapModel;
        }

        /// <summary>
        /// Gets the saved tile map names.
        /// </summary>
        /// <returns></returns>
        private string[] GetSavedTileMapNames()
        {
            var result = this._jsonService.GetJsonFileNames(ContentManagerParams.ContentManagerName, "TileMaps");

            return result;
        }
    }
}
