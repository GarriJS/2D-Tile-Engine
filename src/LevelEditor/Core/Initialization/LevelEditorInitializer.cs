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
	static public class LevelEditorInitializer
	{
		/// <summary>
		/// Gets the function providers. 
		/// </summary>
		/// <param name="gameServices">The game service.</param>
		/// <returns>The function providers.</returns>
		static public Dictionary<string, Delegate> GetFunctionProviders(GameServiceContainer gameServices)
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
		static public Dictionary<string, Action<Cursor, GameTime>> GetCursorUpdaters(GameServiceContainer gameService)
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
		static public Dictionary<string, Action<UiNode>> GetClickEventProcessors(GameServiceContainer gameServices)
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
		static public IList<object> GetInitialUiModels(GameServiceContainer gameServices)
		{
			var sceneEditService = gameServices.GetService<ISceneEditService>();
			var title = LevelEditorUiFactory.PanelRow(
				"Level Editor Label Row",
				UiJustify.End,
				LevelEditorUiFactory.Label("Level Editor Label Element", "Level Editor", new UiEdges(10, 5, 10, 5)));
			title.Anchor = UiAnchor.TopRight;
			title.Margin = new UiEdges(10, 10, 10, 10);

			var menu = new PanelNodeModel
			{
				Id = "Create Level Panel",
				Anchor = UiAnchor.Bottom,
				Margin = new UiEdges(10, 10, 10, 10),
				Direction = UiDirection.Column,
				Align = UiAlign.Stretch,
				Children =
				[
					LevelEditorUiFactory.LabeledButtonRow("Create Level Row", "Create Level Label", "Create Level",
						LevelEditorUiFactory.Button("Create Level Button", DarkBlueButtonsManifest.UnpressedPlusButton, DarkBlueButtonsManifest.PressedPlusButton, UiEventName.CreateSceneClick)),
					LevelEditorUiFactory.LabeledButtonRow("Save Level Row", "Save Element Label", "Save Level",
						LevelEditorUiFactory.Button("Save Level Button", DarkBlueButtonsManifest.UnpressedEnterButton, DarkBlueButtonsManifest.PressedEnterButton, UiEventName.OpenSaveSceneModalClick)),
					LevelEditorUiFactory.LabeledButtonRow("Unload Level Row", "Unload Level Label", "Unload Level",
						LevelEditorUiFactory.Button("Unload Level Button", DarkBlueButtonsManifest.UnpressedMinusButton, DarkBlueButtonsManifest.PressedMinusButton, UiEventName.UnloadSceneClick))
				]
			};

			return [title, sceneEditService.GetSavedLevelsPanelModel(), menu];
		}
	}
}
