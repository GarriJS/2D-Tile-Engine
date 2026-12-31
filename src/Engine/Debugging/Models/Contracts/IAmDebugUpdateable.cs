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
		/// Gets or sets the update order within the debug update runtime it is added to.
		/// </summary>
		public int UpdateOrder { get; set; }

		/// <summary>
		/// Does the debug work for one frame. Called only while debug mode is on.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		public void UpdateDebug(GameTime gameTime);
	}
}
