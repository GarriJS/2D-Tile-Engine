using Common.UserInterface.Layout;
using Common.UserInterface.Nodes;
using Common.UserInterface.Services.Contracts;
using Engine.Core.Fonts.Services.Contracts;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Models.Contracts;
using Engine.Graphics.Services.Contracts;
using Engine.Physics.Models.SubAreas;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Common.UserInterface.Services
{
	/// <summary>
	/// Draws the user interface screen.
	/// </summary>
	public sealed class UiRenderer(UiScreen screen, UiPointer pointer, IUiTextMeasurer textMeasurer, IImageService imageService, IFontService fontService) : IAmDrawable
	{
		private static readonly RasterizerState ClippedRasterizerState = new()
		{
			ScissorTestEnable = true,
			CullMode = CullMode.None
		};

		private readonly UiScreen _screen = screen;
		private readonly UiPointer _pointer = pointer;
		private readonly IUiTextMeasurer _textMeasurer = textMeasurer;
		private readonly IImageService _imageService = imageService;
		private readonly IFontService _fontService = fontService;
		private readonly ConditionalWeakTable<UiNode, Dictionary<ImageBaseModel, (IAmAImage Image, UiSize Size)>> _images = new();
		private readonly Stack<Rectangle> _clips = new();

		/// <inheritdoc />
		public int DrawLayer { get; set; }

		/// <summary>
		/// Gets or sets where the pointer is, which is where tooltips appear.
		/// </summary>
		public Vector2 PointerPosition { get; set; }

		/// <inheritdoc />
		/// <remarks>Draws the panels, then the modals, then the tooltip.</remarks>
		public void Draw(GameTime gameTime, DrawContext drawContext)
		{
			foreach (var panel in this._screen.Panels)
				this.DrawNode(gameTime, drawContext, panel);

			foreach (var modal in this._screen.Modals)
				this.DrawNode(gameTime, drawContext, modal);

			this.DrawTooltip(drawContext);
		}

		/// <summary>
		/// Draws a node and then its children, unless the node is hidden.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="node">The node.</param>
		private void DrawNode(GameTime gameTime, DrawContext drawContext, UiNode node)
		{
			if (false == node.Visible)
				return;

			var color = true == node.Enabled ? Color.White : Color.Gray;
			var pressed = this._pointer.Pressed == node;

			switch (node)
			{
				case UiButtonNode { ClickAnimation.Frames.Length: > 0 } button:
					var frames = button.ClickAnimation.Frames;
					this.DrawImage(gameTime, drawContext, node, frames[pressed && frames.Length > 1 ? 1 : 0], color);

					break;
				case UiTextInputNode { IsActive: true, ActiveBackground: not null } input:
					this.DrawImage(gameTime, drawContext, node, input.ActiveBackground, color);

					break;
				default:
					this.DrawImage(gameTime, drawContext, node, node.Background, color);

					break;
			}

			switch (node)
			{
				case UiImageNode image:
					this.DrawImage(gameTime, drawContext, node, image.Image, color);

					break;
				case UiCheckboxNode checkbox:
					this.DrawImage(gameTime, drawContext, node, true == checkbox.IsChecked ? checkbox.CheckedImage : checkbox.UncheckedImage, color);

					break;
				case UiTextNode text:
					this.DrawText(drawContext, text.FontName, text.Text, new Vector2(node.Bounds.X, node.Bounds.Y), text.TextColor, node.Enabled);

					break;
				case UiTextInputNode input:
					this.DrawTextInput(gameTime, drawContext, input);

					break;
			}

			this.DrawChildren(gameTime, drawContext, node);
		}

		/// <summary>
		/// Draws the children of a node, clipping them to the node when it scrolls.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="node">The node.</param>
		private void DrawChildren(GameTime gameTime, DrawContext drawContext, UiNode node)
		{
			var clipped = node is UiPanelNode { Scrollable: true };

			if (true == clipped)
				this.PushClip(drawContext, node.Bounds);

			foreach (var child in node.Children)
				this.DrawNode(gameTime, drawContext, child);

			if (true == clipped)
				this.PopClip(drawContext);
		}

		/// <summary>
		/// Draws an image stretched to the bounds of the node.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="node">The node.</param>
		/// <param name="model">The image model.</param>
		/// <param name="color">The tint.</param>
		private void DrawImage(GameTime gameTime, DrawContext drawContext, UiNode node, ImageBaseModel model, Color color)
		{
			if (model is null)
				return;

			var images = this._images.GetOrCreateValue(node);

			var size = new UiSize(node.Bounds.Width, node.Bounds.Height);

			if (false == images.TryGetValue(model, out var entry))
				entry = (this._imageService.GetImageFromModel(model), default);

			// Resizing is not repeatable for composite images, so it only happens when the size changes.
			if ((entry.Size != size) || (false == images.ContainsKey(model)))
			{
				entry.Image.SetDrawDimensions(new SubArea { Width = size.Width, Height = size.Height });
				entry.Size = size;
				images[model] = entry;
			}

			entry.Image.Draw(gameTime, drawContext, new Vector2(node.Bounds.X, node.Bounds.Y), color);
		}

		/// <summary>
		/// Draws text one line at a time, dimming it when disabled.
		/// </summary>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="fontName">The font name.</param>
		/// <param name="text">The text.</param>
		/// <param name="position">The position of the first line.</param>
		/// <param name="color">The color.</param>
		/// <param name="enabled">A value indicating whether the node is enabled.</param>
		private void DrawText(DrawContext drawContext, string fontName, string text, Vector2 position, Color color, bool enabled)
		{
			if (true == string.IsNullOrEmpty(text))
				return;

			var lineHeight = this._textMeasurer.Measure(fontName, "A").Y;
			var tint = true == enabled ? color : Color.Lerp(color, Color.Gray, 0.5f);

			foreach (var line in text.Split('\n'))
			{
				drawContext.WritingService.Draw(fontName, line, position, tint);
				position.Y += lineHeight;
			}
		}

		/// <summary>
		/// Draws the text of a text input with a blinking caret while it is active.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="input">The text input node.</param>
		private void DrawTextInput(GameTime gameTime, DrawContext drawContext, UiTextInputNode input)
		{
			var lineHeight = this._textMeasurer.Measure(input.FontName, "A").Y;
			var position = new Vector2(input.Bounds.X, input.Bounds.Y + ((input.Bounds.Height - lineHeight) / 2));
			this.DrawText(drawContext, input.FontName, input.Text, position, input.TextColor, input.Enabled);

			// The caret blinks.
			if ((false == input.IsActive) ||
				(0 != ((long)(gameTime.TotalGameTime.TotalMilliseconds / 500) % 2)))
				return;

			var caretIndex = Math.Clamp(input.CaretIndex, 0, input.Text?.Length ?? 0);
			var caretX = this._textMeasurer.Measure(input.FontName, input.Text?[..caretIndex]).X;
			drawContext.DrawingService.DrawRectangle(new Rectangle((int)(position.X + caretX), (int)position.Y, 2, (int)lineHeight), input.TextColor);
		}

		/// <summary>
		/// Draws the tooltip of the hovered node next to the pointer.
		/// </summary>
		/// <param name="drawContext">The draw context.</param>
		private void DrawTooltip(DrawContext drawContext)
		{
			var tooltip = this._pointer.Tooltip;
			var font = this._fontService.DebugSpriteFont;

			if ((true == string.IsNullOrEmpty(tooltip)) ||
				(font is null))
				return;

			var textSize = font.MeasureString(tooltip);
			var padding = 4f;
			var area = this._screen.PlaceTooltip(this.PointerPosition, new UiSize(textSize.X + (padding * 2), textSize.Y + (padding * 2)));
			drawContext.DrawingService.DrawRectangle(new Rectangle((int)area.X, (int)area.Y, (int)area.Width, (int)area.Height), Color.Black * 0.85f);
			drawContext.WritingService.Draw(font, tooltip, new Vector2(area.X + padding, area.Y + padding), Color.White);
		}

		/// <summary>
		/// Limits drawing to the bounds, within any clip already in place.
		/// </summary>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="bounds">The bounds.</param>
		private void PushClip(DrawContext drawContext, UiRect bounds)
		{
			var clip = new Rectangle((int)bounds.X, (int)bounds.Y, (int)bounds.Width, (int)bounds.Height);

			if (this._clips.Count > 0)
				clip = Rectangle.Intersect(clip, this._clips.Peek());

			this._clips.Push(clip);
			this.ApplyClip(drawContext, clip);
		}

		/// <summary>
		/// Restores the clip that was in place before the last one was pushed.
		/// </summary>
		/// <param name="drawContext">The draw context.</param>
		private void PopClip(DrawContext drawContext)
		{
			this._clips.Pop();
			this.ApplyClip(drawContext, this._clips.Count > 0 ? this._clips.Peek() : null);
		}

		/// <summary>
		/// Restarts the sprite batch with the given clip, or without one.
		/// </summary>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="clip">The clip, or nothing to draw without one.</param>
		private void ApplyClip(DrawContext drawContext, Rectangle? clip)
		{
			// The restarted draw keeps the transform, so a camera's view is not lost part way through.
			var transform = drawContext.DrawingService.Transform;
			drawContext.DrawingService.EndDraw();

			if (clip is null)
			{
				if (transform is Matrix cameraTransform)
					drawContext.DrawingService.BeginDraw(cameraTransform);
				else
					drawContext.DrawingService.BeginDraw();

				return;
			}

			var viewport = drawContext.GraphicsDeviceService.GraphicsDevice.Viewport.Bounds;
			drawContext.GraphicsDeviceService.GraphicsDevice.ScissorRectangle = Rectangle.Intersect(clip.Value, viewport);
			drawContext.DrawingService.SpriteBatch.Begin(blendState: BlendState.AlphaBlend, samplerState: SamplerState.PointClamp, rasterizerState: ClippedRasterizerState, transformMatrix: transform);
		}
	}
}
