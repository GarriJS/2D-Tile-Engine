using Common.Controls.Cursors.Models;
using Common.UserInterface.Enums;
using Common.UserInterface.Layout;
using Common.UserInterface.Models;
using Common.UserInterface.Nodes;
using LevelEditor.Controls.Constants;
using LevelEditor.Core.Constants;
using LevelEditor.LevelEditorContent.Images.Manifests;
using LevelEditor.Scenes.Services.Contracts;
using LevelEditor.Spritesheets.Services.Contracts;
using LevelEditor.UserInterface;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace LevelEditor.Core.Initialization
{
	/// <summary>
	/// Represents a level editor initializer.
	/// </summary>
	public static class LevelEditorInitializer
	{
		/// <summary>
		/// Gets the function providers. 
		/// </summary>
		/// <param name="gameServices">The game service.</param>
		/// <returns>The function providers.</returns>
		public static Dictionary<string, Delegate> GetFunctionProviders(GameServiceContainer gameServices)
		{
			var result = new Dictionary<string, Delegate>();

			foreach (var kv in GetCursorUpdaters(gameServices))
				result[kv.Key] = kv.Value;

			foreach (var kv in GetClickEventProcessors(gameServices))
				result[kv.Key] = kv.Value;

			return result;
		}

		/// <summary>
		/// Gets the cursor updaters.
		/// </summary>
		/// <param name="gameService">The game service.</param>
		/// <returns>A dictionary of the cursor updaters.</returns>
		public static Dictionary<string, Action<Cursor, GameTime>> GetCursorUpdaters(GameServiceContainer gameService)
		{
			var spritesheetButtonService = gameService.GetService<ISpritesheetButtonService>();

			var dict = new Dictionary<string, Action<Cursor, GameTime>>
			{
				[LevelEditorCursorUpdatersNames.SpritesheetButtonCursorUpdater] = spritesheetButtonService.SpritesheetButtonCursorUpdater,
			};

			return dict;
		}

		/// <summary>
		/// Gets the click event processors.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		/// <returns>A dictionary of the click event processors.</returns>
		public static Dictionary<string, Action<UiNode>> GetClickEventProcessors(GameServiceContainer gameServices)
		{
			var spritesheetButtonService = gameServices.GetService<ISpritesheetButtonService>();
			var sceneCursorInteractionService = gameServices.GetService<ISceneCursorInteractionService>();

			var dict = new Dictionary<string, Action<UiNode>>
			{
				[UiEventName.UnloadSceneClick] = sceneCursorInteractionService.ProcessUnloadSceneButtonClickEvent,
				[UiEventName.CloseSaveSceneModalClick] = sceneCursorInteractionService.ProcessCloseSaveSceneModalClickEvent,
				[UiEventName.SpritesheetButtonClick] = spritesheetButtonService.SpritesheetButtonClickEventProcessor,
				[UiEventName.CreateSceneClick] = sceneCursorInteractionService.PrcoessCreateSceneButtonClickEvent,
				[UiEventName.OpenSaveSceneModalClick] = sceneCursorInteractionService.ProcessOpenSaveSceneModalClickEvent,
				[UiEventName.ToggleTileGridClick] = sceneCursorInteractionService.ProcessToggleTileGridClickEvent,
				[UiEventName.LoadSceneClick] = sceneCursorInteractionService.ProcessLoadSceneButtonClickEvent,
				[UiEventName.SaveSceneClick] = sceneCursorInteractionService.ProcessSaveSceneButtonClickEvent
			};

			return dict;
		}

		/// <summary>
		/// Gets the initial user interface models.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		/// <returns>The user interface models.</returns>
		public static IList<object> GetInitialUiModels(GameServiceContainer gameServices)
		{
			var sceneEditorPanelService = gameServices.GetService<ISceneEditorPanelService>();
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

			return [title, savedLevelsPanel, menu];
		}
	}
}
