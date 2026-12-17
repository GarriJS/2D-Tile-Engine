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

		/// <inheritdoc />
		public SpriteBatch SpriteBatch { get => this._spriteBatch; }

		/// <inheritdoc />
		public Texture2D Pixel { get => this._pixel; }

		/// <inheritdoc />
		public Matrix? Transform { get; private set; }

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

		/// <inheritdoc />
		public void BeginDraw()
		{
			this.Transform = null;
			this.SpriteBatch.Begin(blendState: BlendState.AlphaBlend, samplerState: SamplerState.PointClamp);
		}

		/// <inheritdoc />
		public void BeginDraw(Matrix transform)
		{
			this.Transform = transform;
			this.SpriteBatch.Begin(blendState: BlendState.AlphaBlend, samplerState: SamplerState.PointClamp, transformMatrix: transform);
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
			var destinationRectangle = new Rectangle
			{
				X = (int)drawCoordinates.X,
				Y = (int)drawCoordinates.Y,
				Width = (int)stretchBox.X,
				Height = (int)stretchBox.Y
			};
			this.SpriteBatch.Draw(texture, destinationRectangle, sourceRectangle, color);
		}

		/// <inheritdoc />
		public void DrawRectangle(Rectangle rectangle, Color color)
		{
			this.SpriteBatch.Draw(this.Pixel, rectangle, color);
		}
	}
}
