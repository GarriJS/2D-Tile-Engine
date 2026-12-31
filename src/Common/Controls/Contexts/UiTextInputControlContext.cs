using Common.Controls.Cursors.Services.Contracts;
using Common.UserInterface.Models;
using Common.UserInterface.Nodes;
using Engine.Controls.Models;
using Engine.Controls.Services.Contracts;
using Engine.Controls.Typing;
using Engine.Core.Fonts.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Common.Controls.Contexts
{
	/// <summary>
	/// Sends typing to a text input node until escape is pressed.
	/// </summary>
	/// <param name="cursorService">The cursor service.</param>
	/// <param name="controlService">The control service.</param>
	/// <param name="fontService">The font service, which gives the font the text is drawn with.</param>
	/// <param name="textInput">The text input receiving the typing.</param>
	public sealed class UiTextInputControlContext(ICursorService cursorService, IControlService controlService, IFontService fontService, UiTextInputNode textInput) : ControlContext
	{
		private readonly ICursorService _cursorService = cursorService;
		private readonly IControlService _controlService = controlService;
		private readonly IFontService _fontService = fontService;
		private readonly UiTextInputState _state = new();
		private ControlContext _initialControlContext;

		/// <summary>
		/// Gets the text input.
		/// </summary>
		public UiTextInputNode TextInput { get; } = textInput;

		/// <inheritdoc />
		protected override void Initialize()
		{
			this._initialControlContext = this._controlService.ControlContext;
			this.TextInput.CaretIndex = this.TextInput.Text?.Length ?? 0;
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
			// Exit before typing is applied, so the frame escape is pressed adds no text.
			if (true == controlState.KeyIsActive(Keys.Escape))
				this.ExitTyping();

			foreach (var component in this.ControlContextComponents)
				component.ConsumeControlState(gameTime, controlState, priorControlState);

			if (true == this.TextInput.IsActive)
			{
				var font = this._fontService.GetSpriteFont(this.TextInput.FontName);
				var supportedText = KeyboardHelper.GetSupportedText(controlState.TypedText, font);
				this._state.Apply(this.TextInput, controlState.FreshPressedKeys, controlState.PressedKeys, supportedText);
			}
		}

		/// <summary>
		/// Ends typing and returns control to the context that was active before typing began.
		/// </summary>
		private void ExitTyping()
		{
			this._controlService.SetControlContext(this._initialControlContext);
			this.TextInput.IsActive = false;
		}
	}
}
