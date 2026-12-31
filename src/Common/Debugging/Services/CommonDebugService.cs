using Common.Debugging.Services.Contracts;
using Common.UserInterface.Nodes;
using Engine.Debugging.Constants;
using Engine.Debugging.Services.Contracts;
using Engine.Monogame;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Common.Debugging.Services
{
	/// <summary>
	/// Draws Common's debug pictures through the engine's debug draw runtimes, so they show only in debug mode.
	/// </summary>
	/// <param name="debugService">The debug service.</param>
	public sealed class CommonDebugService(IDebugService debugService) : ICommonDebugService
	{
		private readonly IDebugService _debugService = debugService;
		private readonly List<DrawableRectangle> _activeBounds = [];

		/// <inheritdoc />
		public void ShowDebugUiBounds(UiNode node)
		{
			this.ClearDebugUiBounds();
			var bounds = new Rectangle((int)node.Bounds.X, (int)node.Bounds.Y, (int)node.Bounds.Width, (int)node.Bounds.Height);
			var outline = bounds.GetEdgeRectangles(1).Select(e => new DrawableRectangle
			{
				DrawLayer = DebugConstants.DEBUG_DRAW_LAYER,
				Color = Color.MonoGameOrange,
				Rectangle = e
			});

			foreach (var rectangle in outline)
			{
				this._debugService.DebugOverlaidDrawRuntime.AddDrawable(rectangle);
				this._activeBounds.Add(rectangle);
			}
		}

		/// <inheritdoc />
		public void ClearDebugUiBounds()
		{
			foreach (var rectangle in this._activeBounds)
				this._debugService.DebugOverlaidDrawRuntime.RemoveDrawable(rectangle);

			this._activeBounds.Clear();
		}
	}
}
