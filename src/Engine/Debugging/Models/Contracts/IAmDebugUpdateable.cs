using Microsoft.Xna.Framework;

namespace Engine.Debugging.Models.Contracts
{
	/// <summary>
	/// Represents something with debug-only work each frame, that can be added to the debug update runtime and so is updated
	/// only in debug mode.
	/// </summary>
	public interface IAmDebugUpdateable
	{
		/// <summary>
		/// Gets or sets the update order.
		/// </summary>
		public int UpdateOrder { get; set; }

		/// <summary>
		/// Updates the updateable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		public void UpdateDebug(GameTime gameTime);
	}
}
