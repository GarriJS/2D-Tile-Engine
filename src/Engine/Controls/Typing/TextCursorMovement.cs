using Engine.Controls.Models;
using Engine.Controls.Typing.Models;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Engine.Controls.Typing
{
	/// <summary>
	/// Moves the text cursor with the arrow keys, and starts or stops highlighting with shift.
	/// </summary>
	internal static class TextCursorMovement
	{
		/// <summary>
		/// Moves the cursor one step for the arrow key held, if any. Opposing arrows held together cancel out.
		/// </summary>
		/// <remarks>
		/// The start and end anchors describe the highlight as it was before this frame's movement, which is what the
		/// later steps of the frame delete or replace.
		/// </remarks>
		/// <param name="textLines">The text lines.</param>
		/// <param name="textEditState">The text edit state.</param>
		/// <param name="freshKeys">The fresh keys.</param>
		/// <param name="pressedKeys">The pressed keys.</param>
		/// <returns>The text edit state.</returns>
		internal static TextEditState Apply(List<TextLine> textLines, TextEditState textEditState, IReadOnlyList<Keys> freshKeys, IReadOnlyList<ElapsedTimeExtender<Keys>> pressedKeys)
		{
			var leftActive = KeyboardHelper.KeyIsActive(Keys.Left, freshKeys, pressedKeys);
			var rightActive = KeyboardHelper.KeyIsActive(Keys.Right, freshKeys, pressedKeys);
			var upActive = KeyboardHelper.KeyIsActive(Keys.Up, freshKeys, pressedKeys);
			var downActive = KeyboardHelper.KeyIsActive(Keys.Down, freshKeys, pressedKeys);
			var (startAnchor, endAnchor) = KeyboardHelper.GetAnchors(textEditState.TextCursorPosition, textEditState.TextHighlightingState.TextAnchor);

			if ((false == leftActive) &&
				(false == rightActive) &&
				(false == upActive) &&
				(false == downActive))
			{
				var noMovementResult = textEditState with
				{
					StartAnchor = startAnchor,
					EndAnchor = endAnchor,
				};

				return noMovementResult;
			}

			var textCursorPosition = textEditState.TextCursorPosition;
			var highlightKeyActive = KeyboardHelper.AnyKeyIsActive(KeyboardHelper.SHIFT_KEYS, freshKeys, pressedKeys, ignoreTime: true);
			var highlightTextAnchor = textEditState.TextHighlightingState.TextAnchor;

			// Shift starts a highlight where the cursor was, or keeps the one already started. Moving without it ends the highlight.
			if (true == highlightKeyActive)
				highlightTextAnchor ??= textCursorPosition;
			else
				highlightTextAnchor = null;

			if ((true == leftActive) &&
				(false == rightActive))
				textCursorPosition = MoveLeft(textLines, textCursorPosition);
			else if ((true == rightActive) &&
					 (false == leftActive))
				textCursorPosition = MoveRight(textLines, textCursorPosition);
			else if ((true == upActive) &&
					 (false == downActive))
				textCursorPosition = MoveUp(textLines, textCursorPosition);
			else if ((true == downActive) &&
					 (false == upActive))
				textCursorPosition = MoveDown(textLines, textCursorPosition);

			var textHighlightingState = textEditState.TextHighlightingState with
			{
				TextAnchor = highlightTextAnchor,
			};
			var result = textEditState with
			{
				TextCursorPosition = textCursorPosition,
				StartAnchor = startAnchor,
				EndAnchor = endAnchor,
				TextHighlightingState = textHighlightingState,
			};

			return result;
		}

		/// <summary>
		/// Moves the position one character left, onto the end of the line above from the start of a line.
		/// </summary>
		/// <param name="textLines">The text lines.</param>
		/// <param name="position">The position.</param>
		/// <returns>The moved position.</returns>
		private static TextPosition MoveLeft(List<TextLine> textLines, TextPosition position)
		{
			if (0 != position.Index)
				position.Index--;
			else if (0 != position.Line)
			{
				position.Line--;
				position.Index = textLines[position.Line].Text.Length;
			}

			return position;
		}

		/// <summary>
		/// Moves the position one character right, onto the start of the line below from the end of a line.
		/// </summary>
		/// <param name="textLines">The text lines.</param>
		/// <param name="position">The position.</param>
		/// <returns>The moved position.</returns>
		private static TextPosition MoveRight(List<TextLine> textLines, TextPosition position)
		{
			var lineLength = textLines[position.Line].Text.Length;

			if (position.Index < lineLength)
				position.Index++;
			else if ((position.Index == lineLength) &&
					 (position.Line < textLines.Count - 1))
			{
				position.Line++;
				position.Index = 0;
			}

			return position;
		}

		/// <summary>
		/// Moves the position one line up, keeping its index unless the line above is shorter.
		/// </summary>
		/// <param name="textLines">The text lines.</param>
		/// <param name="position">The position.</param>
		/// <returns>The moved position.</returns>
		private static TextPosition MoveUp(List<TextLine> textLines, TextPosition position)
		{
			if (0 != position.Line)
				position.Line--;

			var result = ClampToLine(textLines, position);

			return result;
		}

		/// <summary>
		/// Moves the position one line down, keeping its index unless the line below is shorter.
		/// </summary>
		/// <param name="textLines">The text lines.</param>
		/// <param name="position">The position.</param>
		/// <returns>The moved position.</returns>
		private static TextPosition MoveDown(List<TextLine> textLines, TextPosition position)
		{
			if (position.Line < textLines.Count - 1)
				position.Line++;

			var result = ClampToLine(textLines, position);

			return result;
		}

		/// <summary>
		/// Moves the position back to the end of its line if it is past it.
		/// </summary>
		/// <param name="textLines">The text lines.</param>
		/// <param name="position">The position.</param>
		/// <returns>The clamped position.</returns>
		private static TextPosition ClampToLine(List<TextLine> textLines, TextPosition position)
		{
			var lineLength = textLines[position.Line].Text.Length;

			if (position.Index > lineLength)
				position.Index = lineLength;

			return position;
		}
	}
}
