using Engine.Monogame;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Engine.RunTime.Services
{
	/// <summary>
	/// Owns the sprite batch everything is drawn with and a one pixel white texture for filled rectangles.
	/// </summary>
	/// <param name="graphicsDeviceService">The graphics device service, to create the sprite batch and the pixel.</param>
	public sealed class DrawingService(IGraphicsDeviceService graphicsDeviceService) : IDrawingService, IDisposable
	{
		/// <inheritdoc />
		public SpriteBatch SpriteBatch { get; } = new SpriteBatch(graphicsDeviceService.GraphicsDevice);

		/// <inheritdoc />
		public Texture2D Pixel { get; } = CreatePixel(graphicsDeviceService.GraphicsDevice);

		/// <inheritdoc />
		public Matrix? Transform { get; private set; }

		/// <inheritdoc />
		public void BeginDraw(Matrix? transform = null, RasterizerState? rasterizerState = null)
		{
			this.Transform = transform;
			this.SpriteBatch.Begin(blendState: BlendState.AlphaBlend, samplerState: SamplerState.PointClamp, rasterizerState: rasterizerState, transformMatrix: transform);
		}

		/// <inheritdoc />
		public void EndDraw()
		{
			this.SpriteBatch.End();
		}

		/// <inheritdoc />
		public void Draw(Texture2D texture, Vector2 drawCoordinates, Rectangle sourceRectangle, Color color)
		{
			this.SpriteBatch.Draw(texture, drawCoordinates, sourceRectangle, color);
		}

		/// <inheritdoc />
		public void Draw(Texture2D texture, Vector2 drawCoordinates, Rectangle sourceRectangle, Vector2 stretchBox, Color color)
		{
			var destinationRectangle = drawCoordinates.ToPixelRectangle(stretchBox);
			this.SpriteBatch.Draw(texture, destinationRectangle, sourceRectangle, color);
		}

		/// <inheritdoc />
		public void Draw(Texture2D texture, Rectangle destinationRectangle, Rectangle sourceRectangle, Color color, SpriteEffects effects)
		{
			this.SpriteBatch.Draw(texture, destinationRectangle, sourceRectangle, color, 0, Vector2.Zero, effects, 0);
		}

		/// <inheritdoc />
		public void Draw(Texture2D texture, Vector2 position, Rectangle sourceRectangle, Color color, float rotation, Vector2 origin, Vector2 scale, SpriteEffects effects)
		{
			this.SpriteBatch.Draw(texture, position, sourceRectangle, color, rotation, origin, scale, effects, 0);
		}

		/// <inheritdoc />
		public void DrawRectangle(Rectangle rectangle, Color color)
		{
			this.SpriteBatch.Draw(this.Pixel, rectangle, color);
		}

		/// <inheritdoc />
		public void Dispose()
		{
			this.SpriteBatch.Dispose();
			this.Pixel.Dispose();
		}

		/// <summary>
		/// Creates a one pixel white texture.
		/// </summary>
		/// <param name="graphicsDevice">The graphics device.</param>
		/// <returns>The pixel.</returns>
		private static Texture2D CreatePixel(GraphicsDevice graphicsDevice)
		{
			var result = new Texture2D(graphicsDevice, 1, 1);
			Color[] colorData = [Color.White];
			result.SetData(colorData);

			return result;
		}
	}
}
