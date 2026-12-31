using Engine.Cameras.Services.Contracts;
using Engine.RunTime.Constants;
using Engine.RunTime.Models;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.RunTime.Managers
{
	/// <summary>
	/// Represents a runtime world draw manager. It draws the world, seen through the camera.
	/// </summary>
	/// <param name="game">The game.</param>
	/// <param name="drawContext">The draw context.</param>
	/// <param name="cameraService">The camera service, whose camera the world is drawn through.</param>
	public sealed class RuntimeWorldDrawManager(Game game, DrawContext drawContext, ICameraService cameraService) : RuntimeDrawManager(game, drawContext, ManagerOrderConstants.WORLD_DRAW_MANAGER_DRAW_ORDER), IRuntimeWorldDrawService
	{
		private readonly ICameraService _cameraService = cameraService;

		/// <inheritdoc />
		/// <remarks>Returns the camera's transform.</remarks>
		protected override Matrix? GetTransform()
		{
			Matrix? result = this._cameraService.Camera.Transform;

			return result;
		}

		/// <inheritdoc />
		/// <remarks>Returns the camera's visible area, so drawables can skip what the camera can't see.</remarks>
		protected override Rectangle? GetVisibleArea()
		{
			Rectangle? result = this._cameraService.Camera.VisibleArea;

			return result;
		}
	}
}
