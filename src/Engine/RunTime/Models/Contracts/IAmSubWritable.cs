using Microsoft.Xna.Framework;

namespace Engine.RunTime.Models.Contracts
{
	/// <summary>
	/// Represents text with no position of its own, that its owner writes at the coordinates it gives.
	/// </summary>
	public interface IAmSubWritable
	{
		/// <summary>
		/// Writes the text with its top left corner at the coordinates its owner gives, moved by the offset.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="coordinates">The coordinates, usually the owner's position.</param>
		/// <param name="offset">The offset from the coordinates.</param>
		public void Write(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Vector2 offset = default);
	}
}
