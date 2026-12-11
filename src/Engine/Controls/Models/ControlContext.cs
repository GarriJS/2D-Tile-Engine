using Engine.Controls.Models.Contracts;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Engine.Controls.Models
{
	/// <summary>
	/// Represents a control context.
	/// </summary>
	public abstract class ControlContext
	{
		/// <summary>
		/// Gets or sets the control context components.
		/// </summary>
		public List<IAmAControlContextComponent> ControlContextComponents { get; set; } = [];

		/// <summary>
		/// Initializes a new instance of the control context.
		/// </summary>
		protected ControlContext()
		{
			this.Initialize();
		}

		/// <summary>
		/// Initializes the control context.
		/// </summary>
		public abstract void Initialize();

		/// <summary>
		/// Processes the control state.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="controlState">The control state.</param>
		/// <param name="priorControlState">The prior control state.</param>
		public abstract void ProcessControlState(GameTime gameTime, ControlState controlState, ControlState priorControlState);
	}
}
