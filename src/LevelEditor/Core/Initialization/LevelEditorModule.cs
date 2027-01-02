using Common.Controls.Cursors.Models;
using Common.Controls.Cursors.Services.Contracts;
using Common.Tiling.Services.Contracts;
using Common.UserInterface.Enums;
using Common.UserInterface.Layout;
using Common.UserInterface.Nodes;
using Common.UserInterface.Services.Contracts;
using Engine.Cameras.Models.Tasks;
using Engine.Cameras.Services.Contracts;
using Engine.Controls.Services.Contracts;
using Engine.Core.Assets.Services.Contracts;
using Engine.Core.Files.Services;
using Engine.Core.Files.Services.Contracts;
using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Services.Contracts;
using Engine.Core.Modules.Contracts;
using Engine.Core.Modules.Models;
using Engine.Core.Textures.Services.Contracts;
using Engine.Debugging.Services.Contracts;
using Engine.DiskModels;
using Engine.Graphics.Services.Contracts;
using Engine.Monogame;
using Engine.Physics.Areas.Services.Contracts;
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
using System;
using System.IO;
using System.Linq;

namespace LevelEditor.Core.Initialization
{
	/// <summary>
	/// Represents the module that adds the level editor to the engine.
	/// </summary>
	public sealed class LevelEditorModule : IEngineModule
	{
		/// <inheritdoc />
		/// <remarks>The services are in dependency order.</remarks>
		public (Type type, object provider)[] GetServices(GameServiceContainer gameServices)
		{
			// Services registered by earlier layers
			var controlService = gameServices.GetRequiredService<IControlService>();
			var jsonService = gameServices.GetRequiredService<IJsonService>();
			var textureService = gameServices.GetRequiredService<ITextureService>();
			var areaService = gameServices.GetRequiredService<IAreaService>();
			var runtimeWorldDrawService = gameServices.GetRequiredService<IRuntimeWorldDrawService>();
			var cursorService = gameServices.GetRequiredService<ICursorService>();
			var hoverStateService = gameServices.GetRequiredService<IHoverStateService>();
			var graphicService = gameServices.GetRequiredService<IGraphicService>();
			var imageService = gameServices.GetRequiredService<IImageService>();
			var cameraService = gameServices.GetRequiredService<ICameraService>();
			var tileService = gameServices.GetRequiredService<ITileService>();
			var uiService = gameServices.GetRequiredService<IUiService>();
			var diskModelTypeResolver = gameServices.GetRequiredService<DiskModelTypeResolver>();
			var assetService = gameServices.GetRequiredService<IAssetService>();
			var loggingService = gameServices.GetRequiredService<ILoggingService>();

			// Built in dependency order
			var editorState = new EditorState();
			var spritesheetButtonService = new SpritesheetButtonService(cursorService, tileService, controlService, editorState, textureService, loggingService);
			var levelDirectoryService = new LevelDirectoryService(AppContext.BaseDirectory, Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Game", "Levels"));
			var levelsDirectory = levelDirectoryService.GetLevelsDirectory();
			var levelJsonService = new JsonService(levelsDirectory);
			var tileMapStorageService = new TileMapStorageService(levelJsonService, diskModelTypeResolver);
			var sceneEditorPanelService = new SceneEditorPanelService(uiService, tileMapStorageService, spritesheetButtonService, imageService);
			var sceneEditService = new SceneEditService(areaService, runtimeWorldDrawService, sceneEditorPanelService, controlService, editorState, cursorService, hoverStateService, tileService, graphicService, cameraService, assetService);
			var sceneCursorInteractionService = new SceneCursorInteractionService(sceneEditService, tileMapStorageService, sceneEditorPanelService, tileService, uiService, jsonService);

			// The lifecycle phases run each service before the ones it depends on, whatever the order here (see IConfigure)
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

		/// <inheritdoc />
		/// <remarks>The registrations are the cursor updaters and click event processors of the module.</remarks>
		public ModuleRegistrations GetRegistrations(GameServiceContainer gameServices)
		{
			var spritesheetButtonService = gameServices.GetRequiredService<ISpritesheetButtonService>();
			var sceneCursorInteractionService = gameServices.GetRequiredService<ISceneCursorInteractionService>();

			var result = new ModuleRegistrations
			{
				DiskModelAssemblies = [],
				ModelProcessors = [],
				AssetRegistrations = [],
				ContentKinds = [],
				Functions =
				[
					new FunctionGroup<Action<Cursor, GameTime>>
					{
						[LevelEditorCursorUpdatersNames.SpritesheetButtonCursorUpdater] = spritesheetButtonService.SpritesheetButtonCursorUpdater,
					},
					new FunctionGroup<Action<UiNode>>
					{
						[UiEventName.UnloadSceneClick] = sceneCursorInteractionService.ProcessUnloadSceneButtonClickEvent,
						[UiEventName.CloseSaveSceneModalClick] = sceneCursorInteractionService.ProcessCloseSaveSceneModalClickEvent,
						[UiEventName.SpritesheetButtonClick] = spritesheetButtonService.SpritesheetButtonClickEventProcessor,
						[UiEventName.CreateSceneClick] = sceneCursorInteractionService.ProcessCreateSceneButtonClickEvent,
						[UiEventName.OpenSaveSceneModalClick] = sceneCursorInteractionService.ProcessOpenSaveSceneModalClickEvent,
						[UiEventName.ToggleTileGridClick] = sceneCursorInteractionService.ProcessToggleTileGridClickEvent,
						[UiEventName.LoadSceneClick] = sceneCursorInteractionService.ProcessLoadSceneButtonClickEvent,
						[UiEventName.SaveSceneClick] = sceneCursorInteractionService.ProcessSaveSceneButtonClickEvent,
					},
				],
			};

			return result;
		}

		/// <inheritdoc />
		/// <remarks>
		/// The startup is the user interface of the module and the control context it opens in. The camera starts in free
		/// movement, so the editor's control contexts can move it.
		/// </remarks>
		public ModuleStartup GetStartup(GameServiceContainer gameServices)
		{
			var functionService = gameServices.GetRequiredService<IFunctionService>();
			var cursorService = gameServices.GetRequiredService<ICursorService>();
			var hoverStateService = gameServices.GetRequiredService<IHoverStateService>();
			var sceneEditorPanelService = gameServices.GetRequiredService<ISceneEditorPanelService>();
			var cameraService = gameServices.GetRequiredService<ICameraService>();
			var imageService = gameServices.GetRequiredService<IImageService>();

			VerifyClickHandlers(functionService);

			var freeMovementCameraTask = new FreeMovementCameraTask();
			cameraService.BaseTask = freeMovementCameraTask;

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
						LevelEditorUiFactory.Button(imageService, "Create Level Button", DarkBlueButtonsManifest.UnpressedPlusButton, DarkBlueButtonsManifest.PressedPlusButton, UiEventName.CreateSceneClick)),
					LevelEditorUiFactory.LabeledButtonRow("Save Level Row", "Save Element Label", "Save Level",
						LevelEditorUiFactory.Button(imageService, "Save Level Button", DarkBlueButtonsManifest.UnpressedEnterButton, DarkBlueButtonsManifest.PressedEnterButton, UiEventName.OpenSaveSceneModalClick)),
					LevelEditorUiFactory.LabeledButtonRow("Unload Level Row", "Unload Level Label", "Unload Level",
						LevelEditorUiFactory.Button(imageService, "Unload Level Button", DarkBlueButtonsManifest.UnpressedMinusButton, DarkBlueButtonsManifest.PressedMinusButton, UiEventName.UnloadSceneClick))));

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
		/// Verifies that every name in <see cref="UiEventName"/> has a click handler, an Action&lt;UiNode&gt;. Some user
		/// interface is only built when first opened, so without this a missing or mistyped handler would not show until then.
		/// </summary>
		/// <param name="functionService">The function service.</param>
		/// <exception cref="InvalidOperationException">
		/// Thrown when any click event name has no Action&lt;UiNode&gt; registered under it. The message lists every such
		/// name, not only the first.
		/// </exception>
		public static void VerifyClickHandlers(IFunctionService functionService)
		{
			var missingNames = typeof(UiEventName).GetProperties()
												  .Select(e => (string)e.GetValue(null))
												  .Where(e => false == functionService.TryGetFunction<Action<UiNode>>(e, out _))
												  .ToArray();

			if (0 == missingNames.Length)
				return;

			var missing = string.Join(", ", missingNames);

			throw new InvalidOperationException($"No Action<UiNode> click handler is registered for: {missing}.");
		}
	}
}
