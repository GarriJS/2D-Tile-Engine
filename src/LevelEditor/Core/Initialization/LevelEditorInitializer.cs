using BaseContent.BaseContentConstants.Images;
using Common.Controls.CursorInteractions.Models;
using Common.Controls.Cursors.Constants;
using Common.Controls.Cursors.Models;
using Common.DiskModels.UserInterface;
using Common.UserInterface.Enums;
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

			foreach (var kv in GetHoverEventProcessors(gameServices))
				result[kv.Key] = kv.Value;

			foreach (var kv in GetPressEventProcessors(gameServices))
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
		/// Gets the hover event processors.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		/// <returns>A dictionary of the hover event processors.</returns>
		static public Dictionary<string, Action<CursorInteraction>> GetHoverEventProcessors(GameServiceContainer gameServices)
		{
			var spritesheetButtonService = gameServices.GetService<ISpritesheetButtonService>();

			var dict = new Dictionary<string, Action<CursorInteraction>>
			{

			};

			return dict;
		}

		/// <summary>
		/// Gets the press event processors.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		/// <returns>A dictionary of the press event processors.</returns>
		static public Dictionary<string, Action<CursorInteraction>> GetPressEventProcessors(GameServiceContainer gameServices)
		{
			var dict = new Dictionary<string, Action<CursorInteraction>>
			{

			};

			return dict;
		}

		/// <summary>
		/// Gets the click event processors.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		/// <returns>A dictionary of the click event processors.</returns>
		static public Dictionary<string, Action<CursorInteraction>> GetClickEventProcessors(GameServiceContainer gameServices)
		{
			var spritesheetButtonService = gameServices.GetService<ISpritesheetButtonService>();
			var sceneCursorInteractionService = gameServices.GetService<ISceneCursorInteractionService>();

			var dict = new Dictionary<string, Action<CursorInteraction>>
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
			var savedTileMapsRowModel = sceneEditService.GetSavedTileMapUserInterfaceRows();

			var titleLabel = LevelEditorUiFactory.Label("Level Editor Label Element", "Level Editor", new UiMarginModel { LeftMargin = 10, RightMargin = 10 });
			titleLabel.HoverCursorName = CommonCursorNames.BasicCursorName;
			titleLabel.Graphic = LevelEditorUiFactory.PalletImage(PalletColors.Hex_C7CFDD);

			var savedLevelsHeader = LevelEditorUiFactory.PanelRow(
				"Levels Header",
				UiHorizontalJustificationType.Center,
				LevelEditorUiFactory.Label("Saved Levels Element", "Saved Levels"));
			savedLevelsHeader.ExtendBackgroundToMargin = true;
			savedLevelsHeader.Margin = new UiMarginModel { TopMargin = 10, BottomMargin = 10 };
			savedLevelsHeader.HoverCursorName = CommonCursorNames.BasicCursorName;

			return
			[
				new UiGroupModel
				{
					Name = "Level Editor Main UI",
					VisibilityGroupId = 1,
					MakeVisible = true,
					Zones =
					[
						new UiZoneModel
						{
							Name = "Level Editor Label Row",
							UiZonePositionType = UiZonePositionType.Row1Col4,
							BackgroundTexture = null,
							VerticalJustificationType = UiVerticalJustificationType.Top,
							Blocks =
							[
								new UiBlockModel
								{
									Rows =
									[
										new UiRowModel
										{
											Name = "Level Editor Label Row",
											ResizeTexture = true,
											HorizontalJustificationType = UiHorizontalJustificationType.Right,
											VerticalJustificationType = UiVerticalJustificationType.Center,
											Elements = [titleLabel]
										}
									]
								}
							]
						},
						new UiZoneModel
						{
							Name = "Saved Levels Zone",
							UiZonePositionType = UiZonePositionType.Row3Col1,
							BackgroundTexture = null,
							VerticalJustificationType = UiVerticalJustificationType.Bottom,
							HoverCursorName = CommonCursorNames.BasicCursorName,
							Blocks =
							[
								new UiBlockModel
								{
									FlexRows = true,
									HorizontalJustificationType = UiHorizontalJustificationType.Left,
									Rows = [savedLevelsHeader, .. savedTileMapsRowModel]
								}
							]
						},
						new UiZoneModel
						{
							Name = "Create Level Zone",
							UiZonePositionType = UiZonePositionType.Row3Col2,
							BackgroundTexture = null,
							VerticalJustificationType = UiVerticalJustificationType.Top,
							HoverCursorName = CommonCursorNames.BasicCursorName,
							Blocks =
							[
								new UiBlockModel
								{
									FlexRows = true,
									HorizontalJustificationType = UiHorizontalJustificationType.Left,
									Rows =
									[
										LevelEditorUiFactory.LabeledButtonRow("Create Level Row", "Create Level Label", "Create Level",
											LevelEditorUiFactory.Button("Create Level Button", DarkBlueButtonsManifest.UnpressedPlusButton, DarkBlueButtonsManifest.PressedPlusButton, UiEventName.CreateSceneClick)),
										LevelEditorUiFactory.LabeledButtonRow("Save Level Row", "Save Element Label", "Save Level",
											LevelEditorUiFactory.Button("Save Level Button", DarkBlueButtonsManifest.UnpressedEnterButton, DarkBlueButtonsManifest.PressedEnterButton, UiEventName.OpenSaveSceneModalClick)),
										LevelEditorUiFactory.LabeledButtonRow("Unload Level Row", "Unload Level Label", "Unload Level",
											LevelEditorUiFactory.Button("Unload Level Button", DarkBlueButtonsManifest.UnpressedMinusButton, DarkBlueButtonsManifest.PressedMinusButton, UiEventName.UnloadSceneClick))
									]
								}
							]
						}
					]
				}
			];
		}
	}
}
