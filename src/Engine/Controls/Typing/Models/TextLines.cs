namespace Engine.Controls.Typing.Models
{
	/// <summary>
	/// Represents a text line.
	/// </summary>
	public sealed class TextLine
	{
		/// <summary>
		/// Gets or sets a value indicating if this text line is a manual break.
		/// </summary>
		public required bool IsManualBreak { get; set; }

		/// <summary>
		/// Gets or sets the text.
		/// </summary>
		public required string Text { get; set; }
	}
}
