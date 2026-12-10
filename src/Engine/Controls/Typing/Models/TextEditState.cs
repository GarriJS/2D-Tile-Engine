namespace Engine.Controls.Typing.Models
{
	/// <summary>
	/// Represents a text edit state.
	/// </summary>
	public readonly struct TextEditState
	{
		/// <summary>
		/// Gets the max line character count.
		/// </summary>
		public readonly required int? MaxLineCharacterCount { get; init; }

		/// <summary>
		/// Gets the max line count.
		/// </summary>
		public readonly required int? MaxLinesCount { get; init; }

		/// <summary>
		/// Gets the text cursor position.
		/// </summary>
		public readonly required TextPosition TextCursorPosition { get; init; }

		/// <summary>
		/// Gets the start anchor.
		/// </summary>
		public readonly required TextPosition StartAnchor { get; init; }

		/// <summary>
		/// Gets the end anchor.
		/// </summary>
		public readonly required TextPosition EndAnchor { get; init; }

		/// <summary>
		/// Gets the text highlighting state.
		/// </summary>
		public readonly required TextHighlightingState TextHighlightingState { get; init; }
	}
}
