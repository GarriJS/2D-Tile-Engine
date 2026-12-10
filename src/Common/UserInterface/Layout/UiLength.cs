using Common.UserInterface.Enums;

namespace Common.UserInterface.Layout
{
	/// <summary>
	/// The width or height requested by a node.
	/// </summary>
	public readonly record struct UiLength(UiLengthKind Kind, float Value)
	{
		/// <summary>
		/// Just large enough for the content.
		/// </summary>
		public static UiLength Content => default;

		/// <summary>
		/// A number of pixels.
		/// </summary>
		public static UiLength Pixels(float pixels) => new(UiLengthKind.Pixels, pixels);

		/// <summary>
		/// A fraction of the offered space, where 1 is all of it.
		/// </summary>
		public static UiLength Percent(float fraction) => new(UiLengthKind.Percent, fraction);

		/// <summary>
		/// A weighted share of the left over space.
		/// </summary>
		public static UiLength Fill(float weight = 1) => new(UiLengthKind.Fill, weight);
	}
}
