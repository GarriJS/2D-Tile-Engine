using Common.Debugging.Services.Contracts;
using Common.UserInterface.Nodes;
using Engine.Debugging.Services.Contracts;
using Engine.Monogame;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Common.Debugging.Services
{
	/// <summary>
	/// Represents a common debug service.
	/// </summary>
	/// <param name="debugService">The debug service.</param>
	sealed public class CommonDebugService(IDebugService debugService) : ICommonDebugService
	{
		readonly private IDebugService _debugService = debugService;
		readonly private List<DrawableRectangle> _activeBounds = [];

		/// <summary>
		/// Outlines the bounds of the user interface node, until the bounds are cleared.
		/// </summary>
		/// <param name="node">The node.</param>
		public void ShowDebugUiBounds(UiNode node)
		{
			this.ClearDebugUiBounds();
			var bounds = new Rectangle((int)node.Bounds.X, (int)node.Bounds.Y, (int)node.Bounds.Width, (int)node.Bounds.Height);
			var outline = bounds.GetEdgeRectangles(1).Select(e => new DrawableRectangle
			{
				DrawLayer = IDebugService.DebugDrawLayer,
				Color = Color.MonoGameOrange,
				Rectangle = e
			});

			foreach (var rectangle in outline)
			{
				this._debugService.DebugOverlaidDrawRuntime.AddDrawable(rectangle);
				this._activeBounds.Add(rectangle);
			}
		}

		/// <summary>
		/// Removes the outline of any user interface node.
		/// </summary>
		public void ClearDebugUiBounds()
		{
			foreach (var rectangle in this._activeBounds)
				this._debugService.DebugOverlaidDrawRuntime.RemoveDrawable(rectangle);

			this._activeBounds.Clear();
		}
	}
}
