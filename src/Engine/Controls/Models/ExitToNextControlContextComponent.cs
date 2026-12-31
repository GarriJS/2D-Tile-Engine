using Engine.Controls.Models.Contracts;
using Microsoft.Xna.Framework;
using System;

namespace Engine.Controls.Models
{
	/// <summary>
	/// Represents a control component for exiting to the next control context.
	/// </summary>
	public sealed class ExitToNextControlContextComponent : IAmAControlContextComponent
	{
		/// <summary>
		/// Gets or sets the next control context.
		/// </summary>
		public required ControlContext NextControlContext { get; set; }

		/// <summary>
		/// Gets or sets the exit function, which runs each frame the exit condition is met.
		/// </summary>
		public required Action<GameTime, ControlState, ControlState> ExitFunction { get; set; }

		/// <summary>
		/// Gets or sets the exit condition.
		/// </summary>
		public required Func<GameTime, ControlState, ControlState, bool> ExitCondition { get; set; }

		/// <inheritdoc />
		public void ConsumeControlState(GameTime gameTime, ControlState controlState, ControlState priorControlState)
		{
			if (true != this.ExitCondition?.Invoke(gameTime, controlState, priorControlState))
				return;

			this.ExitFunction.Invoke(gameTime, controlState, priorControlState);
		}
	}
}
