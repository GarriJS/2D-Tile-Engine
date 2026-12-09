using BaseContent.BaseContentConstants.Fonts;
using BaseContent.BaseContentConstants.Images;
using Common.Controls.CursorInteractions.Models;
using Common.Controls.Cursors.Constants;
using Common.DiskModels.UserInterface;
using Common.DiskModels.UserInterface.Contracts;
using Common.DiskModels.UserInterface.Elements;
using Common.Tiling.Services.Contracts;
using Common.UserInterface.Enums;
using Common.UserInterface.Models;
using Common.UserInterface.Models.Contracts;
using Common.UserInterface.Models.Elements;
using Common.UserInterface.Services.Contracts;
using Engine.Core.Files.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.Graphics.Enum;
using LevelEditor.Core.Constants;
using LevelEditor.LevelEditorContent.Images.Manifests;
using LevelEditor.Scenes.Services.Contracts;
using LevelEditor.UserInterface;
using Microsoft.Xna.Framework;
using System;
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
    /// <param name="jsonService">The json service.</param>
    public class SceneCursorInteractionService(IUiGroupService uiGroupService, ISceneEditService sceneEditService, ITileService tileService, IUiModalService uiModalService, IJsonService jsonService) : ISceneCursorInteractionService
    {
		readonly private IUiGroupService _uiGroupService = uiGroupService;
		readonly private ISceneEditService _sceneEditService = sceneEditService;
		readonly private ITileService _tileService = tileService;
		readonly private IUiModalService _uiModalService = uiModalService;
		readonly private IJsonService _jsonService = jsonService;

        /// <summary>
        /// The save scene modal name.
        /// </summary>
        private const string SaveSceneModalName = "Save Scene Modal";

        /// <summary>
        /// The existing name the user has been asked to confirm overwriting.
        /// </summary>
        private string _pendingOverwriteName;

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
            var scene = this._sceneEditService.CreateNewScene(true, tileMap, element.Name);
            scene.SavedTileMapName = element.Name;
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

            var uiModal = cursorInteraction.SubjectUiParent as UiModal;
            var typedName = writableTextElement.WritableText.TextLines[0].Text ?? string.Empty;
            var name = typedName.Trim();

            if (false == this._jsonService.IsValidFileName(name))
            {
                this.ReopenSaveSceneModal(uiModal, "Invalid name", typedName);

                return;
            }

            // Ask once before replacing a different level. File names are not case sensitive.
            if ((false == string.Equals(name, currentScene.SavedTileMapName, StringComparison.OrdinalIgnoreCase)) &&
                (false == string.Equals(name, this._pendingOverwriteName, StringComparison.OrdinalIgnoreCase)) &&
                (true == this._sceneEditService.SavedTileMapExists(name)))
            {
                this.ReopenSaveSceneModal(uiModal, "Overwrite map?", typedName);
                this._pendingOverwriteName = name;

                return;
            }

            var priorSceneName = currentScene.SceneName;
            var priorTileMapName = currentScene.TileMap.TileMapName;
            currentScene.SceneName = name;
            currentScene.TileMap.TileMapName = name;

            if (false == this._sceneEditService.SaveScene(currentScene))
            {
                currentScene.SceneName = priorSceneName;
                currentScene.TileMap.TileMapName = priorTileMapName;
                this.ReopenSaveSceneModal(uiModal, "Save failed", typedName);

                return;
            }

            currentScene.SavedTileMapName = name;
            this._pendingOverwriteName = null;
            this.CloseModal(uiModal);
            this._sceneEditService.RefreshSavedLevelsZone();
        }

        /// <summary>
        /// Replaces the save scene modal with one showing a message, keeping the typed name.
        /// </summary>
        /// <param name="uiModal">The current modal.</param>
        /// <param name="title">The message to show as the title.</param>
        /// <param name="name">The typed name.</param>
        private void ReopenSaveSceneModal(UiModal uiModal, string title, string name)
        {
            this._pendingOverwriteName = null;
            this.CloseModal(uiModal);
            this.OpenSaveSceneModal(title, name);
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

            if (this._uiModalService.ActiveUiModals.Any(e => e.Name == SaveSceneModalName))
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
            var titleLabel = LevelEditorUiFactory.Label("Save Scene Modal Element", title, new UiMarginModel { LeftMargin = 10, RightMargin = 10 });
            titleLabel.HoverCursorName = CommonCursorNames.BasicCursorName;
            titleLabel.ResizeTexture = true;
            titleLabel.Graphic = LevelEditorUiFactory.PalletImage(PalletColors.Hex_1C121C);

            var nameInput = new UiWritableTextModel
            {
                Name = "Save Scene Modal Editor Element",
                HoverCursorName = CommonCursorNames.BasicCursorName,
                ResizeTexture = true,
                HorizontalSizeType = UiElementSizeType.FitContent,
                VerticalSizeType = UiElementSizeType.FitContent,
                HorizontalTextJustificationType = UiHorizontalTextJustification.Left,
                ClickableAreaScaler = new Vector2(1, 1),
                Margin = new UiMarginModel { LeftMargin = 10, RightMargin = 10 },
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
                            Text = name
                        }
                    ]
                },
                Graphic = LevelEditorUiFactory.PalletImage(PalletColors.Hex_1C121C),
                ActiveGraphic = LevelEditorUiFactory.PalletImage(PalletColors.Hex_1E6F50)
            };

            var saveSceneModalModel = new UiModalModel
            {
                Name = SaveSceneModalName,
                ResizeTexture = true,
                HorizontalLocationType = UiModalHorizontalLocationType.Center,
                VerticalLocationType = UiModalVerticalLocationType.Center,
                VerticalJustificationType = UiVerticalJustificationType.SpaceBetween,
                HorizontalModalSizeType = UiModalSizeType.FitContent,
                VerticalModalSizeType = UiModalSizeType.FitContent,
                HoverCursorName = CommonCursorNames.BasicCursorName,
                BackgroundTexture = LevelEditorUiFactory.PalletImage(PalletColors.Hex_C7CFDD, TextureRegionType.Tile),
                Blocks =
                [
                    ModalBlock("Save Scene Modal Block 1", "Save Scene Modal Label Row 1", UiHorizontalJustificationType.Center, UiVerticalJustificationType.Top, titleLabel),
                    ModalBlock("Save Scene Modal Block 2", "Save Scene Modal Editor Row 1", UiHorizontalJustificationType.Center, UiVerticalJustificationType.Center, nameInput),
                    ModalBlock("Save Scene Modal Block 3", "Save Scene Modal Buttons Row 1", UiHorizontalJustificationType.SpaceBetween, UiVerticalJustificationType.Center,
                        ModalButton("Save Scene Back Button", "Back", UiEventName.CloseSaveSceneModalClick),
                        ModalButton("Save Scene Confirm Button", "Confirm", UiEventName.SaveSceneClick))
                ]
            };
            _ = this._uiModalService.GetUiModalFromModel(saveSceneModalModel, makeActive: true);
        }

        /// <summary>
        /// Creates a modal block holding a single row.
        /// </summary>
        /// <param name="blockName">The block name.</param>
        /// <param name="rowName">The row name.</param>
        /// <param name="horizontalJustificationType">The horizontal justification.</param>
        /// <param name="blockVerticalJustificationType">The vertical justification of the block.</param>
        /// <param name="elements">The row elements.</param>
        /// <returns>The block model.</returns>
        static private UiBlockModel ModalBlock(string blockName, string rowName, UiHorizontalJustificationType horizontalJustificationType, UiVerticalJustificationType blockVerticalJustificationType, params IAmAUiElementModel[] elements)
        {
            return new UiBlockModel
            {
                Name = blockName,
                HorizontalJustificationType = horizontalJustificationType,
                VerticalJustificationType = blockVerticalJustificationType,
                Rows =
                [
                    new UiRowModel
                    {
                        Name = rowName,
                        ResizeTexture = true,
                        HorizontalJustificationType = horizontalJustificationType,
                        VerticalJustificationType = UiVerticalJustificationType.Center,
                        Elements = elements
                    }
                ]
            };
        }

        /// <summary>
        /// Creates a modal button with a text caption.
        /// </summary>
        /// <param name="name">The element name.</param>
        /// <param name="caption">The caption.</param>
        /// <param name="clickEventName">The click event name.</param>
        /// <returns>The button model.</returns>
        static private UiButtonModel ModalButton(string name, string caption, string clickEventName)
        {
            var button = LevelEditorUiFactory.Button(
                name,
                DarkBlueButtonsManifest.GetUnpressedCompositeEmptyButton(50, 50),
                DarkBlueButtonsManifest.GetPressedCompositeEmptyButton(50, 50),
                clickEventName);
            button.Text = LevelEditorUiFactory.Text(caption);

            return button;
        }
    }
}
