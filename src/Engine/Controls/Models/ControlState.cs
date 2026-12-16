using Engine.Physics.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Engine.Controls.Models
{
	/// <summary>
	/// Represents a control state.
	/// </summary>
	public sealed class ControlState
	{
		/// <summary>
		/// Gets or sets the direction.
		/// </summary>
		public required float? Direction { get; set; }

		/// <summary>
		/// Gets the mouse position.
		/// </summary>
		public Vector2 MousePosition { get => this.MouseState.Position.ToVector2(); }

		/// <summary>
		/// Gets or sets the mouse state.
		/// </summary>
		public required MouseState MouseState { get; set; }

		/// <summary>
		/// Gets or sets the mouse vertical scroll delta.
		/// </summary>
		public required float MouseVerticalScrollDelta { get; set; }

		/// <summary>
		/// Gets or sets the text the keyboard typed since the frame before, as the operating system delivered it.
		/// </summary>
		/// <remarks>
		/// It follows the keyboard layout, Caps Lock and the system's key repeat, which key presses alone cannot tell. It holds
		/// only text and tabs, never control characters, so keys such as backspace and enter are read from the keys instead.
		/// </remarks>
		public string TypedText { get; set; } = string.Empty;

		/// <summary>
		/// Gets or sets the fresh pressed keys.
		/// </summary>
		public required List<Keys> FreshPressedKeys { get; set; }

		/// <summary>
		/// Gets or sets the pressed keys.
		/// </summary>
		public required List<ElapsedTimeExtender<Keys>> PressedKeys { get; set; }

		/// <summary>
		/// Gets or sets the fresh action names.
		/// </summary>
		public required List<ActionControlConfiguration> FreshActionControls { get; set; }

		/// <summary>
		/// Gets or sets the active action names.
		/// </summary>
		public required List<ElapsedTimeExtender<ActionControlConfiguration>> ActiveActionControls { get; set; }

		/// <summary>
		/// Determines if the key is fresh.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <returns>A value indicating whether the key is fresh.</returns>
		public bool KeyIsFresh(Keys key)
		{
			var result = true == this.FreshPressedKeys?.Contains(key);

			return result;
		}

		/// <summary>
		/// Determines if the key is active.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <returns>A value indicating whether the key is active.</returns>
		public bool KeyIsActive(Keys key)
		{
			var result = this.KeyIsActiveForGiveTime(key, 0);

			return result;
		}

		/// <summary>
		/// Determines if the key is active for at least the given amount of time.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <param name="time">The time in milliseconds.</param>
		/// <returns>A value indicating whether the key has been active for the given amount of time.</returns>
		public bool KeyIsActiveForGiveTime(Keys key, double time)
		{
			if (this.PressedKeys is null)
				return false;

			foreach (var pressedKey in this.PressedKeys)
				if ((pressedKey.Subject == key) &&
					(pressedKey.ElapsedTime >= time))
					return true;

			return false;
		}

		/// <summary>
		/// Determines if the action name is fresh.
		/// </summary>
		/// <param name="actionName">The action name.</param>
		/// <returns>A value indicating whether the action name is fresh.</returns>
		public bool ActionNameIsFresh(string actionName)
		{
			if (this.FreshActionControls is null)
				return false;

			foreach (var freshActionControl in this.FreshActionControls)
				if (freshActionControl.ActionName == actionName)
					return true;

			return false;
		}

		/// <summary>
		/// Determines if the action name is active.
		/// </summary>
		/// <param name="actionName">The action name.</param>
		/// <returns>A value indicating whether the action name is active.</returns>
		public bool ActionNameIsActive(string actionName)
		{
			var result = this.ActionNameIsActiveForGiveTime(actionName, 0);

			return result;
		}

		/// <summary>
		/// Determines if the action name is active for at least the given amount of time.
		/// </summary>
		/// <param name="actionName">The action name.</param>
		/// <param name="time">The time in milliseconds.</param>
		/// <returns>A value indicating whether the action name has been active for the given amount of time.</returns>
		public bool ActionNameIsActiveForGiveTime(string actionName, double time)
		{
			if (this.ActiveActionControls is null)
				return false;

			foreach (var activeActionControl in this.ActiveActionControls)
				if ((activeActionControl.Subject.ActionName == actionName) &&
					(activeActionControl.ElapsedTime >= time))
					return true;

			return false;
		}
	}
}
