using Engine.Cameras.Services.Contracts;
using Engine.RunTime.Constants;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.RunTime.Managers
{
	/// <summary>
	/// Represents a runtime world draw manager. It draws the world, seen through the camera.
	/// </summary>
	/// <param name="game">The game.</param>
	/// <param name="preRenderService">The pre-render service.</param>
	/// <param name="drawContext">The draw context.</param>
	/// <param name="cameraService">The camera service, whose camera the world is drawn through.</param>
	public sealed class RuntimeWorldDrawManager(Game game, IPreRenderService preRenderService, DrawContext drawContext, ICameraService cameraService) : RuntimeDrawManager(game, drawContext, ManagerOrderConstants.WORLD_DRAW_MANAGER_DRAW_ORDER), IRuntimeWorldDrawService
	{
		private readonly IPreRenderService _preRenderService = preRenderService;
		private readonly ICameraService _cameraService = cameraService;

		/// <inheritdoc />
		/// <remarks>Returns the camera's transform.</remarks>
		protected override Matrix? GetTransform()
		{
			Matrix? result = this._cameraService.Camera.Transform;

			return result;
		}

		/// <inheritdoc />
		protected override void AddPrerender(IAmPreRenderable preRenderable)
		{
			this._preRenderService.AddPrerender(preRenderable);
		}

		/// <inheritdoc />
		protected override void RemovePrerender(IAmPreRenderable preRenderable)
		{
			this._preRenderService.RemovePrerender(preRenderable);
		}
	}
}
