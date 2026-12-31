using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.RunTime.Models
{
	/// <summary>
	/// Represents the services available while drawing, and what the running draw can show.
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

		/// <summary>
		/// Gets or sets the area the running draw can show, in its own coordinates, or null when it is not known, in which case
		/// nothing should be skipped.
		/// </summary>
		/// <remarks>
		/// The draw managers set it at the start of each draw and clear it at the end: to the camera's visible area for the world
		/// draw, and to null for the overlaid draw, which is always on screen. Drawables use <see cref="IsVisible"/> to skip what
		/// is off screen, so the cost of drawing follows what can be seen rather than the size of the level.
		/// </remarks>
		public Rectangle? VisibleArea { get; set; }

		/// <summary>
		/// Determines if anything inside the bounds can be seen in the running draw.
		/// </summary>
		/// <param name="bounds">The bounds of what would be drawn, in the draw's coordinates and cut to whole pixels.</param>
		/// <returns>
		/// A value indicating whether the bounds overlap the visible area. Bounds that only touch its edge do not, and it is
		/// always true when the visible area is not known.
		/// </returns>
		public bool IsVisible(Rectangle bounds)
		{
			var result = (this.VisibleArea is not Rectangle visibleArea) ||
						 (true == visibleArea.Intersects(bounds));

			return result;
		}
	}
}
