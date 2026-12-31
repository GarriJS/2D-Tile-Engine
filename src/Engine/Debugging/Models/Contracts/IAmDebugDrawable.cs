using Engine.RunTime.Models;
using Microsoft.Xna.Framework;

namespace Engine.Debugging.Models.Contracts
{
	/// <summary>
	/// Represents something with a debug picture, such as bounds or counters, that can be added to a debug draw runtime and so
	/// is drawn only in debug mode.
	/// </summary>
	public interface IAmDebugDrawable
	{
		/// <summary>
		/// Gets or sets the draw layer within the debug draw runtime it is added to.
		/// </summary>
		public int DrawLayer { get; set; }

		/// <summary>
		/// Draws the debug picture. Called only while debug mode is on.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		public void DrawDebug(GameTime gameTime, DrawContext drawContext);
	}
}
