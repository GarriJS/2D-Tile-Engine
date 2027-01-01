namespace Engine.Graphics.Enums
{
	/// <summary>
	/// Represents how a texture region covers its display area when that differs from the size of its texture box.
	/// </summary>
	public enum TextureRegionType
	{
		/// <summary>
		/// The texture box is drawn once at its own size, and the display area is always that size. Resizing does not change it.
		/// </summary>
		Simple = 0,

		/// <summary>
		/// The texture box is stretched to fill the display area.
		/// </summary>
		Fill = 1,

		/// <summary>
		/// The texture box is repeated to cover the display area, with the last row and column cut to fit.
		/// </summary>
		Tile = 2,
	}
}
