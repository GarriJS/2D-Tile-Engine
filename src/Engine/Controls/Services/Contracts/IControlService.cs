using Engine.Controls.Models;

namespace Engine.Controls.Services.Contracts
{
	/// <summary>
	/// Represents a control service.
	/// </summary>
	public interface IControlService
	{
		/// <summary>
		/// Gets the control context the control state is handed to, or null before one is set.
		/// </summary>
		public ControlContext? ControlContext { get; }

		public ControlState PriorControlState { get; }

		public ControlState ControlState { get; }

		/// <summary>
		/// Makes the control context the active one, setting it up first if this is the first time it is made active.
		/// </summary>
		/// <param name="controlContext">The control context.</param>
		public void SetControlContext(ControlContext controlContext);
	}
}
