using Common.Controls.Cursors.Models;

namespace Common.Controls.Cursors.Services.Contracts
{
	/// <summary>
	/// Works out what the cursor is hovering over this frame.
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
