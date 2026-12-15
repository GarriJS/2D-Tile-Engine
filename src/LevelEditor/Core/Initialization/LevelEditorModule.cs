using Common.Controls.Cursors.Models;
using Common.Controls.Cursors.Services.Contracts;
using Common.Tiling.Services.Contracts;
using Common.UserInterface.Enums;
using Common.UserInterface.Layout;
using Common.UserInterface.Nodes;
using Common.UserInterface.Services.Contracts;
using Engine.Controls.Services.Contracts;
using Engine.Core.Assets.Services.Contracts;
using Engine.Core.Files.Services;
using Engine.Core.Files.Services.Contracts;
using Engine.Core.Initialization.Services;
using Engine.Core.Initialization.Services.Contracts;
using Engine.Core.Modules.Contracts;
using Engine.Core.Modules.Models;
using Engine.Core.Textures.Services.Contracts;
using Engine.DiskModels;
using Engine.Graphics.Services.Contracts;
using Engine.Monogame;
using Engine.Physics.Services.Contracts;
using Engine.RunTime.Services.Contracts;
using LevelEditor.Controls.Constants;
using LevelEditor.Controls.Contexts;
using LevelEditor.Core.Constants;
using LevelEditor.LevelEditorContent.Images.Manifests;
using LevelEditor.Scenes.Models;
using LevelEditor.Scenes.Services;
using LevelEditor.Scenes.Services.Contracts;
using LevelEditor.Spritesheets.Services;
using LevelEditor.Spritesheets.Services.Contracts;
using LevelEditor.UserInterface;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LevelEditor.Core.Initialization
{
	/// <summary>
	/// Represents the module that adds the level editor to the engine.
	/// </summary>
	public sealed class LevelEditorModule : IEngineModule
	{
		/// <summary>
		/// Gets the services of the module, in dependency order.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		/// <returns>The service contract pairs.</returns>
		public (Type type, object provider)[] GetServices(GameServiceContainer gameServices)
		{
			// Services registered by earlier layers
			var graphicsDeviceService = gameServices.GetRequiredService<IGraphicsDeviceService>();
			var controlService = gameServices.GetRequiredService<IControlService>();
			var jsonService = gameServices.GetRequiredService<IJsonService>();
			var textureService = gameServices.GetRequiredService<ITextureService>();
			var areaService = gameServices.GetRequiredService<IAreaService>();
			var runtimeDrawService = gameServices.GetRequiredService<IRuntimeDrawService>();
			var cursorService = gameServices.GetRequiredService<ICursorService>();
			var hoverStateService = gameServices.GetRequiredService<IHoverStateService>();
			var independentGraphicService = gameServices.GetRequiredService<IIndependentGraphicService>();
			var runtimeOverlaidDrawService = gameServices.GetRequiredService<IRuntimeOverlaidDrawService>();
			var tileService = gameServices.GetRequiredService<ITileService>();
			var uiService = gameServices.GetRequiredService<IUiService>();
			var diskModelTypeResolver = gameServices.GetRequiredService<DiskModelTypeResolver>();
			var assetService = gameServices.GetRequiredService<IAssetService>();

			// Built in dependency order
			var editorState = new EditorState();
			var spritesheetButtonService = new SpritesheetButtonService(cursorService, tileService, controlService, editorState, textureService);
			var levelDirectoryService = new LevelDirectoryService(AppContext.BaseDirectory, Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Game", "Levels"));
			var levelsDirectory = levelDirectoryService.GetLevelsDirectory();
			var levelJsonService = new JsonService(levelsDirectory);
			var tileMapStorageService = new TileMapStorageService(levelJsonService, diskModelTypeResolver);
			var sceneEditorPanelService = new SceneEditorPanelService(uiService, tileMapStorageService, spritesheetButtonService);
			var sceneEditService = new SceneEditService(areaService, runtimeDrawService, sceneEditorPanelService, controlService, graphicsDeviceService, editorState, cursorService, hoverStateService, tileService, independentGraphicService, runtimeOverlaidDrawService, assetService);
			var sceneCursorInteractionService = new SceneCursorInteractionService(sceneEditService, tileMapStorageService, sceneEditorPanelService, tileService, uiService, jsonService);

			// Services in one layer must not depend on each other's lifecycle order (see IDoConfiguration)
			(Type type, object provider)[] result =
			[
				(typeof(ILevelDirectoryService), levelDirectoryService),
				(typeof(EditorState), editorState),
				(typeof(ISpritesheetButtonService), spritesheetButtonService),
				(typeof(ITileMapStorageService), tileMapStorageService),
				(typeof(ISceneEditorPanelService), sceneEditorPanelService),
				(typeof(ISceneEditService), sceneEditService),
				(typeof(ISceneCursorInteractionService), sceneCursorInteractionService),
			];

			return result;
		}

		/// <summary>
		/// Gets the registrations of the module, which are its cursor updaters and click event processors.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		/// <returns>The registrations.</returns>
		public ModuleRegistrations GetRegistrations(GameServiceContainer gameServices)
		{
			var spritesheetButtonService = gameServices.GetRequiredService<ISpritesheetButtonService>();
			var sceneCursorInteractionService = gameServices.GetRequiredService<ISceneCursorInteractionService>();
			var spritesheetButtonCursorUpdater = (Action<Cursor, GameTime>)spritesheetButtonService.SpritesheetButtonCursorUpdater;

			var result = new ModuleRegistrations
			{
				DiskModelAssemblies = [],
				ModelProcessors = [],
				AssetRegistrations = [],
				Functions = new Dictionary<string, Delegate>
				{
					[LevelEditorCursorUpdatersNames.SpritesheetButtonCursorUpdater] = spritesheetButtonCursorUpdater,
					[UiEventName.UnloadSceneClick] = sceneCursorInteractionService.ProcessUnloadSceneButtonClickEvent,
					[UiEventName.CloseSaveSceneModalClick] = sceneCursorInteractionService.ProcessCloseSaveSceneModalClickEvent,
					[UiEventName.SpritesheetButtonClick] = spritesheetButtonService.SpritesheetButtonClickEventProcessor,
					[UiEventName.CreateSceneClick] = sceneCursorInteractionService.ProcessCreateSceneButtonClickEvent,
					[UiEventName.OpenSaveSceneModalClick] = sceneCursorInteractionService.ProcessOpenSaveSceneModalClickEvent,
					[UiEventName.ToggleTileGridClick] = sceneCursorInteractionService.ProcessToggleTileGridClickEvent,
					[UiEventName.LoadSceneClick] = sceneCursorInteractionService.ProcessLoadSceneButtonClickEvent,
					[UiEventName.SaveSceneClick] = sceneCursorInteractionService.ProcessSaveSceneButtonClickEvent,
				},
			};

			return result;
		}

		/// <summary>
		/// Gets the startup of the module, which is its user interface and the control context it opens in.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		/// <returns>The startup.</returns>
		public ModuleStartup GetStartup(GameServiceContainer gameServices)
		{
			var functionService = gameServices.GetRequiredService<IFunctionService>();
			var cursorService = gameServices.GetRequiredService<ICursorService>();
			var hoverStateService = gameServices.GetRequiredService<IHoverStateService>();
			var sceneEditorPanelService = gameServices.GetRequiredService<ISceneEditorPanelService>();

			VerifyClickHandlers(functionService);

			var title = LevelEditorUiFactory.Frame(
				"Level Editor Label Panel",
				UiAnchor.TopRight,
				LevelEditorUiFactory.Card(
					"Level Editor Label Row",
					UiDirection.Row,
					0,
					new UiEdges(20, 10, 20, 10),
					LevelEditorUiFactory.Label("Level Editor Label Element", "Level Editor")));

			var menu = LevelEditorUiFactory.Frame(
				"Create Level Panel",
				UiAnchor.Bottom,
				LevelEditorUiFactory.Card(
					"Create Level Menu",
					UiDirection.Column,
					10,
					new UiEdges(16, 14, 16, 14),
					LevelEditorUiFactory.LabeledButtonRow("Create Level Row", "Create Level Label", "Create Level",
						LevelEditorUiFactory.Button("Create Level Button", DarkBlueButtonsManifest.UnpressedPlusButton, DarkBlueButtonsManifest.PressedPlusButton, UiEventName.CreateSceneClick)),
					LevelEditorUiFactory.LabeledButtonRow("Save Level Row", "Save Element Label", "Save Level",
						LevelEditorUiFactory.Button("Save Level Button", DarkBlueButtonsManifest.UnpressedEnterButton, DarkBlueButtonsManifest.PressedEnterButton, UiEventName.OpenSaveSceneModalClick)),
					LevelEditorUiFactory.LabeledButtonRow("Unload Level Row", "Unload Level Label", "Unload Level",
						LevelEditorUiFactory.Button("Unload Level Button", DarkBlueButtonsManifest.UnpressedMinusButton, DarkBlueButtonsManifest.PressedMinusButton, UiEventName.UnloadSceneClick))));

			var savedLevelsPanel = sceneEditorPanelService.GetSavedLevelsPanelModel();

			var initialControlContext = new LevelEditorStartControlContext(cursorService, hoverStateService);
			var result = new ModuleStartup
			{
				InitialModels = [title, savedLevelsPanel, menu],
				InitialControlContext = initialControlContext,
			};

			return result;
		}

		/// <summary>
		/// Verifies that every name in <see cref="UiEventName"/> has a click handler of the right type. Some user interface
		/// is only built when first opened, so without this a missing or mistyped handler would not show until then.
		/// </summary>
		/// <param name="functionService">The function service.</param>
		/// <exception cref="InvalidOperationException">
		/// Thrown when any click event name has no handler, or a handler that is not an Action&lt;UiNode&gt;. The message
		/// lists every problem, not only the first.
		/// </exception>
		public static void VerifyClickHandlers(IFunctionService functionService)
		{
			var eventNames = typeof(UiEventName).GetProperties()
												.Select(e => (string)e.GetValue(null))
												.ToArray();
			var missingNames = new List<string>();
			var wrongTypeNames = new List<string>();

			foreach (var eventName in eventNames)
			{
				if (false == functionService.TryGetFunction(eventName, out var function))
				{
					missingNames.Add(eventName);

					continue;
				}

				if (function is Action<UiNode>)
					continue;

				var typeName = FunctionService.GetReadableTypeName(function.GetType());
				wrongTypeNames.Add($"{eventName} ({typeName})");
			}

			if ((0 == missingNames.Count) &&
				(0 == wrongTypeNames.Count))
				return;

			var problems = new List<string>();

			if (0 < missingNames.Count)
			{
				var missing = string.Join(", ", missingNames);
				problems.Add($"No click handler is registered for: {missing}.");
			}

			if (0 < wrongTypeNames.Count)
			{
				var wrongTypes = string.Join(", ", wrongTypeNames);
				problems.Add($"These click handlers are not an Action<UiNode>: {wrongTypes}.");
			}

			var message = string.Join(" ", problems);

			throw new InvalidOperationException(message);
		}
	}
}
