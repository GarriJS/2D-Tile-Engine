namespace Common.UserInterface.Layout
{
	/// <summary>
	/// Spacing on the four sides of a node, used for both margin and padding.
	/// </summary>
	public readonly record struct UiEdges(float Left, float Top, float Right, float Bottom)
	{
		/// <summary>
		/// Gets the total of the left and right edges.
		/// </summary>
		internal float Horizontal => this.Left + this.Right;

		/// <summary>
		/// Gets the total of the top and bottom edges.
		/// </summary>
		internal float Vertical => this.Top + this.Bottom;

		/// <summary>
		/// Creates edges with the same value on every side.
		/// </summary>
		public static UiEdges All(float value) => new(value, value, value, value);
	}
}
