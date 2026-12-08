using BaseContent.BaseContentConstants.Fonts;
using BaseContent.BaseContentConstants.Images;
using Common.Controls.Cursors.Constants;
using Common.Controls.Cursors.Services.Contracts;
using Common.DiskModels.Tiling;
using Common.DiskModels.Tiling.Options;
using Common.DiskModels.UserInterface;
using Common.DiskModels.UserInterface.Elements;
using Common.Scenes.Models;
using Common.Tiling.Models;
using Common.UserInterface.Enums;
using Common.UserInterface.Models;
using Common.UserInterface.Services.Contracts;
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
using LevelEditor.Spritesheets.Services.Contracts;
using LevelEditor.Spritesheets.Services;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Diagnostics;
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
    /// <param name="uiZoneService">The ui zone service.</param>
    /// <param name="areaService">The area service.</param>
    /// <param name="jsonService">The json service.</param>
    /// <param name="runtimeDrawService">The runtime draw service.</param>
    /// <param name="spritesheetButtonService">The spritesheet button service.</param>
    /// <param name="uiGroupService">The ui group service.</param>
    /// <param name="controlService">The control service.</param>
    /// <param name="graphicsDeviceService">The graphics device service.</param>
    /// <param name="diskModelTypeResolver">The disk model type resolver.</param>
    /// <param name="editorState">The editor state.</param>
    /// <param name="cursorService">The cursor service.</param>
    public class SceneEditService(GameServiceContainer gameServices, IUiZoneService uiZoneService, IAreaService areaService, IJsonService jsonService, IRuntimeDrawService runtimeDrawService, ISpritesheetButtonService spritesheetButtonService, IUiGroupService uiGroupService, IControlService controlService, IGraphicsDeviceService graphicsDeviceService, DiskModelTypeResolver diskModelTypeResolver, EditorState editorState, ICursorService cursorService) : ISceneEditService
    {
		readonly private GameServiceContainer _gameServices = gameServices;
		readonly private IUiZoneService _uiZoneService = uiZoneService;
		readonly private IAreaService _areaService = areaService;
		readonly private IJsonService _jsonService = jsonService;
		readonly private IRuntimeDrawService _runtimeDrawService = runtimeDrawService;
		readonly private ISpritesheetButtonService _spritesheetButtonService = spritesheetButtonService;
		readonly private IUiGroupService _uiGroupService = uiGroupService;
		readonly private IControlService _controlService = controlService;
		readonly private IGraphicsDeviceService _graphicsDeviceService = graphicsDeviceService;
		readonly private JsonSerializerOptions _tileMapOptions = TilingOptions.CreateTileMapOptions(diskModelTypeResolver);
		readonly private EditorState _editorState = editorState;
		readonly private ICursorService _cursorService = cursorService;

		/// <summary>
		/// The tile grid zone name.
		/// </summary>
		private const string TileGridZoneName = "Tile Grid User Interface Zone";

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
        /// Gets the tile grid user interface zone.
        /// </summary>
        /// <returns>The user interface zone.</returns>
        public UiZone GetTileGridUserInterfaceZone()
        {
            var uiZoneModel = new UiZoneModel
            {
                Name = TileGridZoneName,
                UiZonePositionType = UiZonePositionType.Row3Col3,
                BackgroundTexture = null,
                VerticalJustificationType = UiVerticalJustificationType.Bottom,
                Blocks =
                [
                    new UiBlockModel
                    {
                        Rows =
                        [
                            new UiRowModel
                            {
                                Name = "Toggle Tile Grid Row",
                                Margin = new UiMarginModel
                                {
                                    TopMargin = 10,
                                    BottomMargin = 5,
                                },
                                HoverCursorName = CommonCursorNames.BasicCursorName,
                                ResizeTexture = true,
                                BackgroundTexture = new SimpleImageModel
                                {
                                    TextureName = "pallet",
                                    TextureRegion = new TextureRegionModel
                                    {
                                        TextureRegionType = TextureRegionType.Fill,
                                        TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_C7CFDD)
                                    }
                                },
                                HorizontalJustificationType =  UiHorizontalJustificationType.Right,
                                VerticalJustificationType = UiVerticalJustificationType.Center,
                                Elements =
                                [
                                    new UiTextModel
                                    {
                                        Name = "Create Element Label",
                                        Margin = new UiMarginModel
                                        {
                                            RightMargin = 5
                                        },
                                        Text = new SimpleTextModel
                                        {
                                            TextColor = PalletColors.Hex_BF6F4A,
                                            FontName = FontNames.MonoBold,
                                            TextLines =
                                            [
                                                new TextLineModel
                                                {
                                                    IsManualBreak = true,
                                                    Text = "Toggle Tile Grid"
                                                }
                                            ]
                                        },
                                        HorizontalSizeType = UiElementSizeType.FitContent,
                                        VerticalSizeType = UiElementSizeType.FitContent,
                                    },
                                    new UiButtonModel
                                    {
                                        Name = "Toggle Tile Grid Button",
                                        Margin = new UiMarginModel
                                        {
                                            RightMargin = 10
                                        },
                                        HorizontalSizeType = UiElementSizeType.FitContent,
                                        VerticalSizeType = UiElementSizeType.FitContent,
                                        ClickableAreaAnimation = new TriggeredAnimationModel
                                        {
                                            CurrentFrameIndex = 0,
                                            FrameDuration = 500,
                                            Frames =
                                            [
                                                DarkBlueButtonsManifest.UnpressedTabButton,
                                                DarkBlueButtonsManifest.PressedTabButton
                                            ],
                                            RestingFrameIndex = 0,
                                        },
                                        ClickableAreaScaler = new Vector2
                                        {
                                            X = 1,
                                            Y = 1
                                        },
                                        ClickEventName = UiEventName.ToggleTileGridClick
                                    },
                                ]
                            }
                        ]
                    }
                ]
            };

            var uiZone = this._uiZoneService.GetUiZoneFromModel(uiZoneModel);

            return uiZone;
        }

        /// <summary>
        /// Gets the saved tile map user interface rows.
        /// </summary>
        /// <returns>The saved tile map user interface rows.</returns>
        public UiRowModel[] GetSavedTileMapUserInterfaceRows()
        {
            var savedTileMapNames = this.GetSavedTileMapNames();
            var uiRowModels = new UiRowModel[savedTileMapNames.Length];

            for (int i = 0; i < savedTileMapNames.Length; i++)
            {
                var rowModel = new UiRowModel
                {
                    Name = $"{savedTileMapNames[i]} row",
                    ResizeTexture = true,
                    Margin = new UiMarginModel
                    {
                        TopMargin = 0,
                        BottomMargin = 0,
                    },
                    HorizontalJustificationType = UiHorizontalJustificationType.Left,
                    VerticalJustificationType = UiVerticalJustificationType.Center,
                    BackgroundTexture = new SimpleImageModel
                    {
                        TextureName = "pallet",
                        TextureRegion = new TextureRegionModel
                        {
                            TextureRegionType = TextureRegionType.Fill,
                            TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_C7CFDD)
                        }
                    },
                    Elements =
                    [
                        new UiButtonModel
                        {
                            Name = savedTileMapNames[i],
                            ResizeTexture = true,
                            HorizontalSizeType = UiElementSizeType.FitContent,
                            VerticalSizeType = UiElementSizeType.FitContent,
                            Margin = new UiMarginModel
                            {
                                TopMargin = 5,
                                BottomMargin = 5,
                            },
                            ClickableAreaAnimation = new TriggeredAnimationModel
                            {
                                CurrentFrameIndex = 0,
                                FrameDuration = 500,
                                Frames =
                                [
                                    DarkBlueButtonsManifest.GetUnpressedCompositeEmptyButton(75, 50),
                                    DarkBlueButtonsManifest.GetPressedCompositeEmptyButton(75, 50),
                                ],
                                RestingFrameIndex = 0
                            },
                            Text = new SimpleTextWithMarginModel
                            {
                                TextColor = PalletColors.Hex_BF6F4A,
                                FontName = FontNames.MonoBold,
                                Margin = new UiMarginModel
                                {
                                    TopMargin = 10,
                                    BottomMargin = 15,
                                    LeftMargin = 50,
                                    RightMargin = 50
                                },
                                TextLines =
                                [
                                    new TextLineModel
                                    {
                                        IsManualBreak = true,
                                        Text = savedTileMapNames[i]
                                    }
                                ]
                            },
                            ClickableAreaScaler = new Vector2
                            {
                                X = 1,
                                Y = 1
                            },
                            ClickEventName = UiEventName.LoadSceneClick
                        }
                    ]
                };

                uiRowModels[i] = rowModel;
            }

            return uiRowModels;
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
            this._uiGroupService.TryUnloadUserInterfaceZonesByName(SpritesheetButtonService.SpritesheetZoneName, inActiveGroupOnly: false);
            this._uiGroupService.TryUnloadUserInterfaceZonesByName(TileGridZoneName, inActiveGroupOnly: false);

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
            var spritesheetButtonUiZone = this._spritesheetButtonService.GetUiZoneForSpritesheet("dark_grass_simplified", "gray_transparent", UiZonePositionType.Row3Col4);
            var tileGridUserInterfaceZone = this.GetTileGridUserInterfaceZone();
            this._uiGroupService.AddUserInterfaceZoneToUserInterfaceGroup(visibilityGroupId: 1, spritesheetButtonUiZone);
            this._uiGroupService.AddUserInterfaceZoneToUserInterfaceGroup(visibilityGroupId: 1, tileGridUserInterfaceZone);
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
