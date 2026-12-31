using Microsoft.Xna.Framework;

namespace EngineIntegrationTests.Hosting
{
	/// <summary>
	/// Represents an image the engine drew offscreen, read back from the graphics device, and where its screenshot was saved.
	/// </summary>
	public sealed class RenderedImage
	{
		/// <summary>
		/// Gets or sets the width, in pixels.
		/// </summary>
		public required int Width { get; set; }

		/// <summary>
		/// Gets or sets the height, in pixels.
		/// </summary>
		public required int Height { get; set; }

		/// <summary>
		/// Gets or sets the pixels, row by row from the top left.
		/// </summary>
		public required Color[] Pixels { get; set; }

		/// <summary>
		/// Gets or sets the path of the PNG the image was saved to.
		/// </summary>
		public required string ScreenshotPath { get; set; }

		/// <summary>
		/// Gets the color of the pixel.
		/// </summary>
		/// <param name="x">The pixel's column, from the left.</param>
		/// <param name="y">The pixel's row, from the top.</param>
		/// <returns>The pixel's color.</returns>
		public Color GetPixel(int x, int y)
		{
			var index = (y * this.Width) + x;
			var result = this.Pixels[index];

			return result;
		}
	}
}
