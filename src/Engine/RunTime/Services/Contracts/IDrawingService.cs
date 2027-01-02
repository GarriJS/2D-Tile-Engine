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
		/// Gets the sprite batch everything is drawn with. Use the methods here where they fit, so the draw settings stay the
		/// same.
		/// </summary>
		public SpriteBatch SpriteBatch { get; }

		/// <summary>
		/// Gets a one pixel white texture, which draws a filled rectangle of any color when stretched and tinted.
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
		/// Ends the draw, sending everything drawn since it began to the screen.
		/// </summary>
		public void EndDraw();

		/// <summary>
		/// Draws part of the texture at its own size.
		/// </summary>
		/// <param name="texture">The texture.</param>
		/// <param name="drawCoordinates">The top left corner to draw at.</param>
		/// <param name="sourceRectangle">The part of the texture to draw, in pixels.</param>
		/// <param name="color">The color to tint with. White draws the texture unchanged.</param>
		public void Draw(Texture2D texture, Vector2 drawCoordinates, Rectangle sourceRectangle, Color color);

		/// <summary>
		/// Draws part of the texture stretched to a size. The position and size are cut to whole pixels.
		/// </summary>
		/// <param name="texture">The texture.</param>
		/// <param name="drawCoordinates">The top left corner to draw at.</param>
		/// <param name="sourceRectangle">The part of the texture to draw, in pixels.</param>
		/// <param name="stretchBox">The width and height to stretch it to.</param>
		/// <param name="color">The color to tint with. White draws the texture unchanged.</param>
		public void Draw(Texture2D texture, Vector2 drawCoordinates, Rectangle sourceRectangle, Vector2 stretchBox, Color color);

		/// <summary>
		/// Draws part of the texture stretched into a rectangle, optionally flipped.
		/// </summary>
		/// <param name="texture">The texture.</param>
		/// <param name="destinationRectangle">The rectangle to draw into, in whole pixels.</param>
		/// <param name="sourceRectangle">The part of the texture to draw, in pixels.</param>
		/// <param name="color">The color to tint with. White draws the texture unchanged.</param>
		/// <param name="effects">Whether to flip the texture within the rectangle, horizontally, vertically or both.</param>
		public void Draw(Texture2D texture, Rectangle destinationRectangle, Rectangle sourceRectangle, Color color, SpriteEffects effects);

		/// <summary>
		/// Draws part of the texture rotated and scaled around an origin, optionally flipped. The position is not cut to whole
		/// pixels, as a rotated texture can't line up with them.
		/// </summary>
		/// <param name="texture">The texture.</param>
		/// <param name="position">Where the origin is drawn.</param>
		/// <param name="sourceRectangle">The part of the texture to draw, in pixels.</param>
		/// <param name="color">The color to tint with. White draws the texture unchanged.</param>
		/// <param name="rotation">The rotation around the origin, in radians, clockwise on screen.</param>
		/// <param name="origin">The point the texture turns and scales around, in pixels from the source rectangle's top left.</param>
		/// <param name="scale">The horizontal and vertical scale.</param>
		/// <param name="effects">Whether to flip the texture in place, horizontally, vertically or both.</param>
		public void Draw(Texture2D texture, Vector2 position, Rectangle sourceRectangle, Color color, float rotation, Vector2 origin, Vector2 scale, SpriteEffects effects);

		/// <summary>
		/// Draws a filled rectangle.
		/// </summary>
		/// <param name="rectangle">The rectangle.</param>
		/// <param name="color">The fill color.</param>
		public void DrawRectangle(Rectangle rectangle, Color color);
	}
}
