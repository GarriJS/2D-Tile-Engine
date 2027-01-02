using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Engine.Controls.Models
{
	/// <summary>
	/// Represents the input of one frame: the keys, mouse, typed text and action controls, and which of them were first
	/// pressed this frame. Compare it with the prior frame's state to tell presses from releases.
	/// </summary>
	public sealed class ControlState
	{
		/// <summary>
		/// Gets or sets the mouse position, in game pixels: with a game resolution, the pixel of the game the mouse is over,
		/// and otherwise its position in the window. Use it rather than <see cref="MouseState"/>'s position, which is always in
		/// window pixels.
		/// </summary>
		public required Vector2 MousePosition { get; set; }

		/// <summary>
		/// Gets or sets the mouse state.
		/// </summary>
		public required MouseState MouseState { get; set; }

		/// <summary>
		/// Gets or sets the mouse vertical scroll delta.
		/// </summary>
		public required float MouseVerticalScrollDelta { get; set; }

		/// <summary>
		/// Gets the text the keyboard typed since the frame before, as the operating system delivered it.
		/// </summary>
		/// <remarks>
		/// It follows the keyboard layout, Caps Lock and the system's key repeat, which key presses alone cannot tell. It holds
		/// only text and tabs, never control characters, so keys such as backspace and enter are read from the keys instead.
		/// </remarks>
		public required string TypedText { get; set; }

		/// <summary>
		/// Gets the keys first pressed this frame.
		/// </summary>
		/// <remarks>
		/// The state is shared by everything that reads input this frame and kept as the prior state of the next, so its lists
		/// are read-only and set only when it is built.
		/// </remarks>
		public required IReadOnlyList<Keys> FreshPressedKeys { get; init; }

		/// <summary>
		/// Gets the keys held this frame, with how long each has been held.
		/// </summary>
		public required IReadOnlyList<ElapsedTimeExtender<Keys>> PressedKeys { get; init; }

		/// <summary>
		/// Gets the action controls first triggered this frame.
		/// </summary>
		public required IReadOnlyList<ActionControl> FreshActionControls { get; init; }

		/// <summary>
		/// Gets the action controls triggered this frame, with how long each has been triggered.
		/// </summary>
		public required IReadOnlyList<ElapsedTimeExtender<ActionControl>> ActiveActionControls { get; init; }

		/// <summary>
		/// Determines if the key is fresh.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <returns>A value indicating whether the key is fresh.</returns>
		public bool KeyIsFresh(Keys key)
		{
			// The lists are walked by index here and below, as a foreach through the interface would allocate an enumerator.
			for (var i = 0; i < this.FreshPressedKeys.Count; i++)
				if (this.FreshPressedKeys[i] == key)
					return true;

			return false;
		}

		/// <summary>
		/// Determines if the key is active.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <returns>A value indicating whether the key is active.</returns>
		public bool KeyIsActive(Keys key)
		{
			var result = this.KeyIsActiveForGivenTime(key, 0);

			return result;
		}

		/// <summary>
		/// Determines if the key is active for at least the given amount of time.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <param name="time">The time in milliseconds.</param>
		/// <returns>A value indicating whether the key has been active for the given amount of time.</returns>
		public bool KeyIsActiveForGivenTime(Keys key, double time)
		{
			for (var i = 0; i < this.PressedKeys.Count; i++)
				if ((this.PressedKeys[i].Subject == key) &&
					(this.PressedKeys[i].ElapsedTime >= time))
					return true;

			return false;
		}

		/// <summary>
		/// Determines if the action was triggered this frame.
		/// </summary>
		/// <param name="actionType">The action.</param>
		/// <returns>A value indicating whether the action is fresh.</returns>
		public bool ActionIsFresh(ActionType actionType)
		{
			for (var i = 0; i < this.FreshActionControls.Count; i++)
				if (this.FreshActionControls[i].ActionType == actionType)
					return true;

			return false;
		}

		/// <summary>
		/// Determines if the action is active.
		/// </summary>
		/// <param name="actionType">The action.</param>
		/// <returns>A value indicating whether the action is active.</returns>
		public bool ActionIsActive(ActionType actionType)
		{
			var result = this.ActionIsActiveForGivenTime(actionType, 0);

			return result;
		}

		/// <summary>
		/// Determines if the action has been active for at least the given amount of time.
		/// </summary>
		/// <param name="actionType">The action.</param>
		/// <param name="time">The time in milliseconds.</param>
		/// <returns>A value indicating whether the action has been active for the given amount of time.</returns>
		public bool ActionIsActiveForGivenTime(ActionType actionType, double time)
		{
			for (var i = 0; i < this.ActiveActionControls.Count; i++)
				if ((this.ActiveActionControls[i].Subject.ActionType == actionType) &&
					(this.ActiveActionControls[i].ElapsedTime >= time))
					return true;

			return false;
		}
	}
}
