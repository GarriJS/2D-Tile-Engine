using Engine.Controls.Models;
using Engine.Controls.Typing.Models;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Engine.Controls.Typing
{
	/// <summary>
	/// Inserts typed text and new lines, pushing what no longer fits on a line onto the lines after it.
	/// </summary>
	internal static class TextInsertion
	{
		/// <summary>
		/// Splits the line at the cursor for the new line key held, if any, replacing any highlighted text first.
		/// </summary>
		/// <remarks>
		/// With a line limit, a new line is only added while there are fewer lines than the limit, or when a line after the
		/// cursor's line is empty. In that case the lines in between shift down and the first empty line is used up, so the
		/// text stays within the limit.
		/// </remarks>
		/// <param name="textLines">The text lines.</param>
		/// <param name="textEditState">The text edit state.</param>
		/// <param name="freshKeys">The fresh keys.</param>
		/// <param name="pressedKeys">The pressed keys.</param>
		/// <returns>The text edit state.</returns>
		internal static TextEditState ApplyNewLine(List<TextLine> textLines, TextEditState textEditState, IReadOnlyList<Keys> freshKeys, IReadOnlyList<ElapsedTimeExtender<Keys>> pressedKeys)
		{
			var newLineActive = KeyboardHelper.AnyKeyIsActive(KeyboardHelper.NEW_LINE_KEYS, freshKeys, pressedKeys);

			if (false == newLineActive)
				return textEditState;

			var textCursorPosition = textEditState.TextCursorPosition;
			var highlightTextAnchor = textEditState.TextHighlightingState.TextAnchor;

			if (true == textEditState.TextHighlightingState.IsHighlighting)
			{
				TextDeletion.RemoveHighlightedText(textLines, textEditState.StartAnchor, textEditState.EndAnchor);
				highlightTextAnchor = null;
				textCursorPosition = textEditState.StartAnchor;
			}

			if ((false == textEditState.MaxLinesCount.HasValue) ||
				(textLines.Count < textEditState.MaxLinesCount) ||
				(true == HasEmptyLineAfter(textLines, textCursorPosition.Line)))
			{
				var line = textLines[textCursorPosition.Line];
				var existingRight = line.Text[textCursorPosition.Index..];
				line.Text = line.Text[..textCursorPosition.Index];
				line.IsManualBreak = true;
				var newTextLine = new TextLine
				{
					IsManualBreak = true,
					Text = existingRight
				};
				textLines.Insert(textCursorPosition.Line + 1, newTextLine);
				textCursorPosition.Line++;
				textCursorPosition.Index = 0;

				// The new line is only allowed over the limit because a later empty line can take its place.
				if (textLines.Count > textEditState.MaxLinesCount)
					RemoveFirstEmptyLineAfter(textLines, textCursorPosition.Line);
			}

			var textHighlightingState = textEditState.TextHighlightingState with
			{
				TextAnchor = highlightTextAnchor,
			};
			var result = textEditState with
			{
				TextCursorPosition = textCursorPosition,
				TextHighlightingState = textHighlightingState,
			};

			return result;
		}

		/// <summary>
		/// Inserts the text typed, if any, at the cursor, replacing any highlighted text first. Tabs are typed as spaces.
		/// </summary>
		/// <param name="textLines">The text lines.</param>
		/// <param name="textEditState">The text edit state.</param>
		/// <param name="typedText">The text typed since the frame before.</param>
		/// <returns>The text edit state.</returns>
		internal static TextEditState ApplyNewText(List<TextLine> textLines, TextEditState textEditState, string typedText)
		{
			if (true == string.IsNullOrEmpty(typedText))
				return textEditState;

			var textFromKeys = KeyboardHelper.FormatForDrawString(typedText);

			var textCursorPosition = textEditState.TextCursorPosition;
			var highlightTextAnchor = textEditState.TextHighlightingState.TextAnchor;

			if (true == textEditState.TextHighlightingState.IsHighlighting)
			{
				TextDeletion.RemoveHighlightedText(textLines, textEditState.StartAnchor, textEditState.EndAnchor);
				highlightTextAnchor = null;
				textCursorPosition = textEditState.StartAnchor;
			}

			textCursorPosition = AddTextToLine(textLines, textEditState, textCursorPosition, textFromKeys, replaceEndingWhitespace: true);
			var textHighlightingState = textEditState.TextHighlightingState with
			{
				TextAnchor = highlightTextAnchor,
			};
			var result = textEditState with
			{
				TextCursorPosition = textCursorPosition,
				TextHighlightingState = textHighlightingState,
			};

			return result;
		}

		/// <summary>
		/// Inserts the text at the position. With a line limit, what no longer fits is pushed onto the start of the next line,
		/// and the text is refused when no allowed line has room.
		/// </summary>
		/// <param name="textLines">The text lines.</param>
		/// <param name="textEditState">The text edit state.</param>
		/// <param name="textCursorPosition">The position to insert at.</param>
		/// <param name="newText">The text to insert.</param>
		/// <param name="replaceEndingWhitespace">A value indicating whether the text may type over whitespace after the cursor at the end of a full line instead of pushing text on.</param>
		/// <returns>The cursor position after the inserted text.</returns>
		internal static TextPosition AddTextToLine(List<TextLine> textLines, TextEditState textEditState, TextPosition textCursorPosition, string newText, bool replaceEndingWhitespace)
		{
			var line = textLines[textCursorPosition.Line];
			var existingLeft = line.Text[..textCursorPosition.Index];
			var existingRight = line.Text[textCursorPosition.Index..];

			if (false == textEditState.MaxLineCharacterCount.HasValue)
			{
				line.Text = existingLeft + newText + existingRight;
				var freeSpaceResult = new TextPosition
				{
					Index = existingLeft.Length + newText.Length,
					Line = textCursorPosition.Line
				};

				return freeSpaceResult;
			}

			var maxLineCharacterCount = textEditState.MaxLineCharacterCount.Value;

			if ((true == textEditState.MaxLinesCount.HasValue) &&
				(false == CharacterSpaceIsLeftForNewText(textLines, textCursorPosition, maxLineCharacterCount, textEditState.MaxLinesCount.Value)))
				return textCursorPosition;

			var remainingCharSpace = maxLineCharacterCount - line.Text.Length;

			if (remainingCharSpace < 0)
				remainingCharSpace = 0;

			if (newText.Length <= remainingCharSpace)
			{
				line.Text = existingLeft + newText + existingRight;
				var roomLeftResult = new TextPosition
				{
					Index = textCursorPosition.Index + newText.Length,
					Line = textCursorPosition.Line
				};

				return roomLeftResult;
			}

			if ((true == replaceEndingWhitespace) &&
				(false == string.IsNullOrWhiteSpace(newText)))
			{
				// Only the whitespace after the cursor can be typed over; text typed after the whitespace would be cut off.
				var lineEndWhiteSpaceCount = existingRight.Length - existingRight.TrimEnd().Length;

				if (newText.Length <= lineEndWhiteSpaceCount)
				{
					var combinedText = existingLeft + newText + existingRight;
					line.Text = combinedText[..maxLineCharacterCount];
					var whiteSpaceResult = new TextPosition
					{
						Index = textCursorPosition.Index + newText.Length,
						Line = textCursorPosition.Line
					};

					return whiteSpaceResult;
				}
			}

			var overflowingText = existingLeft + newText + existingRight;
			var carryText = overflowingText[maxLineCharacterCount..];
			AddTextToLineStart(textLines, maxLineCharacterCount, textCursorPosition.Line + 1, carryText);
			line.Text = overflowingText[..maxLineCharacterCount];

			if (textCursorPosition.Index == maxLineCharacterCount)
			{
				var lineEndResult = new TextPosition
				{
					Index = carryText.Length,
					Line = textCursorPosition.Line + 1
				};

				return lineEndResult;
			}

			var sameLineResult = new TextPosition
			{
				Index = textCursorPosition.Index + newText.Length,
				Line = textCursorPosition.Line
			};

			return sameLineResult;
		}

		/// <summary>
		/// Inserts the text pushed off the line before at the start of the line, and pushes what no longer fits onto the next.
		/// </summary>
		/// <remarks>
		/// Pushed text stays in its paragraph. When the line it is pushed off ends with a manual break, or is the last line, a new
		/// line is added for it. The new line takes over the manual break, and the line before becomes soft-broken.
		/// </remarks>
		/// <param name="textLines">The text lines.</param>
		/// <param name="maxLineCharacterCount">The most characters a line can hold.</param>
		/// <param name="lineNumber">The line to insert at.</param>
		/// <param name="newText">The text to insert.</param>
		private static void AddTextToLineStart(List<TextLine> textLines, int maxLineCharacterCount, int lineNumber, string newText)
		{
			var lineBefore = textLines[lineNumber - 1];

			if ((true == lineBefore.IsManualBreak) ||
				(textLines.Count - 1 < lineNumber))
			{
				var emptyTextLine = new TextLine
				{
					IsManualBreak = lineBefore.IsManualBreak,
					Text = string.Empty
				};
				textLines.Insert(lineNumber, emptyTextLine);
				lineBefore.IsManualBreak = false;
			}

			var line = textLines[lineNumber];
			var combinedText = newText + line.Text;

			if (combinedText.Length <= maxLineCharacterCount)
			{
				line.Text = combinedText;

				return;
			}

			var carryText = combinedText[maxLineCharacterCount..];
			AddTextToLineStart(textLines, maxLineCharacterCount, lineNumber + 1, carryText);
			line.Text = combinedText[..maxLineCharacterCount];
		}

		/// <summary>
		/// Determines if there is room for more text from the position on: fewer lines than the limit, or a line from the
		/// position on that is not full.
		/// </summary>
		/// <param name="textLines">The text lines.</param>
		/// <param name="textPosition">The text position.</param>
		/// <param name="maxLineCharacterCount">The most characters a line can hold.</param>
		/// <param name="maxLinesCount">The most lines allowed.</param>
		/// <returns>A value indicating whether there is room for more text.</returns>
		private static bool CharacterSpaceIsLeftForNewText(List<TextLine> textLines, TextPosition textPosition, int maxLineCharacterCount, int maxLinesCount)
		{
			if (textLines.Count < maxLinesCount)
				return true;

			for (var i = textPosition.Line; i < textLines.Count; i++)
				if (textLines[i].Text.Length < maxLineCharacterCount)
					return true;

			return false;
		}

		/// <summary>
		/// Removes the first empty line after the given one, if there is one.
		/// </summary>
		/// <param name="textLines">The text lines.</param>
		/// <param name="lineNumber">The line to look after.</param>
		private static void RemoveFirstEmptyLineAfter(List<TextLine> textLines, int lineNumber)
		{
			for (var i = lineNumber + 1; i < textLines.Count; i++)
			{
				if (false == string.IsNullOrEmpty(textLines[i].Text))
					continue;

				textLines.RemoveAt(i);

				return;
			}
		}

		/// <summary>
		/// Determines if any line after the given one is empty.
		/// </summary>
		/// <param name="textLines">The text lines.</param>
		/// <param name="lineNumber">The line to look after.</param>
		/// <returns>A value indicating whether a later line is empty.</returns>
		private static bool HasEmptyLineAfter(List<TextLine> textLines, int lineNumber)
		{
			for (var i = lineNumber + 1; i < textLines.Count; i++)
				if (true == string.IsNullOrEmpty(textLines[i].Text))
					return true;

			return false;
		}
	}
}
