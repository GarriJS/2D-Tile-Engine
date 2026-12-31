using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.RunTime.Services.Contracts
{
	/// <summary>
	/// Starts and ends draws, and draws textures and filled rectangles into the running draw. Draws use point sampling, which
	/// keeps pixel art sharp.
	/// </summary>
	public interface IDrawingService
	{
		/// <summary>
		/// Gets the sprite batch.
		/// </summary>
		public SpriteBatch SpriteBatch { get; }

		/// <summary>
		/// Gets the pixel.
		/// </summary>
		public Texture2D Pixel { get; }

		/// <summary>
		/// Gets the transform of the draw begun last, or null when it had none. Code that ends and restarts the draw part way
		/// through must pass it back, or what it draws next is no longer seen through the camera.
		/// </summary>
		public Matrix? Transform { get; }

		/// <summary>
		/// Begins the draw, with alpha blending and point sampling.
		/// </summary>
		/// <param name="transform">
		/// The transform, such as the camera's, which turns drawing coordinates into screen coordinates, or null to draw in screen
		/// coordinates.
		/// </param>
		/// <param name="rasterizerState">The rasterizer state, such as one that clips to the scissor rectangle, or null for the default.</param>
		public void BeginDraw(Matrix? transform = null, RasterizerState? rasterizerState = null);

		/// <summary>
		/// Ends the draw.
		/// </summary>
		public void EndDraw();

		/// <summary>
		/// Draws the texture.
		/// </summary>
		/// <param name="texture">The texture.</param>
		/// <param name="drawCoordinates">The draw coordinates.</param>
		/// <param name="sourceRectangle">The source rectangle.</param>
		/// <param name="color">The color.</param>
		public void Draw(Texture2D texture, Vector2 drawCoordinates, Rectangle sourceRectangle, Color color);

		/// <summary>
		/// Draws the texture.
		/// </summary>
		/// <param name="texture">The texture.</param>
		/// <param name="drawCoordinates">The draw coordinates.</param>
		/// <param name="sourceRectangle">The source rectangle.</param>
		/// <param name="stretchBox">The stretch box.</param>
		/// <param name="color">The color.</param>
		public void Draw(Texture2D texture, Vector2 drawCoordinates, Rectangle sourceRectangle, Vector2 stretchBox, Color color);

		/// <summary>
		/// Draws the rectangle.
		/// </summary>
		/// <param name="rectangle">The rectangle.</param>
		/// <param name="color">The color.</param>
		public void DrawRectangle(Rectangle rectangle, Color color);
	}
}
