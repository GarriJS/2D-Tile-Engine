using BaseContent.BaseContentConstants.Fonts;
using BaseContent.BaseContentConstants.Images;
using Common.Controls.CursorInteractions.Models;
using Common.Controls.Cursors.Constants;
using Common.Controls.Cursors.Models;
using Common.DiskModels.UserInterface;
using Common.DiskModels.UserInterface.Elements;
using Common.UserInterface.Enums;
using Engine.DiskModels.Drawing;
using Engine.Graphics.Enum;
using LevelEditor.Controls.Constants;
using LevelEditor.Core.Constants;
using LevelEditor.LevelEditorContent.Images.Manifests;
using LevelEditor.Scenes.Services.Contracts;
using LevelEditor.Spritesheets.Services.Contracts;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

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
			var spritesheetButtonService = gameServices.GetService<ISpritesheetButtonService>();
			var sceneEditService = gameServices.GetService<ISceneEditService>();
			var spritesheetButtons = spritesheetButtonService.GetUiButtonsForSpritesheet("dark_grass_simplified", new Point(32, 32));
			var flattenedButtons = spritesheetButtons?.SelectMany(row => row).ToArray();
			var savedTileMapsRowModel = sceneEditService.GetSavedTileMapUserInterfaceRows();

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
											Elements =
											[
												new UiTextModel
												{
													Name = "Level Editor Label Element",
													HoverCursorName = CommonCursorNames.BasicCursorName,
													Margin = new UiMarginModel
													{
														LeftMargin = 10,
														RightMargin = 10,
													},
													HorizontalSizeType = UiElementSizeType.FitContent,
													VerticalSizeType = UiElementSizeType.FitContent,
													Text = new SimpleTextModel
													{
														TextColor = PalletColors.Hex_BF6F4A,
														FontName = FontNames.MonoBold,
														TextLines =
														[
															new TextLineModel
															{
																IsManualBreak = true,
																Text = "Level Editor"
															}
														]
													},
													Graphic = new SimpleImageModel
													{
														TextureName = "pallet",
														TextureRegion = new TextureRegionModel
														{
															TextureRegionType = TextureRegionType.Fill,
															TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_C7CFDD)
														}
													}
												}
											]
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
                                    Rows =
									[
										new UiRowModel
										{
											Name = "Levels Header",
											ExtendBackgroundToMargin = true,
											Margin = new UiMarginModel
											{
												TopMargin = 10,
												BottomMargin = 10
											},
											ResizeTexture = true,
											BackgroundTexture = new SimpleImageModel
											{
												TextureName = "pallet",
												TextureRegion = new TextureRegionModel
												{
													TextureRegionType = TextureRegionType.Fill,
													TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_C7CFDD)
												}
											},
											HoverCursorName = CommonCursorNames.BasicCursorName,
											HorizontalJustificationType = UiHorizontalJustificationType.Center,
											VerticalJustificationType = UiVerticalJustificationType.Center,
											Elements =
											[
												new UiTextModel
												{
													Name = "Saved Levels Element",
													Text = new SimpleTextModel
													{
														TextColor = PalletColors.Hex_BF6F4A,
														FontName = FontNames.MonoBold,
														TextLines =
														[
															new TextLineModel
															{
																IsManualBreak = true,
																Text = "Saved Levels"
															}
														]
													},
													HorizontalSizeType = UiElementSizeType.FitContent,
													VerticalSizeType = UiElementSizeType.FitContent
												}
											]
										},
										..savedTileMapsRowModel
									]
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
										new UiRowModel
										{
											Name = "Create Level Row",
											ExtendBackgroundToMargin = true,
											Margin = new UiMarginModel
											{
												TopMargin = 20,
											},
											ResizeTexture = true,
											BackgroundTexture = new SimpleImageModel
											{
												TextureName = "pallet",
												TextureRegion = new TextureRegionModel
												{
													TextureRegionType = TextureRegionType.Fill,
													TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_C7CFDD)
												}
											},
											HoverCursorName = CommonCursorNames.BasicCursorName,
											HorizontalJustificationType = UiHorizontalJustificationType.Left,
											VerticalJustificationType = UiVerticalJustificationType.Center,
											Elements =
											[
												new UiTextModel
												{
													Name = "Create Level Label",
													Margin = new UiMarginModel
													{
														LeftMargin = 10,
														RightMargin = 5,
													},
													Text = new SimpleTextModel
													{
														TextColor = PalletColors.Hex_BF6F4A,
														FontName = FontNames.MonoBold,
														TextLines =
														[
															new TextLineModel
															{
																IsManualBreak = true,
																Text = "Create Level"
															}
														]
													},
													HorizontalSizeType = UiElementSizeType.FitContent,
													VerticalSizeType = UiElementSizeType.FitContent
												},
												new UiButtonModel
												{
													Name = "Create Level Button",
													HorizontalSizeType = UiElementSizeType.FitContent,
													VerticalSizeType = UiElementSizeType.FitContent,
													ClickableAreaAnimation = new TriggeredAnimationModel
													{
														CurrentFrameIndex = 0,
														FrameDuration = 500,
														Frames =
														[
															DarkBlueButtonsManifest.UnpressedPlusButton,
															DarkBlueButtonsManifest.PressedPlusButton
														],
														RestingFrameIndex = 0,
													},
													ClickableAreaScaler = new Vector2
													{
														X = 1,
														Y = 1
													},
													ClickEventName = UiEventName.CreateSceneClick
												}
											]
										},
										new UiRowModel
										{
											Name = "Save Level Row",
											ExtendBackgroundToMargin = true,
											Margin = new UiMarginModel
											{
												TopMargin = 20,
											},
											ResizeTexture = true,
											BackgroundTexture = new SimpleImageModel
											{
												TextureName = "pallet",
												TextureRegion = new TextureRegionModel
												{
													TextureRegionType = TextureRegionType.Fill,
													TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_C7CFDD)
												}
											},
											HoverCursorName = CommonCursorNames.BasicCursorName,
											HorizontalJustificationType = UiHorizontalJustificationType.Left,
											VerticalJustificationType = UiVerticalJustificationType.Center,
											Elements =
											[
												new UiTextModel
												{
													Name = "Save Element Label",
													Margin = new UiMarginModel
													{
														LeftMargin = 10,
														RightMargin = 5,
													},
													Text = new SimpleTextModel
													{
														TextColor = PalletColors.Hex_BF6F4A,
														FontName = FontNames.MonoBold,
														TextLines =
														[
															new TextLineModel
															{
																IsManualBreak = true,
																Text = "Save Level"
															}
														]
													},
													HorizontalSizeType = UiElementSizeType.FitContent,
													VerticalSizeType = UiElementSizeType.FitContent
												},
												new UiButtonModel
												{
													Name = "Save Level Button",
													HorizontalSizeType = UiElementSizeType.FitContent,
													VerticalSizeType = UiElementSizeType.FitContent,
													ClickableAreaAnimation = new TriggeredAnimationModel
													{
														CurrentFrameIndex = 0,
														FrameDuration = 500,
														Frames =
														[
															DarkBlueButtonsManifest.UnpressedEnterButton,
															DarkBlueButtonsManifest.PressedEnterButton
														],
														RestingFrameIndex = 0,
													},
													ClickableAreaScaler = new Vector2
													{
														X = 1,
														Y = 1
													},
													ClickEventName = UiEventName.OpenSaveSceneModalClick
												}
											]
										},
                                        new UiRowModel
                                        {
                                            Name = "Unload Level Row",
                                            ExtendBackgroundToMargin = true,
                                            Margin = new UiMarginModel
                                            {
                                                TopMargin = 20,
                                            },
                                            ResizeTexture = true,
                                            BackgroundTexture = new SimpleImageModel
                                            {
                                                TextureName = "pallet",
                                                TextureRegion = new TextureRegionModel
                                                {
                                                    TextureRegionType = TextureRegionType.Fill,
                                                    TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_C7CFDD)
                                                }
                                            },
                                            HoverCursorName = CommonCursorNames.BasicCursorName,
                                            HorizontalJustificationType = UiHorizontalJustificationType.Left,
                                            VerticalJustificationType = UiVerticalJustificationType.Center,
                                            Elements =
                                            [
                                                new UiTextModel
                                                {
                                                    Name = "Unload Level Label",
                                                    Margin = new UiMarginModel
                                                    {
                                                        LeftMargin = 10,
                                                        RightMargin = 5,
                                                    },
                                                    Text = new SimpleTextModel
                                                    {
                                                        TextColor = PalletColors.Hex_BF6F4A,
                                                        FontName = FontNames.MonoBold,
                                                        TextLines =
                                                        [
                                                            new TextLineModel
                                                            {
                                                                IsManualBreak = true,
                                                                Text = "Unload Level"
                                                            }
                                                        ]
                                                    },
                                                    HorizontalSizeType = UiElementSizeType.FitContent,
                                                    VerticalSizeType = UiElementSizeType.FitContent
                                                },
                                                new UiButtonModel
                                                {
                                                    Name = "Unload Level Button",
                                                    HorizontalSizeType = UiElementSizeType.FitContent,
                                                    VerticalSizeType = UiElementSizeType.FitContent,
                                                    ClickableAreaAnimation = new TriggeredAnimationModel
                                                    {
                                                        CurrentFrameIndex = 0,
                                                        FrameDuration = 500,
                                                        Frames =
                                                        [
                                                            DarkBlueButtonsManifest.UnpressedMinusButton,
                                                            DarkBlueButtonsManifest.PressedMinusButton
                                                        ],
                                                        RestingFrameIndex = 0,
                                                    },
                                                    ClickableAreaScaler = new Vector2
                                                    {
                                                        X = 1,
                                                        Y = 1
                                                    },
                                                    ClickEventName = UiEventName.UnloadSceneClick
                                                }
                                            ]
                                        }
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
