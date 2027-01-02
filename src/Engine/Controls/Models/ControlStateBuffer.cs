using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Engine.Controls.Models
{
	/// <summary>
	/// Represents a control state and the lists it reads, kept so the control manager can fill the same state again instead of
	/// building a new one each frame.
	/// </summary>
	internal sealed class ControlStateBuffer
	{
		/// <summary>
		/// Gets the keys first held in the frame.
		/// </summary>
		public List<Keys> FreshPressedKeys { get; } = [];

		/// <summary>
		/// Gets the keys held in the frame, with how long each has been held.
		/// </summary>
		public List<ElapsedTimeExtender<Keys>> PressedKeys { get; } = [];

		/// <summary>
		/// Gets the action controls first triggered in the frame.
		/// </summary>
		public List<ActionControl> FreshActionControls { get; } = [];

		/// <summary>
		/// Gets the action controls triggered in the frame, with how long each has been triggered.
		/// </summary>
		public List<ElapsedTimeExtender<ActionControl>> ActiveActionControls { get; } = [];

		/// <summary>
		/// Gets the control state, which reads the lists above.
		/// </summary>
		public ControlState State { get; }

		/// <summary>
		/// Creates a buffer holding the control state of a frame in which nothing is held.
		/// </summary>
		public ControlStateBuffer()
		{
			this.State = new ControlState
			{
				MouseState = default,
				MousePosition = default,
				MouseVerticalScrollDelta = default,
				TypedText = string.Empty,
				FreshPressedKeys = this.FreshPressedKeys,
				PressedKeys = this.PressedKeys,
				FreshActionControls = this.FreshActionControls,
				ActiveActionControls = this.ActiveActionControls,
			};
		}

		/// <summary>
		/// Empties the lists, ready to fill the state for a new frame.
		/// </summary>
		public void Clear()
		{
			this.FreshPressedKeys.Clear();
			this.PressedKeys.Clear();
			this.FreshActionControls.Clear();
			this.ActiveActionControls.Clear();
		}
	}
}
