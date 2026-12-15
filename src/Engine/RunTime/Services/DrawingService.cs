using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.RunTime.Services
{
	/// <summary>
	/// Represents a drawing service.
	/// </summary>
	public sealed class DrawingService : IDrawingService
	{
		private readonly SpriteBatch _spriteBatch;
		private readonly Texture2D _pixel;

		/// <summary>
		/// Gets the sprite batch.
		/// </summary>
		public SpriteBatch SpriteBatch { get => this._spriteBatch; }

		/// <summary>
		/// Gets the pixel.
		/// </summary>
		public Texture2D Pixel { get => this._pixel; }

		/// <summary>
		/// Initializes a new instance of the drawing service.
		/// </summary>
		/// <param name="graphicsDeviceService">The graphics device service.</param>
		public DrawingService(IGraphicsDeviceService graphicsDeviceService)
		{
			this._spriteBatch = new SpriteBatch(graphicsDeviceService.GraphicsDevice);
			this._pixel = new Texture2D(graphicsDeviceService.GraphicsDevice, 1, 1);
			this._pixel.SetData([Color.White]);
		}

		/// <summary>
		/// Begins the draw.
		/// </summary>
		public void BeginDraw()
		{
			this.SpriteBatch.Begin(blendState: BlendState.AlphaBlend, samplerState: SamplerState.PointClamp);
		}

		/// <summary>
		/// Ends the draw.
		/// </summary>
		public void EndDraw()
		{
			this.SpriteBatch.End();
		}

		/// <summary>
		/// Draws the texture.
		/// </summary>
		/// <param name="texture">The texture.</param>
		/// <param name="drawCoordinates">The draw drawCoordinates.</param>
		/// <param name="sourceRectangle">The source rectangle.</param>
		/// <param name="color">The color.</param>
		public void Draw(Texture2D texture, Vector2 drawCoordinates, Rectangle sourceRectangle, Color color)
		{
			this.SpriteBatch.Draw(texture, drawCoordinates, sourceRectangle, color);
		}

		/// <summary>
		/// Draws the texture.
		/// </summary>
		/// <param name="texture">The texture.</param>
		/// <param name="drawCoordinates">The draw coordinates.</param>
		/// <param name="sourceRectangle">The source rectangle.</param>
		/// <param name="stretchBox">The stretch box.</param>
		/// <param name="color">The color.</param>
		public void Draw(Texture2D texture, Vector2 drawCoordinates, Rectangle sourceRectangle, Vector2 stretchBox, Color color)
		{
			var destinationRectangle = new Rectangle
			{
				X = (int)drawCoordinates.X,
				Y = (int)drawCoordinates.Y,
				Width = (int)stretchBox.X,
				Height = (int)stretchBox.Y
			};
			this.SpriteBatch.Draw(texture, destinationRectangle, sourceRectangle, color);
		}

		/// <summary>
		/// Draws the rectangle.
		/// </summary>
		/// <param name="rectangle">The rectangle.</param>
		/// <param name="color">The color.</param>
		public void DrawRectangle(Rectangle rectangle, Color color)
		{
			this.SpriteBatch.Draw(this.Pixel, rectangle, color);
		}
	}
}
