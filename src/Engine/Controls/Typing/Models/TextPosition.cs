namespace Engine.Controls.Typing.Models
{
	/// <summary>
	/// Represents a text position.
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
