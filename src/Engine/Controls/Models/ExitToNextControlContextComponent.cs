using Engine.Controls.Models.Contracts;
using Microsoft.Xna.Framework;
using System;

namespace Engine.Controls.Models
{
	/// <summary>
	/// Represents a control component for existing to the next control context.
	/// </summary>
	public sealed class ExitToNextControlContextComponent : IAmAControlContextComponent
	{
		/// <summary>
		/// Gets or sets the next control context.
		/// </summary>
		public required ControlContext NextControlContext { get; set; }

		/// <summary>
		/// Gets or sets the exist function.
		/// </summary>
		public required Action<GameTime, ControlState, ControlState> ExistFunction { get; set; }

		/// <summary>
		/// Gets or sets the exist condition.
		/// </summary>
		public required Func<GameTime, ControlState, ControlState, bool> ExistCondition { get; set; }

		/// <inheritdoc />
		public void ConsumeControlState(GameTime gameTime, ControlState controlState, ControlState priorControlState)
		{
			if (true != this.ExistCondition?.Invoke(gameTime, controlState, priorControlState))
				return;

			this.ExistFunction.Invoke(gameTime, controlState, priorControlState);
		}
	}
}
