using Common.Controls.CursorInteractions.Models;

namespace Common.Controls.Cursors.Services.Contracts
{
	/// <summary>
	/// Represents a hover state service.
	/// </summary>
	public interface IHoverStateService
	{
		/// <summary>
		/// Gets the cursor hover state.
		/// </summary>
		/// <returns>The hover state.</returns>
		public HoverState GetCursorHoverState();
	}
}
