using Common.Controls.CursorInteractions.Models;
using Common.Controls.Cursors.Services.Contracts;
using Common.UserInterface.Services.Contracts;
using Microsoft.Xna.Framework;

namespace Common.Controls.Cursors.Services
{
	/// <summary>
	/// Represents a hover state service.
	/// </summary>
	/// <remarks>
	/// Initializes the hover state service.
	/// </remarks>
	/// <param name="cursorService">The cursor service.</param>
	/// <param name="uiLocationService">The ui location service.</param>
	sealed public class HoverStateService(ICursorService cursorService, IUiLocationService uiLocationService) : IHoverStateService
	{
		readonly private ICursorService _cursorService = cursorService;
		readonly private IUiLocationService _uiLocationService = uiLocationService;

		/// <summary>
		/// Gets the cursor hover state.
		/// </summary>
		/// <returns>The hover state.</returns>
		public HoverState GetCursorHoverState()
		{
			var cursorPosition = this._cursorService.CursorControlComponent.CursorPosition;
			var uiLocationDescent = this._uiLocationService.GetUiDescentAtScreenLocation(location: cursorPosition.Coordinates);
			var hoverState = new HoverState
			{
				HoverLocation = cursorPosition.Coordinates,
				UiLocationDescent = uiLocationDescent
			};

			return hoverState;
		}
	}
}
