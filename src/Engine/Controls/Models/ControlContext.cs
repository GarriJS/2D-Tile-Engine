using Engine.Controls.Models.Contracts;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Engine.Controls.Models
{
	/// <summary>
	/// Represents a control context, which decides what the controls do while it is the active one.
	/// </summary>
	public abstract class ControlContext
	{
		/// <summary>
		/// A value indicating whether <see cref="Initialize"/> has run.
		/// </summary>
		private bool _isInitialized;

		/// <summary>
		/// Gets or sets the control context components.
		/// </summary>
		public List<IAmAControlContextComponent> ControlContextComponents { get; set; } = [];

		/// <summary>
		/// Runs <see cref="Initialize"/>, unless it has already run.
		/// </summary>
		/// <remarks>
		/// The control service calls this when the control context is about to become the active one, so a context that is
		/// made active again, as it is when a context returns to the one before it, is not set up twice.
		/// </remarks>
		internal void EnsureInitialized()
		{
			if (true == this._isInitialized)
				return;

			this._isInitialized = true;
			this.Initialize();
		}

		/// <summary>
		/// Sets the control context up, such as adding its components. It runs once, the first time the context is about to
		/// become the active one.
		/// </summary>
		/// <remarks>
		/// It runs after every constructor has finished, and while the context that was active before is still the active
		/// one, so it can read which context to return to.
		/// </remarks>
		protected abstract void Initialize();

		/// <summary>
		/// Processes the control state.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="controlState">The control state.</param>
		/// <param name="priorControlState">The prior control state.</param>
		public abstract void ProcessControlState(GameTime gameTime, ControlState controlState, ControlState priorControlState);
	}
}
