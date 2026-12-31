using Engine.Controls.Typing.Models;
using System.Collections.Generic;

namespace Engine.Controls.Typing
{
	/// <summary>
	/// Re-flows soft-broken lines, which are lines the text wrapped onto rather than lines the user started with a new line.
	/// </summary>
	internal static class TextWrapping
	{
		/// <summary>
		/// Fills each soft-broken line that is not full from the line after it, until every soft-broken line is full or last.
		/// </summary>
		/// <remarks>
		/// A soft-broken line that fits with the line after it is merged with it, and takes over that line's break. Otherwise
		/// it pulls up just enough text to be full. Lines ended by a new line are never merged. A soft-broken line that is
		/// over the limit, such as one loaded from a model, has its extra text moved onto a new soft-broken line after it.
		/// </remarks>
		/// <param name="textLines">The text lines.</param>
		/// <param name="maxLineCharacterCount">The most characters a line can hold, or null for no limit.</param>
		internal static void RewrapSoftBreaks(List<TextLine> textLines, int? maxLineCharacterCount)
		{
			if (false == maxLineCharacterCount.HasValue)
				return;

			var maxCount = maxLineCharacterCount.Value;

			while (true)
			{
				var currentLineIndex = FindFirstSoftLineNotFull(textLines, maxCount);

				if (0 > currentLineIndex)
					return;

				var currentLine = textLines[currentLineIndex];

				if (currentLine.Text.Length > maxCount)
				{
					SplitOverLongLine(textLines, currentLineIndex, maxCount);

					continue;
				}

				if (currentLineIndex >= textLines.Count - 1)
					return;

				var nextLine = textLines[currentLineIndex + 1];

				if (currentLine.Text.Length + nextLine.Text.Length <= maxCount)
				{
					currentLine.Text += nextLine.Text;
					currentLine.IsManualBreak = nextLine.IsManualBreak;
					textLines.RemoveAt(currentLineIndex + 1);
				}
				else
				{
					var remainingCharSpace = maxCount - currentLine.Text.Length;
					currentLine.Text += nextLine.Text[..remainingCharSpace];
					nextLine.Text = nextLine.Text[remainingCharSpace..];
					currentLine.IsManualBreak = false;
				}
			}
		}

		/// <summary>
		/// Moves the text past the limit on a soft-broken line onto a new soft-broken line after it, which the next pass
		/// merges with or fills from the line after it.
		/// </summary>
		/// <param name="textLines">The text lines.</param>
		/// <param name="lineIndex">The index of the over-long line.</param>
		/// <param name="maxLineCharacterCount">The most characters a line can hold.</param>
		private static void SplitOverLongLine(List<TextLine> textLines, int lineIndex, int maxLineCharacterCount)
		{
			var line = textLines[lineIndex];
			var extraText = line.Text[maxLineCharacterCount..];
			var newTextLine = new TextLine
			{
				IsManualBreak = false,
				Text = extraText,
			};
			textLines.Insert(lineIndex + 1, newTextLine);
			line.Text = line.Text[..maxLineCharacterCount];
		}

		/// <summary>
		/// Finds the first soft-broken line whose length is not exactly the limit.
		/// </summary>
		/// <param name="textLines">The text lines.</param>
		/// <param name="maxLineCharacterCount">The most characters a line can hold.</param>
		/// <returns>The index of the line, or -1 when there is none.</returns>
		private static int FindFirstSoftLineNotFull(List<TextLine> textLines, int maxLineCharacterCount)
		{
			for (var i = 0; i < textLines.Count; i++)
				if ((false == textLines[i].IsManualBreak) &&
					(maxLineCharacterCount != textLines[i].Text.Length))
					return i;

			return -1;
		}
	}
}
