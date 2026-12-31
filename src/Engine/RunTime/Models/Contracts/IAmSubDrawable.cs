using Microsoft.Xna.Framework;

namespace Engine.RunTime.Models.Contracts
{
	/// <summary>
	/// Represents something with no position of its own, such as a graphic, that its owner draws at the coordinates it gives.
	/// </summary>
	public interface IAmSubDrawable
	{
		/// <summary>
		/// Draws the sub drawable at the coordinates its owner gives, moved by the offset.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="coordinates">The coordinates, usually the owner's position.</param>
		/// <param name="color">The color to tint with. White draws the sub drawable unchanged.</param>
		/// <param name="offset">The offset from the coordinates, such as the sub drawable's place within its owner.</param>
		public void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default);
	}
}
