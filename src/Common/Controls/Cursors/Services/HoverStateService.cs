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
	/// <param name="gameServices">The game services.</param>
	sealed public class HoverStateService(GameServiceContainer gameServices) : IHoverStateService
	{
		readonly private GameServiceContainer _gameServices = gameServices;

		/// <summary>
		/// Gets the cursor hover state.
		/// </summary>
		/// <returns>The hover state.</returns>
		public HoverState GetCursorHoverState()
		{
			var cursorService = this._gameServices.GetService<ICursorService>();
			var uiLocationService = this._gameServices.GetService<IUiLocationService>();
			var cursorPosition = cursorService.CursorControlComponent.CursorPosition;
			var uiLocationDescent = uiLocationService.GetUiDescentAtScreenLocation(location: cursorPosition.Coordinates);
			var hoverState = new HoverState
			{
				HoverLocation = cursorPosition.Coordinates,
				UiLocationDescent = uiLocationDescent
			};

			return hoverState;
		}
	}
}
