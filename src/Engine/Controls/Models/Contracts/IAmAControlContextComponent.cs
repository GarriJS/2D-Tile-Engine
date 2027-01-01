using Microsoft.Xna.Framework;

namespace Engine.Controls.Models.Contracts
{
	/// <summary>
	/// Represents one reusable piece of input handling, such as moving the cursor, that a control context hands each frame's
	/// control state to.
	/// </summary>
	public interface IAmAControlContextComponent
	{
		/// <summary>
		/// Reacts to this frame's input. The control context that holds the component calls it each frame while that context
		/// is active; when it is called relative to the context's own handling is up to the context.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="controlState">The control state.</param>
		/// <param name="priorControlState">The prior control state.</param>
		public void ProcessControlState(GameTime gameTime, ControlState controlState, ControlState priorControlState);
	}
}
