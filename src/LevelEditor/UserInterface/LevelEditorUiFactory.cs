using BaseContent.BaseContentConstants.Fonts;
using BaseContent.BaseContentConstants.Images;
using Common.UserInterface.Enums;
using Common.UserInterface.Layout;
using Common.UserInterface.Models;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Enums;
using Engine.Graphics.Services.Contracts;
using LevelEditor.LevelEditorContent.Images.Manifests;
using Microsoft.Xna.Framework;

namespace LevelEditor.UserInterface
{
	/// <summary>
	/// Creates the user interface models which share the level editor's style.
	/// </summary>
	internal static class LevelEditorUiFactory
	{
		/// <summary>
		/// Creates a solid color image from the palette.
		/// </summary>
		/// <param name="color">The palette color.</param>
		/// <param name="textureRegionMode">The texture region mode.</param>
		/// <returns>The image model.</returns>
		internal static SimpleImageModel PaletteImage(Color color, TextureRegionMode textureRegionMode = TextureRegionMode.Fill)
		{
			var textureBox = PaletteColorToTextureBoxHelper.GetPaletteColorTextureBox(color);
			var result = new SimpleImageModel
			{
				TextureName = "pallet",
				TextureRegion = new TextureRegionModel
				{
					TextureRegionMode = textureRegionMode,
					TextureBox = textureBox
				}
			};

			return result;
		}

		/// <summary>
		/// Creates a piece of text sized to its content.
		/// </summary>
		/// <param name="id">The node id.</param>
		/// <param name="text">The text.</param>
		/// <param name="margin">The margin.</param>
		/// <returns>The node model.</returns>
		internal static TextNodeModel Label(string id, string text, UiEdges margin = default)
		{
			var result = new TextNodeModel
			{
				Id = id,
				Text = text,
				FontName = FontNames.MonoBold,
				TextColor = PaletteColors.Hex_BF6F4A,
				Margin = margin
			};

			return result;
		}

		/// <summary>
		/// Creates a button showing an image, which animates when clicked. The button is the size of its resting frame.
		/// </summary>
		/// <param name="imageService">The image service, which builds the resting frame to measure it.</param>
		/// <param name="id">The node id.</param>
		/// <param name="unpressed">The resting frame.</param>
		/// <param name="pressed">The pressed frame.</param>
		/// <param name="clickEventName">The click event name.</param>
		/// <returns>The node model.</returns>
		internal static ButtonNodeModel Button(IImageService imageService, string id, ImageBaseModel unpressed, ImageBaseModel pressed, string clickEventName)
		{
			var unpressedImage = imageService.GetImageFromModel(unpressed);
			var size = unpressedImage.Dimensions;
			var buttonWidth = UiLength.Pixels(size.Width);
			var buttonHeight = UiLength.Pixels(size.Height);
			var clickAnimation = ClickAnimation(unpressed, pressed);
			var result = new ButtonNodeModel
			{
				Id = id,
				Width = buttonWidth,
				Height = buttonHeight,
				ClickAnimation = clickAnimation,
				ClickEventName = clickEventName
			};

			return result;
		}

		/// <summary>
		/// Creates a button with a text caption.
		/// </summary>
		/// <param name="id">The node id.</param>
		/// <param name="caption">The caption.</param>
		/// <param name="clickEventName">The click event name.</param>
		/// <param name="width">The button width.</param>
		/// <param name="height">The button height.</param>
		/// <returns>The node model.</returns>
		internal static ButtonNodeModel TextButton(string id, string caption, string clickEventName, int width, int height)
		{
			var buttonWidth = UiLength.Pixels(width);
			var buttonHeight = UiLength.Pixels(height);
			var unpressedImage = DarkBlueButtonsManifest.GetUnpressedCompositeEmptyButton(width, height);
			var pressedImage = DarkBlueButtonsManifest.GetPressedCompositeEmptyButton(width, height);
			var clickAnimation = ClickAnimation(unpressedImage, pressedImage);
			var label = Label($"{id} Caption", caption);
			var result = new ButtonNodeModel
			{
				Id = id,
				Width = buttonWidth,
				Height = buttonHeight,
				Justify = UiJustify.Center,
				Align = UiAlign.Center,
				ClickAnimation = clickAnimation,
				ClickEventName = clickEventName,
				Children = [label]
			};

			return result;
		}

		/// <summary>
		/// The distance kept between a panel and the edge of the screen.
		/// </summary>
		internal const float ScreenMargin = 12;

		/// <summary>
		/// The thickness of the dark border around a panel.
		/// </summary>
		private const float FrameThickness = 3;

		/// <summary>
		/// Creates a column or row on the panel background, without any placement.
		/// </summary>
		/// <param name="id">The node id.</param>
		/// <param name="direction">The stacking direction.</param>
		/// <param name="gap">The gap between children.</param>
		/// <param name="padding">The padding.</param>
		/// <param name="children">The children.</param>
		/// <returns>The node model.</returns>
		internal static PanelNodeModel Card(string id, UiDirection direction, float gap, UiEdges padding, params UiNodeModel[] children)
		{
			var background = PaletteImage(PaletteColors.Hex_C7CFDD);
			var result = new PanelNodeModel
			{
				Id = id,
				Direction = direction,
				Gap = gap,
				Padding = padding,
				Align = UiAlign.Stretch,
				Background = background,
				Children = children
			};

			return result;
		}

		/// <summary>
		/// Surrounds the content with a dark border and places it against the screen.
		/// </summary>
		/// <param name="id">The id of the whole panel.</param>
		/// <param name="anchor">The screen edge or corner.</param>
		/// <param name="content">The content.</param>
		/// <returns>The node model.</returns>
		internal static PanelNodeModel Frame(string id, UiAnchor anchor, PanelNodeModel content)
		{
			var background = PaletteImage(PaletteColors.Hex_1C121C);
			var result = new PanelNodeModel
			{
				Id = id,
				Anchor = anchor,
				Margin = new UiEdges(ScreenMargin, ScreenMargin, ScreenMargin, ScreenMargin),
				Padding = new UiEdges(FrameThickness, FrameThickness, FrameThickness, FrameThickness),
				Align = UiAlign.Stretch,
				Background = background,
				Children = [content]
			};

			return result;
		}

		/// <summary>
		/// Creates a row whose children are centered across it.
		/// </summary>
		/// <param name="id">The node id.</param>
		/// <param name="justify">Where the children sit along the row.</param>
		/// <param name="gap">The gap between children.</param>
		/// <param name="children">The children.</param>
		/// <returns>The node model.</returns>
		internal static PanelNodeModel Row(string id, UiJustify justify, float gap, params UiNodeModel[] children)
		{
			var result = new PanelNodeModel
			{
				Id = id,
				Direction = UiDirection.Row,
				Justify = justify,
				Align = UiAlign.Center,
				Gap = gap,
				Children = children
			};

			return result;
		}

		/// <summary>
		/// Creates a menu row holding a label with a button at the far end, so the buttons of a menu line up.
		/// </summary>
		/// <param name="id">The node id.</param>
		/// <param name="labelId">The label id.</param>
		/// <param name="labelText">The label text.</param>
		/// <param name="button">The button.</param>
		/// <returns>The node model.</returns>
		internal static PanelNodeModel LabeledButtonRow(string id, string labelId, string labelText, ButtonNodeModel button)
		{
			var label = Label(labelId, labelText);
			var result = Row(id, UiJustify.SpaceBetween, 24, label, button);

			return result;
		}

		/// <summary>
		/// Creates the animation of a button that shows the pressed frame for the length of a click.
		/// </summary>
		/// <param name="unpressed">The unpressed frame.</param>
		/// <param name="pressed">The pressed frame.</param>
		/// <returns>The animation model.</returns>
		private static TriggeredAnimationModel ClickAnimation(ImageBaseModel unpressed, ImageBaseModel pressed)
		{
			var result = new TriggeredAnimationModel
			{
				CurrentFrameIndex = 0,
				FrameDuration = 500,
				Frames = [unpressed, pressed],
				RestingFrameIndex = 0
			};

			return result;
		}
	}
}
