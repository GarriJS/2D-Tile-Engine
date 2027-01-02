using Engine.Controls.Models;
using Engine.Controls.Typing;
using Engine.Controls.Typing.Models;
using Engine.Controls.Typing.Models.Contracts;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Enums;
using Engine.Graphics.Models.Abstract;
using Engine.Monogame;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Engine.Graphics.Models
{
	/// <summary>
	/// Represents text the player can edit: typing, deleting, moving a cursor and highlighting, within the line and length
	/// limits it is given.
	/// </summary>
	public sealed class WritableText : GraphicalTextBase, IHaveATextHighlightingState
	{
		/// <summary>
		/// The editor for the text lines, kept so editing doesn't build one every frame, or null before the first edit.
		/// </summary>
		private TextEditor? _textEditor;

		/// <summary>
		/// Gets or sets a value indicating whether the text is being edited.
		/// </summary>
		public required bool TextIsBeingEdited { get; set; }

		/// <inheritdoc />
		public required TextHighlightingState TextHighlightingState { get; set; }

		/// <summary>
		/// Gets or sets where the highlighted text starts.
		/// </summary>
		public required TextPosition StartAnchor { get; set; }

		/// <summary>
		/// Gets or sets where the highlighted text ends.
		/// </summary>
		public required TextPosition EndAnchor { get; set; }

		/// <summary>
		/// Gets or sets the text cursor.
		/// </summary>
		public required TextCursor TextCursor { get; set; }

		/// <summary>
		/// Updates the text.
		/// </summary>
		/// <param name="freshKeys">The fresh keys.</param>
		/// <param name="pressedKeys">The pressed keys.</param>
		/// <param name="typedText">The text typed since the frame before, of which only what the font can draw is used.</param>
		public void UpdateText(IReadOnlyList<Keys> freshKeys, IReadOnlyList<ElapsedTimeExtender<Keys>> pressedKeys, string typedText = "")
		{
			var textConstraints = new TextConstraints
			{
				MaxLineCharacterCount = this.MaxLineCharacterCount,
				MaxLinesCount = this.MaxLinesCount,
				TextHighlightingState = this.TextHighlightingState
			};
			var textEditor = this.GetTextEditor();
			var supportedText = KeyboardHelper.GetSupportedText(typedText, this.Font);
			var typingResult = textEditor.ModifyTextLines(textConstraints, this.TextCursor.Position, freshKeys, pressedKeys, supportedText);
			this.TextHighlightingState = typingResult.TextHighlightingState;
			this.StartAnchor = typingResult.StartAnchor;
			this.EndAnchor = typingResult.EndAnchor;
			this.TextCursor.Position = typingResult.TextCursorPosition;
		}

		/// <summary>
		/// Gets the editor for the text lines, building a new one only when there is none or the text lines were replaced.
		/// </summary>
		/// <returns>The text editor.</returns>
		private TextEditor GetTextEditor()
		{
			if ((this._textEditor is null) ||
				(false == ReferenceEquals(this._textEditor.TextLines, this.TextLines)))
				this._textEditor = new TextEditor
				{
					TextLines = this.TextLines,
				};

			return this._textEditor;
		}

		/// <inheritdoc />
		/// <remarks>Also draws the highlighting, and the text cursor while the text is being edited.</remarks>
		public override void Write(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Vector2 offset = default)
		{
			if (0 == this.TextLines.Count)
				return;

			var textOffset = coordinates + offset;

			for (var i = 0; i < this.TextLines.Count; i++)
			{
				var textLine = this.TextLines[i];

				// The highlight is drawn first so it sits under the text instead of covering it.
				if (true == this.TextHighlightingState.IsHighlighting)
				{
					var highlightResult = GetTextLineHighlight(this.StartAnchor, this.EndAnchor, i);

					if (TextLineHighlight.None != highlightResult)
					{
						var highlightRectangle = this.GetHighlightRectangle(textLine.Text, textOffset, this.StartAnchor, this.EndAnchor, highlightResult);
						drawContext.DrawingService.DrawRectangle(highlightRectangle, this.TextHighlightingState.TextHighlightColor);
					}
				}

				drawContext.WritingService.Write(this.Font, textLine.Text, textOffset, this.TextColor);
				var lineDimensions = this.GetTextDimensions(textLine.Text, includeFontHeightWhenEmpty: true);
				textOffset.Y += lineDimensions.Y;
			}

			if (true == this.TextIsBeingEdited)
				this.DrawTextEditingState(gameTime, drawContext, coordinates, offset);
		}

		/// <inheritdoc />
		/// <remarks>
		/// The highlight and cursor colors are saved, but the cursor position and highlighting are editing state, so they
		/// are not.
		/// </remarks>
		public override GraphicalTextBaseModel ToModel()
		{
			var textLineModels = this.GetTextLineModels();
			var result = new WritableTextModel
			{
				TextColor = this.TextColor,
				FontName = this.FontName,
				MaxLineCharacterCount = this.MaxLineCharacterCount,
				MaxLinesCount = this.MaxLinesCount,
				TextLines = textLineModels,
				TextHighlightColor = this.TextHighlightingState.TextHighlightColor,
				TextCursorColor = this.TextCursor.Color,
			};

			return result;
		}

		/// <summary>
		/// Draws the text editing state.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="coordinates">The coordinates.</param>
		/// <param name="offset">The offset.</param>
		private void DrawTextEditingState(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Vector2 offset = default)
		{
			var cursorText = this.TextLines[this.TextCursor.Position.Line].Text[..this.TextCursor.Position.Index];
			var cursorTextOffset = this.GetTextDimensions(cursorText, includeFontHeightWhenEmpty: true);
			var lineOffsetHeight = this.GetLineOffsetHeight(this.TextCursor.Position.Line);
			var textEditingStateOffset = offset + new Vector2
			{
				X = cursorTextOffset.X,
				Y = lineOffsetHeight + ((cursorTextOffset.Y - this.TextCursor.SubArea.Height) / 2)
			};
			this.TextCursor.Draw(gameTime, drawContext, coordinates, this.TextCursor.Color, textEditingStateOffset);
		}

		/// <summary>
		/// Gets the highlighted rectangle.
		/// </summary>
		/// <param name="textLine">The text line.</param>
		/// <param name="offset">The offset.</param>
		/// <param name="startAnchor">The start anchor.</param>
		/// <param name="endAnchor">The end anchor.</param>
		/// <param name="highlightResult">The highlight result.</param>
		/// <returns>The highlight rectangle.</returns>
		private Rectangle GetHighlightRectangle(string textLine, Vector2 offset, TextPosition startAnchor, TextPosition endAnchor, TextLineHighlight highlightResult)
		{
			Rectangle result;

			if (TextLineHighlight.StartLine == highlightResult)
			{
				var leftDimensions = this.GetTextDimensions(textLine[..startAnchor.Index]);
				var textLength = startAnchor.Line == endAnchor.Line ?
					endAnchor.Index - startAnchor.Index :
					textLine.Length - startAnchor.Index;
				var highlightedText = textLine.Substring(startAnchor.Index, textLength);
				var textDimensions = this.GetTextDimensions(highlightedText, includeFontHeightWhenEmpty: true);
				var topLeft = new Vector2
				{
					X = offset.X + leftDimensions.X,
					Y = offset.Y,
				};
				result = topLeft.ToPixelRectangle(textDimensions);
			}
			else if (TextLineHighlight.EndLine == highlightResult)
			{
				var textLength = startAnchor.Line == endAnchor.Line ?
					endAnchor.Index - startAnchor.Index :
					endAnchor.Index;
				var highlightedText = textLine[..textLength];
				var textDimensions = this.GetTextDimensions(highlightedText, includeFontHeightWhenEmpty: true);
				result = offset.ToPixelRectangle(textDimensions);
			}
			else
			{
				var textDimensions = this.GetTextDimensions(textLine, includeFontHeightWhenEmpty: true);
				result = offset.ToPixelRectangle(textDimensions);
			}

			return result;
		}

		/// <summary>
		/// Gets how much of a text line the highlight covers.
		/// </summary>
		/// <param name="startAnchor">The start of the highlight.</param>
		/// <param name="endAnchor">The end of the highlight.</param>
		/// <param name="line">The line number.</param>
		/// <returns>Whether the line holds the start of the highlight, its end, all of it in between, or none of it.</returns>
		private static TextLineHighlight GetTextLineHighlight(TextPosition startAnchor, TextPosition endAnchor, int line)
		{
			if ((startAnchor.Line <= line) &&
				(endAnchor.Line >= line))
			{
				if (line == startAnchor.Line)
					return TextLineHighlight.StartLine;
				else if (line == endAnchor.Line)
					return TextLineHighlight.EndLine;

				return TextLineHighlight.WholeLine;
			}

			return TextLineHighlight.None;
		}
	}
}
