using Common.Controls.Cursors.Services.Contracts;
using Common.UserInterface.Models;
using Common.UserInterface.Nodes;
using Engine.Controls.Models;
using Engine.Controls.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Common.Controls.Contexts
{
	/// <summary>
	/// Sends typing to a text input node until escape is pressed.
	/// </summary>
	/// <param name="cursorService">The cursor service.</param>
	/// <param name="controlService">The control service.</param>
	/// <param name="textInput">The text input receiving the typing.</param>
	public sealed class UiTextInputControlContext(ICursorService cursorService, IControlService controlService, UiTextInputNode textInput) : ControlContext
	{
		private readonly ICursorService _cursorService = cursorService;
		private readonly IControlService _controlService = controlService;
		private readonly UiTextInputState _state = new();
		private ControlContext _initialControlContext;

		/// <summary>
		/// Gets the text input.
		/// </summary>
		public UiTextInputNode TextInput { get; } = textInput;

		/// <summary>
		/// Initializes the control context.
		/// </summary>
		public override void Initialize()
		{
			this._initialControlContext = this._controlService.ControlContext;
			this.TextInput.CaretIndex = this.TextInput.Text?.Length ?? 0;
			this.ControlContextComponents.Add(new ExitToNextControlContextComponent
			{
				NextControlContext = this._initialControlContext,
				ExistFunction = this.ExitFunction,
				ExistCondition = this.ExitCondition
			});
			this.ControlContextComponents.Add(this._cursorService.CursorControlComponent);
		}

		/// <summary>
		/// Processes the control state.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="controlState">The control state.</param>
		/// <param name="priorControlState">The prior control state.</param>
		public override void ProcessControlState(GameTime gameTime, ControlState controlState, ControlState priorControlState)
		{
			foreach (var component in this.ControlContextComponents)
				component.ConsumeControlState(gameTime, controlState, priorControlState);

			if (true == this.TextInput.IsActive)
				this._state.Apply(this.TextInput, controlState.FreshPressedKeys, controlState.PressedKeys);
		}

		/// <summary>
		/// Returns control to the context that was active before typing began.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="controlState">The control state.</param>
		/// <param name="priorControlState">The prior control state.</param>
		private void ExitFunction(GameTime gameTime, ControlState controlState, ControlState priorControlState)
		{
			this._controlService.SetControlContext(this._initialControlContext);
			this.TextInput.IsActive = false;
		}

		/// <summary>
		/// Determines if typing should stop.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="controlState">The control state.</param>
		/// <param name="priorControlState">The prior control state.</param>
		/// <returns>A value indicating whether escape is pressed.</returns>
		private bool ExitCondition(GameTime gameTime, ControlState controlState, ControlState priorControlState)
		{
			var result = controlState.KeyIsActive(Keys.Escape);

			return result;
		}
	}
}
