using BaseContent.BaseContentConstants.Fonts;
using BaseContent.BaseContentConstants.Images;
using Common.Controls.CursorInteractions.Models;
using Common.Controls.Cursors.Constants;
using Common.DiskModels.UserInterface;
using Common.DiskModels.UserInterface.Elements;
using Common.Tiling.Services.Contracts;
using Common.UserInterface.Enums;
using Common.UserInterface.Models;
using Common.UserInterface.Models.Contracts;
using Common.UserInterface.Models.Elements;
using Common.UserInterface.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.Graphics.Enum;
using LevelEditor.Core.Constants;
using LevelEditor.LevelEditorContent.Images.Manifests;
using LevelEditor.Scenes.Services.Contracts;
using Microsoft.Xna.Framework;
using System.Linq;

namespace LevelEditor.Scenes.Services
{
    /// <summary>
    /// Represents cursor interaction scene service.
    /// </summary>
    /// <remarks>
    /// Initializes a new instance of the cursor interaction scene service.
    /// </remarks>
    /// <param name="uiGroupService">The ui group service.</param>
    /// <param name="sceneEditService">The scene edit service.</param>
    /// <param name="tileService">The tile service.</param>
    /// <param name="uiModalService">The ui modal service.</param>
    public class SceneCursorInteractionService(IUiGroupService uiGroupService, ISceneEditService sceneEditService, ITileService tileService, IUiModalService uiModalService) : ISceneCursorInteractionService
    {
		readonly private IUiGroupService _uiGroupService = uiGroupService;
		readonly private ISceneEditService _sceneEditService = sceneEditService;
		readonly private ITileService _tileService = tileService;
		readonly private IUiModalService _uiModalService = uiModalService;

        /// <summary>
        /// Process the unload scene button click event.
        /// </summary>
        /// <param name="cursorInteraction">The cursor interaction.</param>
        public void ProcessUnloadSceneButtonClickEvent(CursorInteraction cursorInteraction)
        {
            this._sceneEditService.UnloadCurrentScene();
        }

        /// <summary>
        /// Process the create scene button click event.
        /// </summary>
        /// <param name="cursorInteraction">The cursor interaction.</param>
        public void PrcoessCreateSceneButtonClickEvent(CursorInteraction cursorInteraction)
        {
            if (cursorInteraction.Subject is not IAmAUiElement element)
            {
                // LOGGING
                return;
            }

            _ = this._sceneEditService.CreateNewScene(setCurrent: true, element.Name);
        }

        /// <summary>
        /// Process the load scene button click event.
        /// </summary>
        /// <param name="cursorInteraction">The cursor interaction.</param>
        public void ProcessLoadSceneButtonClickEvent(CursorInteraction cursorInteraction)
        {
            if (cursorInteraction.Subject is not IAmAUiElement element)
            {
                // LOGGING
                return;
            }

            var tileMapModel = this._sceneEditService.LoadTileMapModel(element.Name);
            if (tileMapModel is null)
                return;

            var tileMap = this._tileService.GetTileMapFromModel(tileMapModel);
            this._sceneEditService.CreateNewScene(true, tileMap, element.Name);
        }

        /// <summary>
        /// Process the toggle tile grid click event.
        /// </summary>
        /// <param name="cursorInteraction">The cursor interaction.</param>
        public void ProcessToggleTileGridClickEvent(CursorInteraction cursorInteraction)
        {
            this._sceneEditService.AddTileComponent.ToggleBackgroundGraphic();
        }

        /// <summary>
        /// Process the save scene button click event.
        /// </summary>
        /// <param name="cursorInteraction">The cursor interaction.</param>
        public void ProcessSaveSceneButtonClickEvent(CursorInteraction cursorInteraction)
        {
            if ((false == cursorInteraction.SubjectUiParent.TryGetUiElement("Save Scene Modal Editor Element", out var elements)) ||
                (0 == elements.Length))
                return;

            var writableTextElement = elements[0] as UiWritableText;
            var currentScene = this._sceneEditService.CurrentScene;

            if (currentScene is null)
                return;

            var name = writableTextElement.WritableText.TextLines[0].Text?.Trim();
            var priorSceneName = currentScene.SceneName;
            var priorTileMapName = currentScene.TileMap.TileMapName;
            currentScene.SceneName = name;
            currentScene.TileMap.TileMapName = name;

            if (false == this._sceneEditService.SaveScene(currentScene))
            {
                // The modal stays open so the name can be corrected.
                currentScene.SceneName = priorSceneName;
                currentScene.TileMap.TileMapName = priorTileMapName;

                return;
            }

            this.CloseModal(cursorInteraction.SubjectUiParent as UiModal);
        }

        /// <summary>
        /// Process the close save scene modal click event.
        /// </summary>
        /// <param name="cursorInteraction">The cursor interaction.</param>
        public void ProcessCloseSaveSceneModalClickEvent(CursorInteraction cursorInteraction)
        {
            this.CloseModal(cursorInteraction.SubjectUiParent as UiModal);
        }

        /// <summary>
        /// Closes the modal and returns to the scene editing controls.
        /// </summary>
        /// <param name="uiModal">The user interface modal.</param>
        private void CloseModal(UiModal uiModal)
        {
            if ((uiModal is null) ||
                (false == this._uiModalService.RemoveActiveModal(uiModal)))
                return;

            uiModal.Dispose();
            // Typing in the modal may have replaced the control context.
            this._sceneEditService.RestoreSceneEditControls();
        }

        /// <summary>
        /// Opens the save scene modal.
        /// </summary>
        /// <param name="cursorInteraction">The cursor interaction.</param>
        public void ProcessOpenSaveSceneModalClickEvent(CursorInteraction cursorInteraction)
        {
            if (cursorInteraction.Subject is not IAmAUiElement element)
            {
                // LOGGING
                return;
            }

            if (this._sceneEditService.CurrentScene is null)
                return;

            var modalName = "Save Scene Modal";

            if (this._uiModalService.ActiveUiModals.Any(e => e.Name == modalName))
                return;

            var saveSceneModalModel = new UiModalModel
            {
                Name = "Save Scene Modal",
                ResizeTexture = true,
                HorizontalLocationType = UiModalHorizontalLocationType.Center,
                VerticalLocationType = UiModalVerticalLocationType.Center,
                VerticalJustificationType = UiVerticalJustificationType.SpaceBetween,
                HorizontalModalSizeType = UiModalSizeType.FitContent,
                VerticalModalSizeType = UiModalSizeType.FitContent,
                HoverCursorName = CommonCursorNames.BasicCursorName,
                BackgroundTexture = new SimpleImageModel
                {
                    TextureName = "pallet",
                    TextureRegion = new TextureRegionModel
                    {
                        TextureRegionType = TextureRegionType.Tile,
                        TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_C7CFDD)
                    }
                },
                Blocks =
                [
                    new UiBlockModel
                    {
                        Name = "Save Scene Modal Block 1",
                        HorizontalJustificationType = UiHorizontalJustificationType.Center,
                        VerticalJustificationType = UiVerticalJustificationType.Top,
                        Rows =
                        [
                            new UiRowModel
                            {
                                Name = "Save Scene Modal Label Row 1",
                                ResizeTexture = true,
                                HorizontalJustificationType = UiHorizontalJustificationType.Center,
                                VerticalJustificationType = UiVerticalJustificationType.Center,
                                Elements =
                                [
                                    new UiTextModel
                                    {
                                        Name = "Save Scene Modal Element",
                                        HoverCursorName = CommonCursorNames.BasicCursorName,
                                        ResizeTexture = true,
                                        Margin = new UiMarginModel
                                        {
                                            LeftMargin = 10,
                                            RightMargin = 10,
                                        },
                                        HorizontalSizeType = UiElementSizeType.FitContent,
                                        VerticalSizeType = UiElementSizeType.FitContent,
                                        Text = new SimpleTextModel
                                        {
                                            TextColor = PalletColors.Hex_BF6F4A,
                                            FontName = FontNames.MonoBold,
                                            TextLines =
                                            [
                                                new TextLineModel
                                                {
                                                    IsManualBreak = true,
                                                    Text = "Name Scene"
                                                }
                                            ]
                                        },
                                        Graphic = new SimpleImageModel
                                        {
                                            TextureName = "pallet",
                                            TextureRegion = new TextureRegionModel
                                            {
                                                TextureRegionType = TextureRegionType.Fill,
                                                TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_1C121C)
                                            }
                                        }
                                    }
                                ]
                            }
                        ]
                    },
                    new UiBlockModel
                    {
                        Name = "Save Scene Modal Block 2",
                        HorizontalJustificationType = UiHorizontalJustificationType.Center,
                        VerticalJustificationType = UiVerticalJustificationType.Center,
                        Rows =
                        [
                            new UiRowModel
                            {
                                Name = "Save Scene Modal Editor Row 1",
                                ResizeTexture = true,
                                HorizontalJustificationType = UiHorizontalJustificationType.Center,
                                VerticalJustificationType = UiVerticalJustificationType.Center,
                                Elements =
                                [
                                    new UiWritableTextModel
                                    {
                                        Name = "Save Scene Modal Editor Element",
                                        HoverCursorName = CommonCursorNames.BasicCursorName,
                                        ResizeTexture = true,
                                        HorizontalSizeType = UiElementSizeType.FitContent,
                                        VerticalSizeType = UiElementSizeType.FitContent,
                                        HorizontalTextJustificationType = UiHorizontalTextJustification.Left,
                                        ClickableAreaScaler = new Vector2
                                        {
                                            X = 1,
                                            Y = 1
                                        },
                                        Margin = new UiMarginModel
                                        {
                                            LeftMargin = 10,
                                            RightMargin = 10,
                                        },
                                        Text = new WritableTextModel
                                        {
                                            MaxLineCharacterCount = 15,
                                            MaxLinesCount = 1,
                                            TextColor = PalletColors.Hex_BF6F4A,
                                            FontName = FontNames.MonoBold,
                                            TextLines =
                                            [
                                                new TextLineModel
                                                {
                                                    IsManualBreak = true,
                                                    Text = ""
                                                }
                                            ]
                                        },
                                        Graphic = new SimpleImageModel
                                        {
                                            TextureName = "pallet",
                                            TextureRegion = new TextureRegionModel
                                            {
                                                TextureRegionType = TextureRegionType.Fill,
                                                TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_1C121C)
                                            }
                                        },
                                        ActiveGraphic = new SimpleImageModel
                                        {
                                            TextureName = "pallet",
                                            TextureRegion = new TextureRegionModel
                                            {
                                                TextureRegionType = TextureRegionType.Fill,
                                                TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_1E6F50)
                                            }
                                        }
                                    }
                                ]
                            }
                        ]
                    },
                    new UiBlockModel
                    {
                        Name = "Save Scene Modal Block 3",
                        HorizontalJustificationType = UiHorizontalJustificationType.SpaceBetween,
                        VerticalJustificationType = UiVerticalJustificationType.Center,
                        Rows =
                        [
                            new UiRowModel
                            {
                                Name = "Save Scene Modal Buttons Row 1",
                                ResizeTexture = true,
                                HorizontalJustificationType = UiHorizontalJustificationType.SpaceBetween,
                                VerticalJustificationType = UiVerticalJustificationType.Center,
                                Elements =
                                [
                                    new UiButtonModel
                                    {
                                        Name = "Save Scene Back Button",
                                        HorizontalSizeType = UiElementSizeType.FitContent,
                                        VerticalSizeType = UiElementSizeType.FitContent,
                                        Text = new SimpleTextModel
                                        {
                                            TextColor = PalletColors.Hex_BF6F4A,
                                            FontName = FontNames.MonoBold,
                                            TextLines =
                                            [
                                                new TextLineModel
                                                {
                                                    IsManualBreak = true,
                                                    Text = "Back"
                                                }
                                            ]
                                        },
                                        ClickableAreaAnimation = new TriggeredAnimationModel
                                        {
                                            CurrentFrameIndex = 0,
                                            FrameDuration = 500,
                                            Frames =
                                            [
                                                DarkBlueButtonsManifest.GetUnpressedCompositeEmptyButton(50, 50),
                                                DarkBlueButtonsManifest.GetPressedCompositeEmptyButton(50, 50)
                                            ],
                                            RestingFrameIndex = 0,
                                        },
                                        ClickableAreaScaler = new Vector2
                                        {
                                            X = 1,
                                            Y = 1
                                        },
                                        ClickEventName = UiEventName.CloseSaveSceneModalClick
                                    },
                                    new UiButtonModel
                                    {
                                        Name = "Save Scene Confirm Button",
                                        HorizontalSizeType = UiElementSizeType.FitContent,
                                        VerticalSizeType = UiElementSizeType.FitContent,
                                        Text = new SimpleTextModel
                                        {
                                            TextColor = PalletColors.Hex_BF6F4A,
                                            FontName = FontNames.MonoBold,
                                            TextLines =
                                            [
                                                new TextLineModel
                                                {
                                                    IsManualBreak = true,
                                                    Text = "Confirm"
                                                }
                                            ]
                                        },
                                        ClickableAreaAnimation = new TriggeredAnimationModel
                                        {
                                            CurrentFrameIndex = 0,
                                            FrameDuration = 500,
                                            Frames =
                                            [
                                                DarkBlueButtonsManifest.GetUnpressedCompositeEmptyButton(50, 50),
                                                DarkBlueButtonsManifest.GetPressedCompositeEmptyButton(50, 50)
                                            ],
                                            RestingFrameIndex = 0,
                                        },
                                        ClickableAreaScaler = new Vector2
                                        {
                                            X = 1,
                                            Y = 1
                                        },
                                        ClickEventName = UiEventName.SaveSceneClick
                                    }
                                ]
                            }
                        ]
                    }
                ]
            };
            _ = this._uiModalService.GetUiModalFromModel(saveSceneModalModel, makeActive: true);
        }
    }
}
