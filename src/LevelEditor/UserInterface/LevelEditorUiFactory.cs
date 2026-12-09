using BaseContent.BaseContentConstants.Fonts;
using BaseContent.BaseContentConstants.Images;
using Common.UserInterface.Enums;
using Common.UserInterface.Layout;
using Common.UserInterface.Models;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Enum;
using LevelEditor.LevelEditorContent.Images.Manifests;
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
		/// Creates a piece of text sized to its content.
		/// </summary>
		/// <param name="id">The node id.</param>
		/// <param name="text">The text.</param>
		/// <param name="margin">The margin.</param>
		/// <returns>The node model.</returns>
		static internal TextNodeModel Label(string id, string text, UiEdges margin = default)
		{
			return new TextNodeModel
			{
				Id = id,
				Text = text,
				FontName = FontNames.MonoBold,
				TextColor = PalletColors.Hex_BF6F4A,
				Margin = margin
			};
		}

		/// <summary>
		/// Creates a button showing an image, which animates when clicked.
		/// </summary>
		/// <param name="id">The node id.</param>
		/// <param name="unpressed">The resting frame.</param>
		/// <param name="pressed">The pressed frame.</param>
		/// <param name="clickEventName">The click event name.</param>
		/// <returns>The node model.</returns>
		static internal ButtonNodeModel Button(string id, ImageBaseModel unpressed, ImageBaseModel pressed, string clickEventName)
		{
			var size = unpressed.GetDimensions();

			return new ButtonNodeModel
			{
				Id = id,
				Width = UiLength.Pixels(size.Width),
				Height = UiLength.Pixels(size.Height),
				ClickAnimation = ClickAnimation(unpressed, pressed),
				ClickEventName = clickEventName
			};
		}

		/// <summary>
		/// Creates a button with a text caption.
		/// </summary>
		/// <param name="id">The node id.</param>
		/// <param name="caption">The caption.</param>
		/// <param name="clickEventName">The click event name.</param>
		/// <param name="width">The button width.</param>
		/// <param name="height">The button height.</param>
		/// <param name="margin">The margin.</param>
		/// <returns>The node model.</returns>
		static internal ButtonNodeModel TextButton(string id, string caption, string clickEventName, int width, int height, UiEdges margin = default)
		{
			return new ButtonNodeModel
			{
				Id = id,
				Width = UiLength.Pixels(width),
				Height = UiLength.Pixels(height),
				Margin = margin,
				Justify = UiJustify.Center,
				Align = UiAlign.Center,
				ClickAnimation = ClickAnimation(
					DarkBlueButtonsManifest.GetUnpressedCompositeEmptyButton(width, height),
					DarkBlueButtonsManifest.GetPressedCompositeEmptyButton(width, height)),
				ClickEventName = clickEventName,
				Children = [Label($"{id} Caption", caption)]
			};
		}

		/// <summary>
		/// Creates a row with the panel background.
		/// </summary>
		/// <param name="id">The node id.</param>
		/// <param name="justify">Where the children sit along the row.</param>
		/// <param name="children">The children.</param>
		/// <returns>The node model.</returns>
		static internal PanelNodeModel PanelRow(string id, UiJustify justify, params UiNodeModel[] children)
		{
			return new PanelNodeModel
			{
				Id = id,
				Direction = UiDirection.Row,
				Justify = justify,
				Align = UiAlign.Center,
				Background = PalletImage(PalletColors.Hex_C7CFDD),
				Children = children
			};
		}

		/// <summary>
		/// Creates a menu row holding a label followed by a button.
		/// </summary>
		/// <param name="id">The node id.</param>
		/// <param name="labelId">The label id.</param>
		/// <param name="labelText">The label text.</param>
		/// <param name="button">The button.</param>
		/// <returns>The node model.</returns>
		static internal PanelNodeModel LabeledButtonRow(string id, string labelId, string labelText, ButtonNodeModel button)
		{
			var label = Label(labelId, labelText, new UiEdges(10, 0, 5, 0));
			var row = PanelRow(id, UiJustify.Start, label, button);
			row.Margin = new UiEdges(0, 20, 0, 0);

			return row;
		}

		static private TriggeredAnimationModel ClickAnimation(ImageBaseModel unpressed, ImageBaseModel pressed)
		{
			return new TriggeredAnimationModel
			{
				CurrentFrameIndex = 0,
				FrameDuration = 500,
				Frames = [unpressed, pressed],
				RestingFrameIndex = 0
			};
		}
	}
}
