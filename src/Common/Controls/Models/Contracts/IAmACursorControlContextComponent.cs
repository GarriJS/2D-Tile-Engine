using Common.Controls.Cursors.Models;
using Engine.Controls.Models;
using Engine.Controls.Models.Contracts;
using Microsoft.Xna.Framework;

namespace Common.Controls.Models.Contracts
{
	/// <summary>
	/// Represents a control context component that also needs to know what the cursor is hovering over, such as whether it is
	/// over the user interface.
	/// </summary>
	public interface IAmACursorControlContextComponent : IAmAControlContextComponent
	{
		/// <summary>
		/// Processes the control state.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="controlState">The control state.</param>
		/// <param name="priorControlState">The prior control state.</param>
		/// <param name="hoverState">The hover state.</param>
		public void ProcessControlState(GameTime gameTime, ControlState controlState, ControlState priorControlState, HoverState hoverState);
	}
}
