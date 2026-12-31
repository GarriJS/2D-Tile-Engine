using Engine.RunTime.Constants;
using Engine.RunTime.Models;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.RunTime.Managers
{
	/// <summary>
	/// Represents a runtime overlaid draw manager. It draws on the screen, above the world, without the camera.
	/// </summary>
	/// <param name="game">The game.</param>
	/// <param name="drawContext">The draw context.</param>
	public sealed class RuntimeOverlaidDrawManager(Game game, DrawContext drawContext) : RuntimeDrawManager(game, drawContext, ManagerOrderConstants.OVERLAID_DRAW_MANAGER_DRAW_ORDER), IRuntimeOverlaidDrawService
	{
		/// <inheritdoc />
		/// <remarks>Returns null, so the drawables are drawn in screen coordinates.</remarks>
		protected override Matrix? GetTransform()
		{
			Matrix? result = null;

			return result;
		}

		/// <inheritdoc />
		/// <remarks>Returns null, so nothing is skipped: what is overlaid, such as the user interface, is on screen.</remarks>
		protected override Rectangle? GetVisibleArea()
		{
			Rectangle? result = null;

			return result;
		}
	}
}
