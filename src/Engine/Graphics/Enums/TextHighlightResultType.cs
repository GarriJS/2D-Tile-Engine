namespace Engine.Graphics.Enums
{
	/// <summary>
	/// Represents how much of a line of writable text is highlighted.
	/// </summary>
	internal enum TextHighlightResultType
	{
		/// <summary>
		/// None of the line is highlighted.
		/// </summary>
		None = 0,

		/// <summary>
		/// The highlighting starts on the line.
		/// </summary>
		StartLine = 1,

		/// <summary>
		/// The highlighting ends on the line, having started on an earlier line.
		/// </summary>
		EndLine = 2,

		/// <summary>
		/// The whole line is highlighted, as the highlighting starts before it and ends after it.
		/// </summary>
		WholeLine = 3
	}
}
