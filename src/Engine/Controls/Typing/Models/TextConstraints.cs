namespace Engine.Controls.Typing.Models
{
	/// <summary>
	/// Represents text constraints.
	/// </summary>
	public readonly struct TextConstraints
	{
		/// <summary>
		/// Gets or sets the max line character count.
		/// </summary>
		public readonly required int? MaxLineCharacterCount { get; init; }

		/// <summary>
		/// Gets or sets the max line count.
		/// </summary>
		public readonly required int? MaxLinesCount { get; init; }

		/// <summary>
		/// Gets or sets the text highlighting state.
		/// </summary>
		public readonly required TextHighlightingState TextHighlightingState { get; init; }
	}
}
