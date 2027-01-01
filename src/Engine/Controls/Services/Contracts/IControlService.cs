using Engine.Controls.Models;

namespace Engine.Controls.Services.Contracts
{
	/// <summary>
	/// Reads the keyboard and mouse once a frame into a <see cref="Models.ControlState"/>, and hands it to the active control
	/// context. Changing the control context is how the game changes what input does, such as when a text box takes focus.
	/// </summary>
	public interface IControlService
	{
		/// <summary>
		/// Gets the control context the control state is handed to, or null before one is set.
		/// </summary>
		public ControlContext? ControlContext { get; }

		/// <summary>
		/// Gets the control state of the frame before.
		/// </summary>
		public ControlState PriorControlState { get; }

		/// <summary>
		/// Gets the control state of this frame.
		/// </summary>
		/// <remarks>
		/// The service fills two control states in turn to avoid allocating each frame, so a state object is refilled two frames
		/// after it was current. Keep the values needed later, not the state itself.
		/// </remarks>
		public ControlState ControlState { get; }

		/// <summary>
		/// Makes the control context the active one, setting it up first if this is the first time it is made active.
		/// </summary>
		/// <param name="controlContext">The control context.</param>
		public void SetControlContext(ControlContext controlContext);
	}
}
