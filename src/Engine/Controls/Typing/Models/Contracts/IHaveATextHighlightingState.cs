namespace Engine.Controls.Typing.Models.Contracts
{
	/// <summary>
	/// Represents text whose highlighting can be read and changed from outside, such as by the code that draws or edits it.
	/// </summary>
	public interface IHaveATextHighlightingState
	{
		/// <summary>
		/// Gets or sets the text highlighting state: whether text is highlighted, from where, and in what color.
		/// </summary>
		public TextHighlightingState TextHighlightingState { get; set; }
	}
}
