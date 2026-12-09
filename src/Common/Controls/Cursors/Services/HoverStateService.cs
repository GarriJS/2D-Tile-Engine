using Common.Controls.Cursors.Models;
using Common.Controls.Cursors.Services.Contracts;
using Common.UserInterface.Services.Contracts;

namespace Common.Controls.Cursors.Services
{
	/// <summary>
	/// Represents a hover state service.
	/// </summary>
	/// <remarks>
	/// Initializes the hover state service.
	/// </remarks>
	/// <param name="cursorService">The cursor service.</param>
	/// <param name="uiService">The ui service.</param>
	sealed public class HoverStateService(ICursorService cursorService, IUiService uiService) : IHoverStateService
	{
		readonly private ICursorService _cursorService = cursorService;
		readonly private IUiService _uiService = uiService;

		/// <summary>
		/// Gets the cursor hover state.
		/// </summary>
		/// <returns>The hover state.</returns>
		public HoverState GetCursorHoverState()
		{
			var location = this._cursorService.CursorControlComponent.CursorPosition.Coordinates;
			var hoverState = new HoverState
			{
				HoverLocation = location,
				IsOverUi = this._uiService.ClaimsPointer(location)
			};

			return hoverState;
		}
	}
}
