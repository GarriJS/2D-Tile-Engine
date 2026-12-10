namespace Common.UserInterface.Layout
{
	/// <summary>
	/// Spacing on the four sides of a node, used for both margin and padding.
	/// </summary>
	public readonly record struct UiEdges(float Left, float Top, float Right, float Bottom)
	{
		internal float Horizontal => this.Left + this.Right;

		internal float Vertical => this.Top + this.Bottom;

		/// <summary>
		/// Creates edges with the same value on every side.
		/// </summary>
		public static UiEdges All(float value) => new(value, value, value, value);
	}
}
