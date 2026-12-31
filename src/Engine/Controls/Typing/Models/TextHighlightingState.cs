using Microsoft.Xna.Framework;

namespace Engine.Controls.Typing.Models
{
	/// <summary>
	/// Represents whether text is highlighted and how. The anchor is where the highlight started; it runs from there to the
	/// cursor, so no anchor means nothing is highlighted.
	/// </summary>
	public readonly struct TextHighlightingState
	{
		/// <summary>
		/// Gets a value indicating whether the text highlighting state is highlighting text.
		/// </summary>
		public readonly bool IsHighlighting { get => this.TextAnchor is not null; }

		/// <summary>
		/// Gets or sets the text anchor.
		/// </summary>
		public readonly required TextPosition? TextAnchor { get; init; }

		/// <summary>
		/// Gets or sets the text highlighting color.
		/// </summary>
		public readonly required Color TextHighlightColor { get; init; }
	}
}
