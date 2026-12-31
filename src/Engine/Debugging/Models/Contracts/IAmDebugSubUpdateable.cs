using Microsoft.Xna.Framework;

namespace Engine.Debugging.Models.Contracts
{
	/// <summary>
	/// Represents something with debug-only work each frame, that its owner updates rather than a debug update runtime.
	/// </summary>
	public interface IAmDebugSubUpdateable
	{
		/// <summary>
		/// Gets or sets the update order.
		/// </summary>
		public int UpdateOrder { get; set; }

		/// <summary>
		/// Updates the debug updateable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		public void DebugUpdate(GameTime gameTime);
	}
}
