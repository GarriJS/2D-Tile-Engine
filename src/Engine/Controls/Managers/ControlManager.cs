using Engine.Controls.Enums;
using Engine.Controls.Models;
using Engine.Controls.Services.Contracts;
using Engine.Controls.Typing;
using Engine.RunTime.Constants;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Controls.Managers
{
	/// <summary>
	/// Builds each frame's control state in its update, from the keyboard, mouse, typed text and action controls, then hands
	/// it to the active control context.
	/// </summary>
	/// <param name="game">The game.</param>
	/// <param name="actionControlService">The action control service.</param>
	public sealed class ControlManager(Game game, IActionControlService actionControlService) : GameComponent(game), IControlService
	{
		private readonly IActionControlService _actionControlService = actionControlService;

		/// <summary>
		/// The keys held this frame. It is kept between frames and only grows, so reading the keyboard allocates nothing.
		/// </summary>
		private Keys[] _pressedKeysBuffer = [];

		/// <summary>
		/// The text typed since the last frame, filled by the window's text input event and taken by the next update.
		/// </summary>
		private readonly StringBuilder _typedTextBuffer = new();

		/// <summary>
		/// One of the two control states the manager fills in turn. Each frame the one holding the state from two frames ago is
		/// cleared and filled, so the prior state stays whole and nothing is allocated.
		/// </summary>
		private readonly ControlStateBuffer _firstBuffer = new();

		/// <summary>
		/// The other of the two control states the manager fills in turn.
		/// </summary>
		private readonly ControlStateBuffer _secondBuffer = new();

		/// <summary>
		/// A value indicating whether the first buffer holds this frame's control state, and the second the prior one.
		/// </summary>
		private bool _isFirstBufferCurrent = true;

		/// <summary>
		/// The action controls read from the controls files when the manager is initialized.
		/// </summary>
		private List<ActionControlConfiguration> _actionControlConfigurations = [];

		/// <inheritdoc />
		public ControlContext? ControlContext { get; private set; }

		/// <inheritdoc />
		public ControlState PriorControlState { get => (true == this._isFirstBufferCurrent) ? this._secondBuffer.State : this._firstBuffer.State; }

		/// <inheritdoc />
		public ControlState ControlState { get => (true == this._isFirstBufferCurrent) ? this._firstBuffer.State : this._secondBuffer.State; }

		/// <summary>
		/// Initializes the control manager.
		/// </summary>
		public override void Initialize()
		{
			this.UpdateOrder = ManagerOrderConstants.CONTROL_MANAGER_UPDATE_ORDER;
			this._actionControlConfigurations = this._actionControlService.GetActionControls();
			this.Game.Window.TextInput += this.OnTextInput;
			base.Initialize();
		}

		/// <inheritdoc />
		public void SetControlContext(ControlContext controlContext)
		{
			ArgumentNullException.ThrowIfNull(controlContext);

			// Before the switch, so the context can still read the one it replaces.
			controlContext.EnsureInitialized();
			this.ControlContext = controlContext;
		}

		/// <summary>
		/// Updates the control manager.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		public override void Update(GameTime gameTime)
		{
			// The buffer holding the prior state is two frames old once the current state becomes the prior one, so it is refilled.
			this._isFirstBufferCurrent = false == this._isFirstBufferCurrent;
			var target = (true == this._isFirstBufferCurrent) ? this._firstBuffer : this._secondBuffer;
			_ = this.GetCurrentControlState(gameTime, target);
			this.ControlContext?.ProcessControlState(gameTime, this.ControlState, this.PriorControlState);

			base.Update(gameTime);
		}

		/// <inheritdoc />
		/// <remarks>Stops listening to the window, which outlives the manager.</remarks>
		protected override void Dispose(bool disposing)
		{
			if (true == disposing)
				this.Game.Window.TextInput -= this.OnTextInput;

			base.Dispose(disposing);
		}

		/// <summary>
		/// Keeps the typed character for the next update, unless it is a control character (see
		/// <see cref="KeyboardHelper.IsTextCharacter"/>).
		/// </summary>
		/// <param name="sender">The window.</param>
		/// <param name="eventArgs">The event arguments, holding the character.</param>
		private void OnTextInput(object? sender, TextInputEventArgs eventArgs)
		{
			if (false == KeyboardHelper.IsTextCharacter(eventArgs.Character))
				return;

			_ = this._typedTextBuffer.Append(eventArgs.Character);
		}

		/// <summary>
		/// Gets the current control state.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="target">The buffer to fill, which must not hold the prior control state.</param>
		/// <returns>The control state.</returns>
		private ControlState GetCurrentControlState(GameTime gameTime, ControlStateBuffer target)
		{
			var keyboardState = Keyboard.GetState();
			var pressedKeyCount = keyboardState.GetPressedKeyCount();

			if (this._pressedKeysBuffer.Length < pressedKeyCount)
				this._pressedKeysBuffer = new Keys[pressedKeyCount];

			keyboardState.GetPressedKeys(this._pressedKeysBuffer);

			var activeKeys = new ReadOnlySpan<Keys>(this._pressedKeysBuffer, 0, pressedKeyCount);
			var mouseState = Mouse.GetState();
			var typedText = this._typedTextBuffer.ToString();
			_ = this._typedTextBuffer.Clear();

			var result = FillControlState(this.PriorControlState, target, activeKeys, mouseState, this._actionControlConfigurations, gameTime.ElapsedGameTime.TotalMilliseconds, typedText);

			return result;
		}

		/// <summary>
		/// Creates the control state for this frame in a new buffer, from the keys and mouse buttons held now and the state of
		/// the frame before.
		/// </summary>
		/// <param name="priorControlState">The control state of the frame before.</param>
		/// <param name="activeKeys">The keys held now.</param>
		/// <param name="mouseState">The mouse state now.</param>
		/// <param name="actionControlConfigurations">The action controls that can be triggered.</param>
		/// <param name="elapsedMilliseconds">The time since the frame before, in milliseconds.</param>
		/// <param name="typedText">The text typed since the frame before.</param>
		/// <returns>The control state.</returns>
		internal static ControlState CreateControlState(ControlState priorControlState, ReadOnlySpan<Keys> activeKeys, MouseState mouseState, List<ActionControlConfiguration> actionControlConfigurations, double elapsedMilliseconds, string typedText = "")
		{
			var target = new ControlStateBuffer();
			var result = FillControlState(priorControlState, target, activeKeys, mouseState, actionControlConfigurations, elapsedMilliseconds, typedText);

			return result;
		}

		/// <summary>
		/// Fills the buffer's control state for this frame from the keys and mouse buttons held now and the state of the frame
		/// before.
		/// </summary>
		/// <remarks>
		/// Reuses the buffer's lists, so a frame allocates nothing once the lists have grown to fit. The buffer must not hold the
		/// prior control state, as that is read while the buffer is filled.
		/// </remarks>
		/// <param name="priorControlState">The control state of the frame before.</param>
		/// <param name="target">The buffer to fill.</param>
		/// <param name="activeKeys">The keys held now.</param>
		/// <param name="mouseState">The mouse state now.</param>
		/// <param name="actionControlConfigurations">The action controls that can be triggered.</param>
		/// <param name="elapsedMilliseconds">The time since the frame before, in milliseconds.</param>
		/// <param name="typedText">The text typed since the frame before.</param>
		/// <returns>The control state.</returns>
		internal static ControlState FillControlState(ControlState priorControlState, ControlStateBuffer target, ReadOnlySpan<Keys> activeKeys, MouseState mouseState, List<ActionControlConfiguration> actionControlConfigurations, double elapsedMilliseconds, string typedText)
		{
			var mouseVerticalScrollDelta = GetMouseVerticalScrollDelta(mouseState, priorControlState.MouseState);
			target.Clear();
			var activeActionControls = target.ActiveActionControls;
			var freshActionControls = target.FreshActionControls;
			var pressedKeys = target.PressedKeys;
			var freshPressedKeys = target.FreshPressedKeys;

			// Actions still triggered keep their time and come first.
			// The prior state's lists are walked by index, as a foreach through the interface would allocate an enumerator.
			for (var i = 0; i < priorControlState.ActiveActionControls.Count; i++)
			{
				var priorActiveActionControl = priorControlState.ActiveActionControls[i];

				if (false == IsTriggered(priorActiveActionControl.Subject, activeKeys, mouseState))
					continue;

				var activeActionControl = new ElapsedTimeExtender<ActionControlConfiguration>
				{
					ElapsedTime = priorActiveActionControl.ElapsedTime + elapsedMilliseconds,
					PriorElapsedTime = priorActiveActionControl.ElapsedTime,
					Subject = priorActiveActionControl.Subject
				};
				activeActionControls.Add(activeActionControl);
			}

			foreach (var actionControlConfiguration in actionControlConfigurations)
			{
				if ((true == IsActive(activeActionControls, actionControlConfiguration)) ||
					(false == IsTriggered(actionControlConfiguration, activeKeys, mouseState)))
					continue;

				freshActionControls.Add(actionControlConfiguration);
			}

			foreach (var freshActionControl in freshActionControls)
			{
				var activeActionControl = new ElapsedTimeExtender<ActionControlConfiguration>
				{
					ElapsedTime = 0,
					PriorElapsedTime = 0,
					Subject = freshActionControl,
				};
				activeActionControls.Add(activeActionControl);
			}

			// Keys still held keep their time and come first.
			for (var i = 0; i < priorControlState.PressedKeys.Count; i++)
			{
				var priorPressedKey = priorControlState.PressedKeys[i];

				if (false == Contains(activeKeys, priorPressedKey.Subject))
					continue;

				var pressedKey = new ElapsedTimeExtender<Keys>
				{
					ElapsedTime = priorPressedKey.ElapsedTime + elapsedMilliseconds,
					PriorElapsedTime = priorPressedKey.ElapsedTime,
					Subject = priorPressedKey.Subject
				};
				pressedKeys.Add(pressedKey);
			}

			foreach (var activeKey in activeKeys)
			{
				if (true == IsHeld(pressedKeys, activeKey))
					continue;

				freshPressedKeys.Add(activeKey);
			}

			foreach (var freshPressedKey in freshPressedKeys)
			{
				var pressedKey = new ElapsedTimeExtender<Keys>
				{
					ElapsedTime = 0,
					PriorElapsedTime = 0,
					Subject = freshPressedKey
				};
				pressedKeys.Add(pressedKey);
			}

			var result = target.State;
			result.MouseState = mouseState;
			result.MouseVerticalScrollDelta = mouseVerticalScrollDelta;
			result.TypedText = typedText;

			return result;
		}

		/// <summary>
		/// Determines if any of the action control's keys or mouse buttons is held.
		/// </summary>
		/// <param name="actionControlConfiguration">The action control.</param>
		/// <param name="activeKeys">The keys held now.</param>
		/// <param name="mouseState">The mouse state now.</param>
		/// <returns>A value indicating whether the action control is triggered.</returns>
		private static bool IsTriggered(ActionControlConfiguration actionControlConfiguration, ReadOnlySpan<Keys> activeKeys, MouseState mouseState)
		{
			if (actionControlConfiguration.ControlKeys is not null)
				foreach (var controlKey in actionControlConfiguration.ControlKeys)
					if (true == Contains(activeKeys, controlKey))
						return true;

			if (actionControlConfiguration.ControlMouseButtons is not null)
				foreach (var controlMouseButton in actionControlConfiguration.ControlMouseButtons)
					if (true == IsPressed(mouseState, controlMouseButton))
						return true;

			return false;
		}

		/// <summary>
		/// Determines if the action control is already in the list.
		/// </summary>
		/// <param name="activeActionControls">The active action controls.</param>
		/// <param name="actionControlConfiguration">The action control.</param>
		/// <returns>A value indicating whether the action control is in the list.</returns>
		private static bool IsActive(List<ElapsedTimeExtender<ActionControlConfiguration>> activeActionControls, ActionControlConfiguration actionControlConfiguration)
		{
			foreach (var activeActionControl in activeActionControls)
				if (activeActionControl.Subject == actionControlConfiguration)
					return true;

			return false;
		}

		/// <summary>
		/// Determines if the key is already in the list of held keys.
		/// </summary>
		/// <param name="pressedKeys">The held keys.</param>
		/// <param name="key">The key.</param>
		/// <returns>A value indicating whether the key is in the list.</returns>
		private static bool IsHeld(List<ElapsedTimeExtender<Keys>> pressedKeys, Keys key)
		{
			foreach (var pressedKey in pressedKeys)
				if (pressedKey.Subject == key)
					return true;

			return false;
		}

		/// <summary>
		/// Determines if the key is among the keys.
		/// </summary>
		/// <param name="keys">The keys.</param>
		/// <param name="key">The key.</param>
		/// <returns>A value indicating whether the key is among the keys.</returns>
		private static bool Contains(ReadOnlySpan<Keys> keys, Keys key)
		{
			foreach (var candidate in keys)
				if (candidate == key)
					return true;

			return false;
		}

		/// <summary>
		/// Determines if the mouse button is pressed.
		/// </summary>
		/// <param name="mouseState">The mouse state.</param>
		/// <param name="mouseButton">The mouse button.</param>
		/// <returns>A value indicating whether the mouse button is pressed.</returns>
		private static bool IsPressed(MouseState mouseState, MouseButton mouseButton)
		{
			var buttonState = mouseButton switch
			{
				MouseButton.LeftButton => mouseState.LeftButton,
				MouseButton.RightButton => mouseState.RightButton,
				MouseButton.MiddleButton => mouseState.MiddleButton,
				MouseButton.XButton1 => mouseState.XButton1,
				MouseButton.XButton2 => mouseState.XButton2,
				_ => ButtonState.Released,
			};
			var result = ButtonState.Pressed == buttonState;

			return result;
		}

		/// <summary>
		/// Gets the mouse vertical scroll delta.
		/// </summary>
		/// <param name="newState">The new state.</param>
		/// <param name="oldState">The old state.</param>
		/// <returns>The vertical scroll delta.</returns>
		private static float GetMouseVerticalScrollDelta(MouseState newState, MouseState oldState)
		{
			var delta = newState.ScrollWheelValue - oldState.ScrollWheelValue;
			var result = delta / 120f; //normalize for 120 monogame scroll wheel notches.

			return result;
		}
	}
}
