using Engine.RunTime.Constants;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.RunTime.Managers
{
	/// <summary>
	/// Represents a runtime overlaid draw manager. It draws on the screen, above the world, without the camera.
	/// </summary>
	/// <param name="game">The game.</param>
	/// <param name="preRenderService">The pre-render service.</param>
	/// <param name="drawContext">The draw context.</param>
	public sealed class RuntimeOverlaidDrawManager(Game game, IPreRenderService preRenderService, DrawContext drawContext) : RuntimeDrawManager(game, drawContext, ManagerOrderConstants.OVERLAID_DRAW_MANAGER_DRAW_ORDER), IRuntimeOverlaidDrawService
	{
		private readonly IPreRenderService _preRenderService = preRenderService;

		/// <inheritdoc />
		/// <remarks>Returns null, so the drawables are drawn in screen coordinates.</remarks>
		protected override Matrix? GetTransform()
		{
			Matrix? result = null;

			return result;
		}

		/// <inheritdoc />
		protected override void AddPrerender(IAmPreRenderable preRenderable)
		{
			this._preRenderService.AddOverlaidPrerender(preRenderable);
		}

		/// <inheritdoc />
		protected override void RemovePrerender(IAmPreRenderable preRenderable)
		{
			this._preRenderService.RemoveOverlaidPrerender(preRenderable);
		}
	}
}
