using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.RunTime.Models
{
	/// <summary>
	/// Represents the services available while drawing.
	/// </summary>
	/// <param name="drawingService">The drawing service.</param>
	/// <param name="writingService">The writing service.</param>
	/// <param name="graphicsDeviceService">The graphics device service.</param>
	public sealed class DrawContext(IDrawingService drawingService, IWritingService writingService, IGraphicsDeviceService graphicsDeviceService)
	{
		/// <summary>
		/// Gets the drawing service.
		/// </summary>
		public IDrawingService DrawingService { get; } = drawingService;

		/// <summary>
		/// Gets the writing service.
		/// </summary>
		public IWritingService WritingService { get; } = writingService;

		/// <summary>
		/// Gets the graphics device service.
		/// </summary>
		public IGraphicsDeviceService GraphicsDeviceService { get; } = graphicsDeviceService;
	}
}
