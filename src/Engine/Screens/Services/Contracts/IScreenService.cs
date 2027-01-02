using Engine.Core.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.Screens.Services.Contracts
{
	/// <summary>
	/// Keeps the size the game is drawn at, and, when a game resolution is set, draws each frame at that resolution and scales
	/// it into the window with bars around it.
	/// </summary>
	/// <remarks>
	/// With a game resolution, the world and the overlay are both drawn into an image of exactly that size, so everything is
	/// on the game's pixel grid, and the image is stretched to the window with point sampling. The camera's viewport is the
	/// game resolution, and <see cref="Controls.Models.ControlState.MousePosition"/> is in game pixels. Without one, the
	/// game is drawn straight to the window at its own size.
	/// </remarks>
	public interface IScreenService : IConfigure
	{
		/// <summary>
		/// Gets a value indicating whether a game resolution is set, so frames are drawn at it and scaled into the window.
		/// </summary>
		public bool IsScaling { get; }

		/// <summary>
		/// Gets the size the game is drawn at: the game resolution when one is set, or the window's size otherwise.
		/// </summary>
		public Point GameSize { get; }

		/// <summary>
		/// Gets the rectangle of the window the game is drawn into, in window pixels. Without a game resolution it is the whole
		/// window; with one, it is the scaled image, centered with bars around it.
		/// </summary>
		public Rectangle GameArea { get; }

		/// <summary>
		/// Turns a point in the window, such as the mouse position, into the game pixel it is over.
		/// </summary>
		/// <param name="windowPoint">The point in the window, in pixels.</param>
		/// <returns>The point in game pixels. It is outside the game when the window point is over a bar.</returns>
		public Vector2 WindowToGame(Vector2 windowPoint);

		/// <summary>
		/// Starts a frame's drawing. With a game resolution, later drawing goes into the game's image. The engine calls it
		/// before it clears the frame; game code doesn't.
		/// </summary>
		public void BeginFrame();

		/// <summary>
		/// Ends a frame's drawing. With a game resolution, the game's image is scaled into the window, with black bars around
		/// it. The engine calls it after every draw pass; game code doesn't.
		/// </summary>
		public void EndFrame();
	}
}
