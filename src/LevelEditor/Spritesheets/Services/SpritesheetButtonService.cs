using BaseContent.BaseContentConstants.Images;
using Common.Controls.Cursors.Constants;
using Common.Controls.Cursors.Models;
using Common.Controls.Cursors.Services.Contracts;
using Common.DiskModels.Controls;
using Common.Tiling.Services.Contracts;
using Common.UserInterface.Enums;
using Common.UserInterface.Layout;
using Common.UserInterface.Models;
using Common.UserInterface.Nodes;
using Engine.Controls.Services.Contracts;
using Engine.Core.Textures.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.Graphics.Enum;
using LevelEditor.Controls.Constants;
using LevelEditor.Core.Constants;
using LevelEditor.Scenes.Models;
using LevelEditor.Spritesheets.Services.Contracts;
using LevelEditor.UserInterface;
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
	/// <param name="textureService">The texture service.</param>
	public sealed class SpritesheetButtonService(ICursorService cursorService, ITileService tileService, IControlService controlService, EditorState editorState, ITextureService textureService) : ISpritesheetButtonService
	{
		private readonly ICursorService _cursorService = cursorService;
		private readonly ITileService _tileService = tileService;
		private readonly IControlService _controlService = controlService;
		private readonly EditorState _editorState = editorState;
		private readonly ITextureService _textureService = textureService;

		/// <summary>
		/// The spritesheet buttons panel name.
		/// </summary>
		public const string SpritesheetPanelName = "Spritesheet Buttons Panel";

		/// <summary>
		/// The spritesheet button click event processor.
		/// </summary>
		/// <param name="node">The clicked button.</param>
		public void SpritesheetButtonClickEventProcessor(UiNode node)
		{
			if (node.Background is null)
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
			var elementGraphicModel = node.Background;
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
		/// Gets the panel model holding a button for each sprite of the spritesheet.
		/// </summary>
		/// <param name="spritesheetName">The spritesheet name.</param>
		/// <returns>The panel model.</returns>
		public PanelNodeModel GetSpritesheetPanelModel(string spritesheetName)
		{
			var spritesheetButtons = this.GetUiButtonsForSpritesheet(spritesheetName, new Point(32, 32));
			var flattenedButtons = spritesheetButtons?.SelectMany(row => row).Where(e => e is not null).ToArray();

			var buttons = new PanelNodeModel
			{
				Id = "Spritesheet Buttons",
				Direction = UiDirection.Row,
				Wrap = true,
				Scrollable = true,
				Gap = 6,
				Justify = UiJustify.Center,
				Children = flattenedButtons
			};
			var card = LevelEditorUiFactory.Card("Spritesheet Buttons Card", UiDirection.Column, 0, new UiEdges(14, 14, 14, 14), buttons);
			var frame = LevelEditorUiFactory.Frame(SpritesheetPanelName, UiAnchor.BottomRight, card);

			// Above the tile grid toggle, which sits in the same corner.
			frame.Margin = new UiEdges(LevelEditorUiFactory.ScreenMargin, LevelEditorUiFactory.ScreenMargin, LevelEditorUiFactory.ScreenMargin, 110);
			frame.MaxWidth = 340;
			frame.MaxHeight = 400;

			return frame;
		}

		/// <summary>
		/// Gets the user interface buttons for the spritesheet.
		/// </summary>
		/// <param name="spritesheetName">The spritesheet name.</param>
		/// <param name="spriteDimensions">The sprite dimensions.</param>
		/// <returns></returns>
		public ButtonNodeModel[][] GetUiButtonsForSpritesheet(string spritesheetName, Point spriteDimensions)
		{
			if (true == string.IsNullOrEmpty(spritesheetName))
			{
				return null;
			}

			// Only the size is read, so nothing needs to keep the spritesheet loaded afterwards.
			var textureReader = new object();

			if (false == this._textureService.TryCheckoutTexture(spritesheetName, textureReader, out var texture))
			{
				return null;
			}

			var horizontalSize = texture.Width / spriteDimensions.X;
			var verticalSize = texture.Height / spriteDimensions.Y;
			var buttons = new ButtonNodeModel[horizontalSize][];

			for (var i = 0; i < horizontalSize; i++)
			{
				buttons[i] = new ButtonNodeModel[verticalSize];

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

					var buttonWidth = UiLength.Pixels(spriteDimensions.X);
					var buttonHeight = UiLength.Pixels(spriteDimensions.Y);
					buttons[i][j] = new ButtonNodeModel
					{
						Id = textureName,
						Width = buttonWidth,
						Height = buttonHeight,
						Background = imageModel,
						ClickEventName = UiEventName.SpritesheetButtonClick
					};
				}
			}

			return buttons;
		}
	}
}
