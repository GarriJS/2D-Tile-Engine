using Common.Controls.CursorInteractions.Services;
using Common.Controls.CursorInteractions.Services.Contracts;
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
	static public class ServiceExporter
	{
		/// <summary>
		/// Gets the service contract pairs.
		/// </summary>
		/// <param name="game">The game.</param>
		/// <returns>The service contract pairs.</returns>
		static public (Type type, object provider)[] GetServiceContractPairs(Game game)
		{
			// Services registered by earlier layers
			var graphicsDeviceService = game.Services.GetRequiredService<IGraphicsDeviceService>();
			var runtimeOverlaidDrawService = game.Services.GetRequiredService<IRuntimeOverlaidDrawService>();
			var controlService = game.Services.GetRequiredService<IControlService>();
			var functionService = game.Services.GetRequiredService<IFunctionService>();
			var gameStateService = game.Services.GetRequiredService<IGameStateService>();
			var debugService = game.Services.GetRequiredService<IDebugService>();
			var fontService = game.Services.GetRequiredService<IFontService>();
			var positionService = game.Services.GetRequiredService<IPositionService>();
			var areaService = game.Services.GetRequiredService<IAreaService>();
			var graphicService = game.Services.GetRequiredService<IGraphicService>();
			var graphicTextService = game.Services.GetRequiredService<IGraphicTextService>();
			var imageService = game.Services.GetRequiredService<IImageService>();
			var animationService = game.Services.GetRequiredService<IAnimationService>();

			// Built in dependency order
			var uiScreenService = new UiScreenService(graphicsDeviceService, areaService);
			var commonDebugService = new CommonDebugService(uiScreenService, gameStateService, debugService);
			var cursorService = new CursorService(game.Services, positionService, graphicService, functionService);
			var cursorInteractionService = new CursorInteractionService();
			var scrollStateService = new ScrollStateService();
			var uiMarginService = new UiMarginService();
			var textWithMarginService = new GraphicalTextWithMarginService(fontService, uiMarginService, graphicTextService);
			var uiElementService = new UiElementService(game.Services, functionService, graphicService, cursorService, uiMarginService, graphicTextService, cursorInteractionService, animationService, uiScreenService, fontService, controlService);
			var uiRowService = new UiRowService(uiElementService, imageService, cursorService, uiMarginService, uiScreenService);
			var uiBlockService = new UiBlockService(imageService, cursorService, scrollStateService, uiMarginService, uiRowService);
			var uiZoneService = new UIZoneService(uiScreenService, imageService, cursorService, cursorInteractionService, scrollStateService, uiBlockService);
			var uiGroupService = new UiGroupService(runtimeOverlaidDrawService, uiZoneService);
			var uiModalService = new UiModalService(imageService, cursorService, cursorInteractionService, scrollStateService, uiBlockService, runtimeOverlaidDrawService, uiScreenService, graphicsDeviceService, positionService);
			var uiLocationService = new UiLocationService(uiModalService, uiGroupService);
			var hoverStateService = new HoverStateService(cursorService, uiLocationService);
			var tileService = new TileService(cursorService, areaService, graphicService);

			// Registration order decides the order of configuration and content loading
			return
			[
				(typeof(ICommonDebugService), commonDebugService),
				(typeof(ICursorService), cursorService),
				(typeof(IHoverStateService), hoverStateService),
				(typeof(ICursorInteractionService), cursorInteractionService),
				(typeof(IScrollStateService), scrollStateService),
				(typeof(IUiMarginService), uiMarginService),
				(typeof(ISimpleTextWithMarginService), textWithMarginService),
				(typeof(IUiScreenService), uiScreenService),
				(typeof(IUiElementService), uiElementService),
				(typeof(IUiRowService), uiRowService),
				(typeof(IUiBlockService), uiBlockService),
				(typeof(IUiZoneService), uiZoneService),
				(typeof(IUiGroupService), uiGroupService),
				(typeof(IUiModalService), uiModalService),
				(typeof(IUiLocationService), uiLocationService),
				(typeof(ITileService), tileService),
			];
		}
	}
}
