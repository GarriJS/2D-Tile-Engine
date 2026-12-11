using Common.Controls.Cursors.Services.Contracts;
using Common.Controls.Models.Contracts;
using Engine.Controls.Models;
using Microsoft.Xna.Framework;

namespace LevelEditor.Controls.Contexts
{
	/// <summary>
	/// Represents a level editor start control context.
	/// </summary>
	/// <remarks>
	/// Initializes the level editor start control context.
	/// </remarks>
	/// <param name="cursorService">The cursor service.</param>
	/// <param name="hoverStateService">The hover state service.</param>
	public sealed class LevelEditorStartControlContext(ICursorService cursorService, IHoverStateService hoverStateService) : ControlContext
	{
		private readonly ICursorService _cursorService = cursorService;
		private readonly IHoverStateService _hoverStateService = hoverStateService;

		/// <summary>
		/// Initializes the control context.
		/// </summary>
		public override void Initialize()
		{
			this.ControlContextComponents.Add(this._cursorService.CursorControlComponent);
		}

		/// <summary>
		/// Processes the control state.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="gameServices">The game service.</param>
		/// <param name="controlState">The control state.</param>
		/// <param name="priorControlState">The prior control state.</param>
		public override void ProcessControlState(GameTime gameTime, ControlState controlState, ControlState priorControlState)
		{
			var hoverState = this._hoverStateService.GetCursorHoverState();

			foreach (var component in this.ControlContextComponents)
			{
				if (component is IAmACursorControlContextComponent cursorComponent)
				{
					cursorComponent.ConsumeControlState(gameTime, controlState, priorControlState, hoverState);

					continue;
				}

				component.ConsumeControlState(gameTime, controlState, priorControlState);
			}
		}
	}
}
