using Common.UserInterface.Nodes;
using Engine.Controls.Models;
using Engine.Controls.Typing.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace Common.UserInterface.Models
{
	/// <summary>
	/// Applies typing to a text input node.
	/// </summary>
	public sealed class UiTextInputState
	{
		private TextHighlightingState _highlighting = new()
		{
			TextAnchor = null,
			TextHighlightColor = Color.White
		};

		/// <summary>
		/// Applies the keys and typed text to the node's text and moves its caret.
		/// </summary>
		/// <param name="node">The node.</param>
		/// <param name="freshKeys">The keys pressed this frame.</param>
		/// <param name="pressedKeys">The keys being held.</param>
		/// <param name="typedText">The text typed since the frame before, which is inserted at the caret.</param>
		public void Apply(UiTextInputNode node, IReadOnlyList<Keys> freshKeys, IReadOnlyList<ElapsedTimeExtender<Keys>> pressedKeys, string typedText = "")
		{
			var lines = new List<TextLine>
			{
				new() { IsManualBreak = true, Text = node.Text ?? string.Empty }
			};
			var constraints = new TextConstraints
			{
				MaxLineCharacterCount = node.MaxCharacters > 0 ? node.MaxCharacters : null,
				MaxLinesCount = 1,
				TextHighlightingState = this._highlighting
			};
			var cursorIndex = Math.Clamp(node.CaretIndex, 0, lines[0].Text.Length);
			var cursor = new TextPosition
			{
				Line = 0,
				Index = cursorIndex
			};
			var editor = new TextEditor { TextLines = lines };
			var result = editor.ModifyTextLines(constraints, cursor, freshKeys, pressedKeys, typedText);
			this._highlighting = result.TextHighlightingState;
			node.Text = lines[0].Text;
			node.CaretIndex = Math.Clamp(result.TextCursorPosition.Index, 0, node.Text.Length);
		}
	}
}
