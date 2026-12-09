using BaseContent.BaseContentConstants.Images;
using Common.Controls.CursorInteractions.Models;
using Common.Controls.Cursors.Constants;
using Common.Controls.Cursors.Models;
using Common.Controls.Cursors.Services.Contracts;
using Common.DiskModels.Controls;
using Common.DiskModels.UserInterface;
using Common.DiskModels.UserInterface.Elements;
using Common.Tiling.Services.Contracts;
using Common.UserInterface.Enums;
using Common.UserInterface.Models;
using Common.UserInterface.Models.Contracts;
using Common.UserInterface.Services.Contracts;
using Engine.Controls.Services.Contracts;
using Engine.Core.Textures.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.Graphics.Enum;
using LevelEditor.Controls.Constants;
using LevelEditor.Core.Constants;
using LevelEditor.Scenes.Models;
using LevelEditor.Spritesheets.Services.Contracts;
using Microsoft.Xna.Framework;
using System.Linq;

namespace LevelEditor.Spritesheets.Services
{
	/// <summary>
	/// Represents a user interface service.
	/// </summary>
	/// <remarks>
	/// Initializes the spritesheet button service.
	/// </remarks>
	/// <param name="cursorService">The cursor service.</param>
	/// <param name="tileService">The tile service.</param>
	/// <param name="controlService">The control service.</param>
	/// <param name="editorState">The editor state.</param>
	/// <param name="uiZoneService">The ui zone service.</param>
	/// <param name="textureService">The texture service.</param>
	public class SpritesheetButtonService(ICursorService cursorService, ITileService tileService, IControlService controlService, EditorState editorState, IUiZoneService uiZoneService, ITextureService textureService) : ISpritesheetButtonService
	{
		readonly private ICursorService _cursorService = cursorService;
		readonly private ITileService _tileService = tileService;
		readonly private IControlService _controlService = controlService;
		readonly private EditorState _editorState = editorState;
		readonly private IUiZoneService _uiZoneService = uiZoneService;
		readonly private ITextureService _textureService = textureService;

		/// <summary>
		/// The spritesheet buttons zone name.
		/// </summary>
		public const string SpritesheetZoneName = "Spritesheet Buttons Zone";

		/// <summary>
		/// The spritesheet button click event processor.
		/// </summary>
		/// <param name="cursorInteraction">The cursor interaction.</param>
		public void SpritesheetButtonClickEventProcessor(CursorInteraction cursorInteraction)
		{
			if (cursorInteraction.Subject is not IAmAUiElement element)
			{
				// LOGGING
				return;
            }

            if (false == this._cursorService.Cursors.TryGetValue(CommonCursorNames.TileGridCursorName, out var tileGridCursor))
			{
				// LOGGING
				return;
			}

			this._cursorService.CursorControlComponent.SetPrimaryCursor(tileGridCursor, maintainHoverState: true);
			var position = this._controlService.ControlState.MousePosition;
			var localTileLocation = this._tileService.GetLocalTileCoordinates(position);
			var elementGraphicModel = element.Graphic.ToModel();
			var secondaryCursorModel = new CursorModel
			{
				CursorName = LevelEditorCursorNames.SpritesheetButtonCursorName,
				AboveUi = false,
				Offset = new Vector2
				{
					X = localTileLocation.X - position.X,
					Y = localTileLocation.Y - position.Y
				},
				Graphic = elementGraphicModel,
				CursorUpdaterName = LevelEditorCursorUpdatersNames.SpritesheetButtonCursorUpdater
			};
			var secondaryCursor = this._cursorService.GetCursorFromModel(secondaryCursorModel, addCursor: false, drawLayerOffset: 1);
			this._cursorService.CursorControlComponent.AddSecondaryCursor(secondaryCursor, disableExisting: true);

			if (false == this._cursorService.Cursors.TryGetValue(CommonCursorNames.BasicCursorName, out var primaryCursor))
			{
				// LOGGING
				return;
			}

			var secondaryHoverCursorModel = new CursorModel
			{
				CursorName = LevelEditorCursorNames.SpritesheetButtonCursorName,
				AboveUi = true,
				Offset = new Vector2
				{
					X = (primaryCursor?.Graphic.Dimensions.Width ?? 25) + 3,
					Y = 0
				},
				Graphic = elementGraphicModel
			};
			var secondaryHoverCursor = this._cursorService.GetCursorFromModel(secondaryHoverCursorModel, addCursor: false);
			this._cursorService.CursorControlComponent.AddSecondaryHoverCursor(secondaryHoverCursor, disableExisting: true);
			var addTileParams = new AddTileParams
			{
				TileGraphic = elementGraphicModel
			};
			this._editorState.AddTileParameters = addTileParams;
		}

		/// <summary>
		/// Updates the spritesheet button trailing cursor.
		/// </summary>
		/// <param name="cursor">The cursor.</param>\
		/// <param name="gameTime">The game time.</param>
		public void SpritesheetButtonCursorUpdater(Cursor cursor, GameTime gameTime)
		{
			var localTileLocation = this._tileService.GetLocalTileCoordinates(cursor.Position.Coordinates);
			cursor.Offset = new Vector2
			{
				X = localTileLocation.X - cursor.Position.Coordinates.X,
				Y = localTileLocation.Y - cursor.Position.Coordinates.Y
			};
		}

		/// <summary>
		/// Gets the user interface zone for the spritesheet buttons.
		/// </summary>
		/// <param name="spritesheetName">The spritesheet name.</param>
		/// <param name="backgroundTexture">The background texture.</param>
		/// <param name="uiZonePositionType">The user interface zone position type.</param>
		/// <returns>The user interface zone.</returns>
		public UiZone GetUiZoneForSpritesheet(string spritesheetName, string backgroundTexture, UiZonePositionType uiZonePositionType)
		{
			var spritesheetButtons = this.GetUiButtonsForSpritesheet(spritesheetName, new Point(32, 32));
			var flattenedButtons = spritesheetButtons?.SelectMany(row => row).ToArray();
			var uiZoneModel = new UiZoneModel
			{
				Name = SpritesheetZoneName,
				UiZonePositionType = uiZonePositionType,
				VerticalJustificationType = UiVerticalJustificationType.Bottom,
				Blocks =
				[
					new UiBlockModel
					{
						ResizeTexture = true,
						FlexRows = true,
						HoverCursorName = CommonCursorNames.BasicCursorName,
						BackgroundTexture = new SimpleImageModel
						{
							TextureName = "pallet",
							TextureRegion = new TextureRegionModel
							{
								TextureRegionType = TextureRegionType.Fill,
								TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColorAdditions.Hex_404040_Transparent)
							}
						},
						Rows =
						[
							new UiRowModel
							{
								Name = "Spritesheet Buttons Row",
								Margin = new UiMarginModel
								{
									TopMargin = 15,
									BottomMargin = 30,
								},
								HorizontalJustificationType =  UiHorizontalJustificationType.Center,
								VerticalJustificationType = UiVerticalJustificationType.Bottom,
								Elements = flattenedButtons
							}
						]
					}
				]
			};

			return this._uiZoneService.GetUiZoneFromModel(uiZoneModel);
		}

		/// <summary>
		/// Gets the user interface buttons for the spritesheet.
		/// </summary>
		/// <param name="spritesheetName">The spritesheet name.</param>
		/// <param name="spriteDimensions">The sprite dimensions.</param>
		/// <returns></returns>
		public UiButtonModel[][] GetUiButtonsForSpritesheet(string spritesheetName, Point spriteDimensions)
		{
			if (true == string.IsNullOrEmpty(spritesheetName))
			{
				return null;
			}

			if (false == this._textureService.TryGetTexture(spritesheetName, out var texture))
			{
				return null;
			}

			var horizontalSize = texture.Width / spriteDimensions.X;
			var verticalSize = texture.Height / spriteDimensions.Y;
			var buttons = new UiButtonModel[horizontalSize][];

			for (var i = 0; i < horizontalSize; i++)
			{
				buttons[i] = new UiButtonModel[verticalSize];

				for (var j = 0; j < verticalSize; j++)
				{
					var imageModel = new SimpleImageModel
					{
						TextureName = spritesheetName,
						TextureRegion = new TextureRegionModel
						{
							TextureRegionType = TextureRegionType.Simple,
							TextureBox = new Rectangle
							{
								X = i * spriteDimensions.X,
								Y = j * spriteDimensions.Y,
								Width = spriteDimensions.X,
								Height = spriteDimensions.Y
							}
						}
					};
					var textureName = this._textureService.GetTextureName(imageModel.TextureName, imageModel.TextureRegion.TextureBox);

					if (false == this._textureService.TryGetTexture(textureName, out var buttonTexture))
					{
						continue;
					}

					buttons[i][j] = new UiButtonModel
					{
						Name = textureName,
						Margin = new UiMarginModel
						{ 
							LeftMargin = 2,
							RightMargin = 2,
						},
						FixedSized = new Vector2
						{
							X = spriteDimensions.X,
							Y = spriteDimensions.Y
						},
						Graphic = imageModel,
						Text = null,
						ClickableAreaScaler = new Vector2
						{
							X = 1,
							Y = 1
						},
						ClickEventName = UiEventName.SpritesheetButtonClick
					};
				}
			}

			return buttons;
		}
	}
}
