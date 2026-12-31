using Microsoft.Xna.Framework;

namespace Engine.RunTime.Models.Contracts
{
	/// <summary>
	/// Represents text with no position of its own, that its owner writes at the coordinates it gives.
	/// </summary>
	public interface IAmSubWritable
	{
		/// <summary>
		/// Writes the sub writable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="coordinates">The coordinates.</param>
		/// <param name="offset">The offset.</param>
		public void Write(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Vector2 offset = default);
	}
}
