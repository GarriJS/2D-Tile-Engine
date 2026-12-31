using Engine.Controls.Models;
using Engine.Controls.Typing.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace EngineTests.Controls.Typing
{
	/// <summary>
	/// Represents helpers shared by the typing tests.
	/// </summary>
	public static class TypingTestHelpers
	{
		/// <summary>
		/// Creates keys that were pressed this frame, which are also held down.
		/// </summary>
		/// <param name="keys">The keys.</param>
		/// <returns>The fresh keys and the pressed keys.</returns>
		public static (List<Keys> Fresh, List<ElapsedTimeExtender<Keys>> Pressed) Tap(params Keys[] keys)
		{
			var fresh = keys.ToList();
			var pressed = keys.Select(e => new ElapsedTimeExtender<Keys> { ElapsedTime = 0, PriorElapsedTime = 0, Subject = e })
							  .ToList();

			return (fresh, pressed);
		}

		/// <summary>
		/// The length of a frame at 60 frames a second, rounded down, in milliseconds.
		/// </summary>
		public static double FrameMilliseconds { get; } = 16;

		/// <summary>
		/// Creates keys that have been held down for a while, and were not pressed this frame. The frame before was one
		/// <see cref="FrameMilliseconds"/> earlier.
		/// </summary>
		/// <param name="elapsedMilliseconds">How long the keys have been held.</param>
		/// <param name="keys">The keys.</param>
		/// <returns>The fresh keys and the pressed keys.</returns>
		public static (List<Keys> Fresh, List<ElapsedTimeExtender<Keys>> Pressed) Hold(double elapsedMilliseconds, params Keys[] keys)
		{
			var priorElapsedMilliseconds = Math.Max(0, elapsedMilliseconds - FrameMilliseconds);
			var result = HoldBetween(priorElapsedMilliseconds, elapsedMilliseconds, keys);

			return result;
		}

		/// <summary>
		/// Creates keys that have been held down for a while, and were not pressed this frame.
		/// </summary>
		/// <param name="priorElapsedMilliseconds">How long the keys had been held by the frame before.</param>
		/// <param name="elapsedMilliseconds">How long the keys have been held.</param>
		/// <param name="keys">The keys.</param>
		/// <returns>The fresh keys and the pressed keys.</returns>
		public static (List<Keys> Fresh, List<ElapsedTimeExtender<Keys>> Pressed) HoldBetween(double priorElapsedMilliseconds, double elapsedMilliseconds, params Keys[] keys)
		{
			var pressed = keys.Select(e => new ElapsedTimeExtender<Keys> { ElapsedTime = elapsedMilliseconds, PriorElapsedTime = priorElapsedMilliseconds, Subject = e })
							  .ToList();

			return ([], pressed);
		}

		/// <summary>
		/// Creates a text position.
		/// </summary>
		/// <param name="line">The line.</param>
		/// <param name="index">The index in the line.</param>
		/// <returns>The text position.</returns>
		public static TextPosition At(int line, int index)
		{
			var result = new TextPosition
			{
				Line = line,
				Index = index,
			};

			return result;
		}

		/// <summary>
		/// Creates a text editor whose lines are all manual breaks.
		/// </summary>
		/// <param name="lines">The text of each line.</param>
		/// <returns>The text editor.</returns>
		public static TextEditor CreateEditor(params string[] lines)
		{
			var textLines = lines.Select(e => new TextLine { IsManualBreak = true, Text = e })
								 .ToList();
			var result = new TextEditor { TextLines = textLines };

			return result;
		}

		/// <summary>
		/// Creates text constraints.
		/// </summary>
		/// <param name="maxLineCharacterCount">The maximum characters in a line, if limited.</param>
		/// <param name="maxLinesCount">The maximum lines, if limited.</param>
		/// <param name="anchor">The highlight anchor, if highlighting.</param>
		/// <returns>The text constraints.</returns>
		public static TextConstraints CreateConstraints(int? maxLineCharacterCount = null, int? maxLinesCount = null, TextPosition? anchor = null)
		{
			var highlightingState = new TextHighlightingState
			{
				TextAnchor = anchor,
				TextHighlightColor = Color.Yellow,
			};
			var result = new TextConstraints
			{
				MaxLineCharacterCount = maxLineCharacterCount,
				MaxLinesCount = maxLinesCount,
				TextHighlightingState = highlightingState,
			};

			return result;
		}

		/// <summary>
		/// Gets the text of every line in the editor.
		/// </summary>
		/// <param name="editor">The text editor.</param>
		/// <returns>The line texts.</returns>
		public static string[] GetTexts(TextEditor editor)
		{
			var result = editor.TextLines.Select(e => e.Text)
										 .ToArray();

			return result;
		}

		/// <summary>
		/// Gets whether each line in the editor ends in a manual break.
		/// </summary>
		/// <param name="editor">The text editor.</param>
		/// <returns>A value for each line indicating whether it ends in a manual break.</returns>
		public static bool[] GetBreaks(TextEditor editor)
		{
			var result = editor.TextLines.Select(e => e.IsManualBreak)
										 .ToArray();

			return result;
		}
	}
}
