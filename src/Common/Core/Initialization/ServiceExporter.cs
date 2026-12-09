using Common.Controls.Cursors.Services;
using Common.Controls.Cursors.Services.Contracts;
using Common.Debugging.Services;
using Common.Debugging.Services.Contracts;
using Common.Tiling.Services;
using Common.Tiling.Services.Contracts;
using Common.UserInterface.Services;
using Common.UserInterface.Services.Contracts;
using Engine.Controls.Services.Contracts;
using Engine.Core.Fonts.Services.Contracts;
using Engine.Core.Initialization.Services.Contracts;
using Engine.Core.State.Contracts;
using Engine.Debugging.Services.Contracts;
using Engine.Graphics.Services.Contracts;
using Engine.Monogame;
using Engine.Physics.Services.Contracts;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Common.Core.Initialization
{
	/// <summary>
	/// Represents a service exporter.
	/// </summary>
	public static class ServiceExporter
	{
		/// <summary>
		/// Gets the service contract pairs.
		/// </summary>
		/// <param name="game">The game.</param>
		/// <returns>The service contract pairs.</returns>
		public static (Type type, object provider)[] GetServiceContractPairs(Game game)
		{
			// Services registered by earlier layers
			var graphicsDeviceService = game.Services.GetRequiredService<IGraphicsDeviceService>();
			var runtimeOverlaidDrawService = game.Services.GetRequiredService<IRuntimeOverlaidDrawService>();
			var controlService = game.Services.GetRequiredService<IControlService>();
			var functionService = game.Services.GetRequiredService<IFunctionService>();
			var debugService = game.Services.GetRequiredService<IDebugService>();
			var fontService = game.Services.GetRequiredService<IFontService>();
			var positionService = game.Services.GetRequiredService<IPositionService>();
			var areaService = game.Services.GetRequiredService<IAreaService>();
			var graphicService = game.Services.GetRequiredService<IGraphicService>();
			var graphicTextService = game.Services.GetRequiredService<IGraphicTextService>();
			var imageService = game.Services.GetRequiredService<IImageService>();

			// Built in dependency order
			var commonDebugService = new CommonDebugService(debugService);
			var cursorService = new CursorService(game.Services, positionService, graphicService, functionService);
			var uiService = new UiService(game.Services, graphicsDeviceService, controlService, functionService, graphicTextService, imageService, fontService, runtimeOverlaidDrawService);
			var hoverStateService = new HoverStateService(cursorService, uiService);
			var tileService = new TileService(cursorService, areaService, graphicService);

			// Registration order decides the order of configuration and content loading
			return
			[
				(typeof(ICommonDebugService), commonDebugService),
				(typeof(ICursorService), cursorService),
				(typeof(IUiService), uiService),
				(typeof(IHoverStateService), hoverStateService),
				(typeof(ITileService), tileService),
			];
		}
	}
}
