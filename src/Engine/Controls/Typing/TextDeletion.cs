using Engine.Controls.Models;
using Engine.Controls.Typing.Models;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Engine.Controls.Typing
{
	/// <summary>
	/// Deletes text with backspace and delete, and removes highlighted text.
	/// </summary>
	internal static class TextDeletion
	{
		/// <summary>
		/// Deletes for the backspace or delete key held, if any. With text highlighted, either key deletes the highlight.
		/// </summary>
		/// <param name="textLines">The text lines.</param>
		/// <param name="textEditState">The text edit state.</param>
		/// <param name="freshKeys">The fresh keys.</param>
		/// <param name="pressedKeys">The pressed keys.</param>
		/// <returns>The text edit state.</returns>
		internal static TextEditState Apply(List<TextLine> textLines, TextEditState textEditState, IReadOnlyList<Keys> freshKeys, IReadOnlyList<ElapsedTimeExtender<Keys>> pressedKeys)
		{
			var backspaceActive = KeyboardHelper.KeyIsActive(Keys.Back, freshKeys, pressedKeys);
			var deleteActive = KeyboardHelper.KeyIsActive(Keys.Delete, freshKeys, pressedKeys);

			if ((false == backspaceActive) &&
				(false == deleteActive))
				return textEditState;

			var textCursorPosition = textEditState.TextCursorPosition;
			var highlightTextAnchor = textEditState.TextHighlightingState.TextAnchor;

			if (true == textEditState.TextHighlightingState.IsHighlighting)
			{
				RemoveHighlightedText(textLines, textEditState.StartAnchor, textEditState.EndAnchor);
				highlightTextAnchor = null;
				textCursorPosition = textEditState.StartAnchor;
			}
			else if (true == backspaceActive)
				textCursorPosition = DeleteBackward(textLines, textEditState, textCursorPosition);
			else
				DeleteForward(textLines, textCursorPosition);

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
		/// Removes the text between the anchors, joining the lines they are on.
		/// </summary>
		/// <remarks>
		/// The joined line ends the way the line of the end anchor ended, as that is where its text now ends. It can be over the
		/// character limit, which the rewrap after the edit fixes.
		/// </remarks>
		/// <param name="textLines">The text lines.</param>
		/// <param name="startAnchor">The start anchor.</param>
		/// <param name="endAnchor">The end anchor.</param>
		internal static void RemoveHighlightedText(List<TextLine> textLines, TextPosition startAnchor, TextPosition endAnchor)
		{
			if (startAnchor.Line == endAnchor.Line)
			{
				var lineText = textLines[startAnchor.Line].Text;
				textLines[startAnchor.Line].Text = lineText[..startAnchor.Index] + lineText[endAnchor.Index..];

				return;
			}

			var prefix = textLines[startAnchor.Line].Text[..startAnchor.Index];
			var suffix = textLines[endAnchor.Line].Text[endAnchor.Index..];
			textLines[startAnchor.Line].Text = prefix + suffix;
			textLines[startAnchor.Line].IsManualBreak = textLines[endAnchor.Line].IsManualBreak;
			textLines.RemoveRange(startAnchor.Line + 1, endAnchor.Line - startAnchor.Line);
		}

		/// <summary>
		/// Deletes the character before the position, or joins its line onto the line above when it is at the start of a line.
		/// </summary>
		/// <remarks>
		/// At the start of a line, what is deleted depends on how the line above ends. A manual break is removed, so the lines
		/// join and what no longer fits wraps onto the next line. A soft break is not a character, so the last character of the
		/// line above is deleted instead. Either way the joined line keeps the break of the line that was joined onto it.
		/// </remarks>
		/// <param name="textLines">The text lines.</param>
		/// <param name="textEditState">The text edit state.</param>
		/// <param name="position">The cursor position.</param>
		/// <returns>The cursor position after deleting.</returns>
		private static TextPosition DeleteBackward(List<TextLine> textLines, TextEditState textEditState, TextPosition position)
		{
			if (0 != position.Index)
			{
				textLines[position.Line].Text = textLines[position.Line].Text.Remove(position.Index - 1, 1);
				position.Index--;

				return position;
			}

			if (0 == position.Line)
				return position;

			var line = textLines[position.Line];
			var lineText = line.Text;
			var lineAbove = textLines[position.Line - 1];

			if ((false == lineAbove.IsManualBreak) &&
				(0 < lineAbove.Text.Length))
				lineAbove.Text = lineAbove.Text[..^1];

			lineAbove.IsManualBreak = line.IsManualBreak;
			textLines.RemoveAt(position.Line);
			position.Line--;
			position.Index = lineAbove.Text.Length;

			// The cursor stays where the lines join, so the position the insertion would move it to is not used.
			_ = TextInsertion.AddTextToLine(textLines, textEditState, position, lineText, replaceEndingWhitespace: true);

			return position;
		}

		/// <summary>
		/// Deletes the character at the position, or joins the next line onto this one when it is at the end of a line.
		/// </summary>
		/// <remarks>
		/// At the end of a line, what is deleted depends on how the line ends. A manual break is removed, so the lines join. A
		/// soft break is not a character, so the first character of the next line is deleted instead. Either way the joined line
		/// takes the break of the line joined onto it, and the rewrap after the edit moves what no longer fits onto the next line.
		/// </remarks>
		/// <param name="textLines">The text lines.</param>
		/// <param name="position">The cursor position.</param>
		private static void DeleteForward(List<TextLine> textLines, TextPosition position)
		{
			var line = textLines[position.Line];

			if (position.Index != line.Text.Length)
			{
				line.Text = line.Text.Remove(position.Index, 1);

				return;
			}

			if (position.Line == textLines.Count - 1)
				return;

			var lineBelow = textLines[position.Line + 1];
			var lineBelowText = lineBelow.Text;

			if ((false == line.IsManualBreak) &&
				(0 < lineBelowText.Length))
				lineBelowText = lineBelowText[1..];

			line.Text += lineBelowText;
			line.IsManualBreak = lineBelow.IsManualBreak;
			textLines.RemoveAt(position.Line + 1);
		}
	}
}
