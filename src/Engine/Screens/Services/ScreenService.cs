using Engine.RunTime.Services.Contracts;
using Engine.Screens.Enums;
using Engine.Screens.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Engine.Screens.Services
{
	/// <summary>
	/// Draws each frame at the game resolution, when one is set, into an image it scales into the window.
	/// </summary>
	/// <remarks>
	/// The engine brackets every frame's draw passes with <see cref="BeginFrame"/> and <see cref="EndFrame"/>, which is why this
	/// is a service the engine calls rather than a game component: a component draws at one point in the frame, and this has
	/// to wrap all of them.
	/// </remarks>
	/// <param name="graphicsDeviceService">The graphics device service.</param>
	/// <param name="drawingService">The drawing service, which draws the game's image into the window.</param>
	/// <param name="gameResolution">The game resolution, or null to draw straight to the window at its own size.</param>
	/// <param name="resolutionScaling">How the game resolution is scaled up to the window.</param>
	public sealed class ScreenService(IGraphicsDeviceService graphicsDeviceService, IDrawingService drawingService, Point? gameResolution, ResolutionScaling resolutionScaling) : IScreenService, IDisposable
	{
		private readonly IGraphicsDeviceService _graphicsDeviceService = graphicsDeviceService;
		private readonly IDrawingService _drawingService = drawingService;
		private readonly Point? _gameResolution = gameResolution;
		private readonly ResolutionScaling _resolutionScaling = resolutionScaling;

		/// <summary>
		/// The image frames are drawn into at the game resolution, or null before the first scaled frame.
		/// </summary>
		private RenderTarget2D? _renderTarget;

		/// <inheritdoc />
		public bool IsScaling { get => this._gameResolution is not null; }

		/// <inheritdoc />
		public Point GameSize { get => this._gameResolution ?? this.GetWindowSize(); }

		/// <inheritdoc />
		public Rectangle GameArea
		{
			get => (this._gameResolution is Point resolution) ? ScreenScaling.GetGameArea(this.GetWindowSize(), resolution, this._resolutionScaling) : new Rectangle(Point.Zero, this.GetWindowSize());
		}

		/// <inheritdoc />
		/// <remarks>Checks the game resolution, so a bad setting stops start-up rather than the first frame.</remarks>
		public void Configure()
		{
			if ((this._gameResolution is Point resolution) &&
				((0 >= resolution.X) ||
				 (0 >= resolution.Y)))
				throw new InvalidOperationException($"The game resolution is {resolution.X} by {resolution.Y}. Its width and height must be above 0.");
		}

		/// <inheritdoc />
		public Vector2 WindowToGame(Vector2 windowPoint)
		{
			if (this._gameResolution is not Point resolution)
				return windowPoint;

			var gameArea = this.GameArea;
			var result = ScreenScaling.WindowToGame(windowPoint, gameArea, resolution);

			return result;
		}

		/// <inheritdoc />
		public void BeginFrame()
		{
			if (this._gameResolution is not Point resolution)
				return;

			var graphicsDevice = this._graphicsDeviceService.GraphicsDevice;
			this._renderTarget ??= new RenderTarget2D(graphicsDevice, resolution.X, resolution.Y);
			graphicsDevice.SetRenderTarget(this._renderTarget);
		}

		/// <inheritdoc />
		public void EndFrame()
		{
			if (this._renderTarget is null)
				return;

			var graphicsDevice = this._graphicsDeviceService.GraphicsDevice;
			graphicsDevice.SetRenderTarget(null);
			graphicsDevice.Clear(Color.Black);
			var gameArea = this.GameArea;
			this._drawingService.BeginDraw();
			this._drawingService.Draw(this._renderTarget, gameArea, this._renderTarget.Bounds, Color.White, SpriteEffects.None);
			this._drawingService.EndDraw();
		}

		/// <inheritdoc />
		public void Dispose()
		{
			this._renderTarget?.Dispose();
		}

		/// <summary>
		/// Gets the window's size, from the back buffer, whatever is being drawn into.
		/// </summary>
		/// <returns>The window's size, in pixels.</returns>
		private Point GetWindowSize()
		{
			var presentationParameters = this._graphicsDeviceService.GraphicsDevice.PresentationParameters;
			var result = new Point
			{
				X = presentationParameters.BackBufferWidth,
				Y = presentationParameters.BackBufferHeight,
			};

			return result;
		}

	}
}
