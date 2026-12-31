using Engine.RunTime.Models;
using Microsoft.Xna.Framework;

namespace Engine.Debugging.Models.Contracts
{
	/// <summary>
	/// Represents something with a debug picture but no position of its own, such as a sub area, that its owner draws at the
	/// coordinates it gives.
	/// </summary>
	public interface IAmDebugSubDrawable
	{
		/// <summary>
		/// Draws the debug picture at the coordinates its owner gives, moved by the offset.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="coordinates">The coordinates, usually the owner's position.</param>
		/// <param name="color">The color to draw in.</param>
		/// <param name="offset">The offset from the coordinates.</param>
		public void DrawDebug(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default);
	}
}
