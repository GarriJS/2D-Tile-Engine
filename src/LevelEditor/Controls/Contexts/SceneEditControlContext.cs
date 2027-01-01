using Common.Controls.Cameras;
using Common.Controls.Cursors.Services.Contracts;
using Common.Controls.Models.Contracts;
using Engine.Cameras.Models;
using Engine.Cameras.Models.Contracts;
using Engine.Controls.Models;
using LevelEditor.Scenes.Models;
using Microsoft.Xna.Framework;

namespace LevelEditor.Controls.Contexts
{
	/// <summary>
	/// Represents the input while a level is being edited: the cursor moves and clicks place tiles, and the arrow keys move
	/// the camera.
	/// </summary>
	/// <param name="cursorService">The cursor service.</param>
	/// <param name="hoverStateService">The hover state service.</param>
	/// <param name="addTileComponent">The add tile component.</param>
	public sealed class SceneEditControlContext(ICursorService cursorService, IHoverStateService hoverStateService, AddTileComponent addTileComponent) : ControlContext, ICanMoveTheCamera
	{
		private readonly ICursorService _cursorService = cursorService;
		private readonly IHoverStateService _hoverStateService = hoverStateService;
		private readonly AddTileComponent _addTileComponent = addTileComponent;

		/// <inheritdoc />
		protected override void Initialize()
		{
			this.ControlContextComponents.Add(this._cursorService.CursorControlComponent);
			this.ControlContextComponents.Add(this._addTileComponent);
		}

		/// <summary>
		/// Processes the control state.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="controlState">The control state.</param>
		/// <param name="priorControlState">The prior control state.</param>
		public override void ProcessControlState(GameTime gameTime, ControlState controlState, ControlState priorControlState)
		{
			var hoverState = this._hoverStateService.GetCursorHoverState();

			foreach (var component in this.ControlContextComponents)
			{
				if (component is IAmACursorControlContextComponent cursorComponent)
				{
					cursorComponent.ProcessControlState(gameTime, controlState, priorControlState, hoverState);

					continue;
				}

				component.ProcessControlState(gameTime, controlState, priorControlState);
			}
		}

		/// <inheritdoc />
		public Vector2 GetCameraMovement(GameTime gameTime, ControlState controlState, ControlState priorControlState, Camera camera)
		{
			var result = CameraMovementHelper.GetCameraMovement(gameTime, controlState);

			return result;
		}
	}
}
