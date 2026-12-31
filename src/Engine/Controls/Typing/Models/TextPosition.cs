namespace Engine.Controls.Typing.Models
{
	/// <summary>
	/// Represents a place in lines of text: the line, and the index of the character it sits before.
	/// </summary>
	public struct TextPosition
	{
		/// <summary>
		/// Gets or sets the index.
		/// </summary>
		public required int Index { get; set; }

		/// <summary>
		/// Gets or sets the line.
		/// </summary>
		public required int Line { get; set; }
	}
}
