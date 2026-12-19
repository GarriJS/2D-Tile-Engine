using Common.Controls.Cursors.Constants;
using Common.Controls.Cursors.Models;
using Common.Controls.Cursors.Services;
using Common.Controls.Cursors.Services.Contracts;
using Common.Debugging.Services;
using Common.Debugging.Services.Contracts;
using Common.DiskModels.Controls;
using Common.DiskModels.Tiling;
using Common.Tiling.Models;
using Common.Tiling.Services;
using Common.Tiling.Services.Contracts;
using Common.UserInterface.Models;
using Common.UserInterface.Nodes;
using Common.UserInterface.Services;
using Common.UserInterface.Services.Contracts;
using Engine.Controls.Services.Contracts;
using Engine.Core.Assets.Models;
using Engine.Core.Assets.Models.BuiltIn;
using Engine.Core.Assets.Services;
using Engine.Core.Fonts.Services.Contracts;
using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Services.Contracts;
using Engine.Core.Modules.Contracts;
using Engine.Core.Modules.Models;
using Engine.Core.State.Contracts;
using Engine.Debugging.Services.Contracts;
using Engine.DiskModels.Physics;
using Engine.Graphics.Services.Contracts;
using Engine.Monogame;
using Engine.Physics.Areas.Services.Contracts;
using Engine.Physics.Positions.Services.Contracts;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace Common.Core.Initialization
{
	/// <summary>
	/// Represents the module that adds the shared game features to the engine.
	/// </summary>
	public sealed class CommonModule : IEngineModule
	{
		/// <inheritdoc />
		/// <remarks>The services are in dependency order.</remarks>
		public (Type type, object provider)[] GetServices(GameServiceContainer gameServices)
		{
			// Services registered by earlier layers
			var graphicsDeviceService = gameServices.GetRequiredService<IGraphicsDeviceService>();
			var runtimeOverlaidDrawService = gameServices.GetRequiredService<IRuntimeOverlaidDrawService>();
			var controlService = gameServices.GetRequiredService<IControlService>();
			var functionService = gameServices.GetRequiredService<IFunctionService>();
			var debugService = gameServices.GetRequiredService<IDebugService>();
			var fontService = gameServices.GetRequiredService<IFontService>();
			var positionService = gameServices.GetRequiredService<IPositionService>();
			var areaService = gameServices.GetRequiredService<IAreaService>();
			var graphicService = gameServices.GetRequiredService<IGraphicService>();
			var graphicTextService = gameServices.GetRequiredService<IGraphicTextService>();
			var imageService = gameServices.GetRequiredService<IImageService>();
			var gameStateService = gameServices.GetRequiredService<IGameStateService>();

			// Built in dependency order
			var commonDebugService = new CommonDebugService(debugService);
			var cursorService = new CursorService(graphicService, functionService);
			var uiService = new UiService(graphicsDeviceService, controlService, cursorService, functionService, graphicTextService, imageService, fontService, runtimeOverlaidDrawService);
			var hoverStateService = new HoverStateService(cursorService, uiService);
			var tileService = new TileService(cursorService, areaService, graphicService);

			// The cursor service holds the component but does not depend on it, which keeps the cursor, user interface and hover state services from depending on each other.
			var cursorPositionModel = new PositionModel
			{
				X = default,
				Y = default
			};
			var cursorPosition = positionService.GetPositionFromModel(cursorPositionModel);
			var cursorControlComponent = new CursorControlComponent(cursorService, uiService, hoverStateService, commonDebugService, gameStateService, runtimeOverlaidDrawService)
			{
				CursorPosition = cursorPosition
			};
			cursorService.CursorControlComponent = cursorControlComponent;

			// The lifecycle phases run each service before the ones it depends on, whatever the order here (see IDoConfiguration)
			(Type type, object provider)[] result =
			[
				(typeof(ICommonDebugService), commonDebugService),
				(typeof(ICursorService), cursorService),
				(typeof(IUiService), uiService),
				(typeof(IHoverStateService), hoverStateService),
				(typeof(ITileService), tileService),
			];

			return result;
		}

		/// <inheritdoc />
		public ModuleRegistrations GetRegistrations(GameServiceContainer gameServices)
		{
			var loadingInstructionsService = gameServices.GetRequiredService<ILoadingInstructionsService>();
			var tileService = gameServices.GetRequiredService<ITileService>();
			var uiService = gameServices.GetRequiredService<IUiService>();
			var cursorService = gameServices.GetRequiredService<ICursorService>();

			// Tile sets are textures too, so a texture name can refer to either.
			var tilesetProvider = new ContentAssetProvider<TextureAsset, Texture2D>(loadingInstructionsService, loadingInstructionsService.GetTileSetNamesForContentManager, "TileSets", texture => new TextureAsset { Texture = texture });
			var tileGridCursorUpdater = (Action<Cursor, GameTime>)tileService.TileGridCursorUpdater;

			var tileMapProcessor = ModelProcessor.For<TileMapModel, TileMap>(model => tileService.GetTileMapFromModel(model));
			var tileMapLayerProcessor = ModelProcessor.For<TileMapLayerModel, TileMapLayer>(model => tileService.GetTileMapLayerFromModel(model));
			var tileProcessor = ModelProcessor.For<TileModel, Tile>(model => tileService.GetTileFromModel(model));
			var panelProcessor = ModelProcessor.For<PanelNodeModel, UiNode>(model => uiService.AddPanel(model));
			var cursorProcessor = ModelProcessor.For<CursorModel, Cursor>(model => cursorService.GetCursorFromModel(model));

			var result = new ModuleRegistrations
			{
				DiskModelAssemblies = [typeof(CommonModule).Assembly],
				ModelProcessors =
				[
					tileMapProcessor,
					tileMapLayerProcessor,
					tileProcessor,
					panelProcessor,
					cursorProcessor,
				],
				AssetRegistrations =
				[
					AssetRegistration.For(tilesetProvider),
				],
				Functions = new Dictionary<string, Delegate>
				{
					[CommonCursorUpdatersNames.TileGridCursorUpdater] = tileGridCursorUpdater,
				},
			};

			return result;
		}

		/// <inheritdoc />
		/// <remarks>The module has nothing to start.</remarks>
		public ModuleStartup GetStartup(GameServiceContainer gameServices)
		{
			var result = new ModuleStartup
			{
				InitialModels = [],
			};

			return result;
		}
	}
}
