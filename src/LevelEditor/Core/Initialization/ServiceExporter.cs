using Common.Controls.Cursors.Services.Contracts;
using Common.Tiling.Services.Contracts;
using Common.UserInterface.Services.Contracts;
using Engine.Controls.Services.Contracts;
using Engine.Core.Files.Services.Contracts;
using Engine.Core.Textures.Services.Contracts;
using Engine.DiskModels;
using Engine.Monogame;
using Engine.Physics.Services.Contracts;
using Engine.RunTime.Services.Contracts;
using LevelEditor.Scenes.Models;
using LevelEditor.Scenes.Services;
using LevelEditor.Scenes.Services.Contracts;
using LevelEditor.Spritesheets.Services;
using LevelEditor.Spritesheets.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace LevelEditor.Core.Initialization
{
	/// <summary>
	/// Represents a service exporter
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
			var controlService = game.Services.GetRequiredService<IControlService>();
			var jsonService = game.Services.GetRequiredService<IJsonService>();
			var textureService = game.Services.GetRequiredService<ITextureService>();
			var areaService = game.Services.GetRequiredService<IAreaService>();
			var runtimeDrawService = game.Services.GetRequiredService<IRuntimeDrawService>();
			var cursorService = game.Services.GetRequiredService<ICursorService>();
			var tileService = game.Services.GetRequiredService<ITileService>();
			var uiService = game.Services.GetRequiredService<IUiService>();
			var diskModelTypeResolver = game.Services.GetRequiredService<DiskModelTypeResolver>();

			// Built in dependency order
			var editorState = new EditorState();
			var spritesheetButtonService = new SpritesheetButtonService(cursorService, tileService, controlService, editorState, textureService);
			var sceneEditService = new SceneEditService(game.Services, areaService, jsonService, runtimeDrawService, spritesheetButtonService, uiService, controlService, graphicsDeviceService, diskModelTypeResolver, editorState, cursorService);
			var sceneCursorInteractionService = new SceneCursorInteractionService(sceneEditService, tileService, uiService, jsonService);

			// Registration order decides the order of configuration and content loading
			return
			[
				(typeof(EditorState), editorState),
				(typeof(ISpritesheetButtonService), spritesheetButtonService),
				(typeof(ISceneEditService), sceneEditService),
				(typeof(ISceneCursorInteractionService), sceneCursorInteractionService),
			];
		}
	}
}
