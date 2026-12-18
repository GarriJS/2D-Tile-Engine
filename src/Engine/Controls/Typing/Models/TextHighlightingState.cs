using Microsoft.Xna.Framework;

namespace Engine.Controls.Typing.Models
{
	/// <summary>
	/// Represents a text highlighting state.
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
