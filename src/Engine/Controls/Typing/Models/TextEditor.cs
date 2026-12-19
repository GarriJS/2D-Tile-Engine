using Engine.Controls.Models;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Engine.Controls.Typing.Models
{
	/// <summary>
	/// Represents a text editor, which applies one frame of typing to lines of text.
	/// </summary>
	/// <remarks>
	/// Each frame runs the same steps in order: move the cursor (<see cref="TextCursorMovement"/>), delete
	/// (<see cref="TextDeletion"/>), add a new line and then typed text (<see cref="TextInsertion"/>), and finally re-flow
	/// the soft-broken lines (<see cref="TextWrapping"/>). Each step works on the state the step before it returned.
	/// </remarks>
	public sealed class TextEditor
	{
		/// <summary>
		/// Gets the text lines, which the editor changes in place.
		/// </summary>
		public required List<TextLine> TextLines { get; init; }

		/// <summary>
		/// Modifies the text from the keys held and the text typed.
		/// </summary>
		/// <remarks>
		/// Text with no lines is given one empty line first, with the cursor at its start, so empty text can be typed into.
		/// </remarks>
		/// <param name="textState">The text constraints and highlighting.</param>
		/// <param name="textCursorPosition">The text cursor position.</param>
		/// <param name="freshKeys">The fresh keys.</param>
		/// <param name="pressedKeys">The pressed keys.</param>
		/// <param name="typedText">The text typed since the frame before, which is inserted at the cursor.</param>
		/// <returns>The text edit state.</returns>
		public TextEditState ModifyTextLines(TextConstraints textState, TextPosition textCursorPosition, IReadOnlyList<Keys> freshKeys, IReadOnlyList<ElapsedTimeExtender<Keys>> pressedKeys, string typedText = "")
		{
			if (0 == this.TextLines.Count)
			{
				var emptyLine = new TextLine
				{
					IsManualBreak = true,
					Text = string.Empty,
				};
				this.TextLines.Add(emptyLine);
				textCursorPosition = default;
			}

			var textEditState = new TextEditState
			{
				MaxLineCharacterCount = textState.MaxLineCharacterCount,
				MaxLinesCount = textState.MaxLinesCount,
				TextCursorPosition = textCursorPosition,
				StartAnchor = default,
				EndAnchor = default,
				TextHighlightingState = textState.TextHighlightingState
			};
			var movementResult = TextCursorMovement.Apply(this.TextLines, textEditState, freshKeys, pressedKeys);
			var deleteResult = TextDeletion.Apply(this.TextLines, movementResult, freshKeys, pressedKeys);
			var newLineResult = TextInsertion.ApplyNewLine(this.TextLines, deleteResult, freshKeys, pressedKeys);
			var result = TextInsertion.ApplyNewText(this.TextLines, newLineResult, typedText);
			TextWrapping.RewrapSoftBreaks(this.TextLines, result.MaxLineCharacterCount);

			return result;
		}
	}
}
