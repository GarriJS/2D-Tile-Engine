using BaseContent.BaseContentConstants.Fonts;
using BaseContent.BaseContentConstants.Images;
using Common.Controls.Cursors.Constants;
using Common.DiskModels.UserInterface;
using Common.DiskModels.UserInterface.Contracts;
using Common.DiskModels.UserInterface.Elements;
using Common.UserInterface.Enums;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Enum;
using Microsoft.Xna.Framework;

namespace LevelEditor.UserInterface
{
	/// <summary>
	/// Creates the user interface models which share the level editor's style.
	/// </summary>
	static internal class LevelEditorUiFactory
	{
		/// <summary>
		/// Creates a solid color image from the pallet.
		/// </summary>
		/// <param name="color">The pallet color.</param>
		/// <param name="textureRegionType">The texture region type.</param>
		/// <returns>The image model.</returns>
		static internal SimpleImageModel PalletImage(Color color, TextureRegionType textureRegionType = TextureRegionType.Fill)
		{
			return new SimpleImageModel
			{
				TextureName = "pallet",
				TextureRegion = new TextureRegionModel
				{
					TextureRegionType = textureRegionType,
					TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(color)
				}
			};
		}

		/// <summary>
		/// Creates a single line of text.
		/// </summary>
		/// <param name="text">The text.</param>
		/// <returns>The text model.</returns>
		static internal SimpleTextModel Text(string text)
		{
			return new SimpleTextModel
			{
				TextColor = PalletColors.Hex_BF6F4A,
				FontName = FontNames.MonoBold,
				TextLines =
				[
					new TextLineModel
					{
						IsManualBreak = true,
						Text = text
					}
				]
			};
		}

		/// <summary>
		/// Creates a text element sized to its content.
		/// </summary>
		/// <param name="name">The element name.</param>
		/// <param name="text">The text.</param>
		/// <param name="margin">The margin.</param>
		/// <returns>The element model.</returns>
		static internal UiTextModel Label(string name, string text, UiMarginModel margin = null)
		{
			return new UiTextModel
			{
				Name = name,
				Margin = margin,
				HorizontalSizeType = UiElementSizeType.FitContent,
				VerticalSizeType = UiElementSizeType.FitContent,
				Text = Text(text)
			};
		}

		/// <summary>
		/// Creates a button sized to its content which animates when clicked.
		/// </summary>
		/// <param name="name">The element name.</param>
		/// <param name="unpressed">The resting frame.</param>
		/// <param name="pressed">The pressed frame.</param>
		/// <param name="clickEventName">The click event name.</param>
		/// <returns>The element model.</returns>
		static internal UiButtonModel Button(string name, ImageBaseModel unpressed, ImageBaseModel pressed, string clickEventName)
		{
			return new UiButtonModel
			{
				Name = name,
				HorizontalSizeType = UiElementSizeType.FitContent,
				VerticalSizeType = UiElementSizeType.FitContent,
				ClickableAreaAnimation = new TriggeredAnimationModel
				{
					CurrentFrameIndex = 0,
					FrameDuration = 500,
					Frames = [unpressed, pressed],
					RestingFrameIndex = 0,
				},
				ClickableAreaScaler = new Vector2(1, 1),
				ClickEventName = clickEventName
			};
		}

		/// <summary>
		/// Creates a row with the panel background.
		/// </summary>
		/// <param name="name">The row name.</param>
		/// <param name="horizontalJustificationType">The horizontal justification.</param>
		/// <param name="elements">The row elements.</param>
		/// <returns>The row model.</returns>
		static internal UiRowModel PanelRow(string name, UiHorizontalJustificationType horizontalJustificationType, params IAmAUiElementModel[] elements)
		{
			return new UiRowModel
			{
				Name = name,
				ResizeTexture = true,
				BackgroundTexture = PalletImage(PalletColors.Hex_C7CFDD),
				HorizontalJustificationType = horizontalJustificationType,
				VerticalJustificationType = UiVerticalJustificationType.Center,
				Elements = elements
			};
		}

		/// <summary>
		/// Creates a menu row holding a label followed by a button.
		/// </summary>
		/// <param name="name">The row name.</param>
		/// <param name="labelName">The label element name.</param>
		/// <param name="labelText">The label text.</param>
		/// <param name="button">The button.</param>
		/// <returns>The row model.</returns>
		static internal UiRowModel LabeledButtonRow(string name, string labelName, string labelText, UiButtonModel button)
		{
			var label = Label(labelName, labelText, new UiMarginModel { LeftMargin = 10, RightMargin = 5 });
			var row = PanelRow(name, UiHorizontalJustificationType.Left, label, button);
			row.ExtendBackgroundToMargin = true;
			row.Margin = new UiMarginModel { TopMargin = 20 };
			row.HoverCursorName = CommonCursorNames.BasicCursorName;

			return row;
		}
	}
}
