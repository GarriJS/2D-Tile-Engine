using BaseContent.BaseContentConstants.Fonts;
using BaseContent.BaseContentConstants.Images;
using Common.DiskModels.UserInterface;
using Common.DiskModels.UserInterface.Elements;
using Common.UserInterface.Enums;
using Engine.DiskModels.Drawing;
using Engine.Graphics.Enum;
using Microsoft.Xna.Framework;

namespace UserInterfaceTests.UiZoneJustificationTests
{
	/// <summary>
	/// Contains tests for top, bottom, left, and right justifications.
	/// </summary>
	static public class CornerTests
	{
		/// <summary>
		/// Gets the first corners test. 
		/// This tests that top, bottom, left, and right justifications are working.
		/// A blue square should appear in the four screen zone corners, and in each one a dark gray square should appear in the corner of the screen.
		/// Inside the dark gray square should be a purple square, and inside the purple square should be a light gray square.
		/// Inside the light gray square should be text describing the corner its in.
		/// </summary>
		/// <returns>The first corners test.</returns>
		static public UiGroupModel GetCornersTest1()
		{
			var zones = GetCornersTest1Zones();
			var result = new UiGroupModel
			{
				Name = "CornersTest1",
				VisibilityGroupId = 1,
				MakeVisible = true,
				Zones = zones
			};
		
			return result;
		}

		/// <summary>
		/// Gets the corner tests 1 zones.
		/// </summary>
		/// <returns>The corner tests 1 zones.</returns>
		private static UiZoneModel[] GetCornersTest1Zones()
		{
			UiZoneModel[] result =
			[
				new UiZoneModel
				{
					Name = "TopLeftZone",
					ResizeTexture = true,
					VerticalJustificationType = UiVerticalJustificationType.Top,
					UiZonePositionType = UiZonePositionType.Row1Col1,
					BackgroundTexture = new SimpleImageModel
					{
						TextureName = "pallet",
						TextureRegion = new TextureRegionModel
						{
							TextureRegionType = TextureRegionType.Fill,
							TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_00396D)
						}
					},
					Blocks =
					[
						new UiBlockModel
						{
							Name = "TopLeftZone",
							ResizeTexture = true,
							HorizontalJustificationType = UiHorizontalJustificationType.Left,
							VerticalJustificationType = UiVerticalJustificationType.Top,
							BackgroundTexture = new SimpleImageModel
							{
								TextureName = "pallet",
								TextureRegion = new TextureRegionModel
								{
									TextureRegionType = TextureRegionType.Fill,
									TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_5D5D5D)
								}
							},
							Rows =
							[
								new UiRowModel
								{
									Name = "TopLeftRow",
									ResizeTexture = true,
									Margin = new UiMarginModel
									{
										TopMargin = 5,
										BottomMargin = 5,
										LeftMargin = 5,
										RightMargin = 5
									},
									HorizontalJustificationType = UiHorizontalJustificationType.Left,
									VerticalJustificationType = UiVerticalJustificationType.Top,
									BackgroundTexture = new SimpleImageModel
									{
										TextureName = "pallet",
										TextureRegion = new TextureRegionModel
										{
											TextureRegionType = TextureRegionType.Fill,
											TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_622461)
										}
									},
									Elements =
									[
										new UiTextModel
										{ 
											Name = "TopLeftElement",
											ResizeTexture = true,
											HorizontalSizeType = UiElementSizeType.Large,
											VerticalSizeType = UiElementSizeType.Medium,
											Margin = new UiMarginModel
											{
												TopMargin = 5,
												BottomMargin = 5,
												LeftMargin = 5,
												RightMargin = 5
											},
											Graphic = new SimpleImageModel
											{
												TextureName = "pallet",
												TextureRegion = new TextureRegionModel
												{
													TextureRegionType = TextureRegionType.Fill,
													TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_858585)
												}
											},
											Text = new SimpleTextModel
                                            { 
												TextLines =
												[
													new TextLineModel
													{
														IsManualBreak = true,
														Text = "Top Left"
													}
												],
												TextColor = Color.Black,
												FontName = FontNames.MonoBold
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
					Name = "TopRightZone",
					ResizeTexture = true,
					VerticalJustificationType = UiVerticalJustificationType.Top,
					UiZonePositionType = UiZonePositionType.Row1Col4,
					BackgroundTexture = new SimpleImageModel
					{
						TextureName = "pallet",
						TextureRegion = new TextureRegionModel
						{
							TextureRegionType = TextureRegionType.Fill,
							TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_00396D)
						}
					},
					Blocks =
					[
						new UiBlockModel
						{
							Name = "TopRightBlock",
							ResizeTexture = true,
							HorizontalJustificationType = UiHorizontalJustificationType.Right,
							VerticalJustificationType = UiVerticalJustificationType.Top,
							BackgroundTexture = new SimpleImageModel
							{
								TextureName = "pallet",
								TextureRegion = new TextureRegionModel
								{
									TextureRegionType = TextureRegionType.Fill,
									TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_5D5D5D)
								}
							},
							Rows =
							[
								new UiRowModel
								{
									Name = "TopRightRow",
									ResizeTexture = true,
									Margin = new UiMarginModel
									{
										TopMargin = 5,
										BottomMargin = 5,
										LeftMargin = 5,
										RightMargin = 5
									},
									HorizontalJustificationType = UiHorizontalJustificationType.Right,
									VerticalJustificationType = UiVerticalJustificationType.Top,
									BackgroundTexture = new SimpleImageModel
									{
										TextureName = "pallet",
										TextureRegion = new TextureRegionModel
										{
											TextureRegionType = TextureRegionType.Fill,
											TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_622461)
										}
									},
									Elements =
									[
										new UiTextModel
										{
											Name = "TopRightElement",
											ResizeTexture = true,
											HorizontalSizeType = UiElementSizeType.Large,
											VerticalSizeType = UiElementSizeType.Medium,
											Margin = new UiMarginModel
											{
												TopMargin = 5,
												BottomMargin = 5,
												LeftMargin = 5,
												RightMargin = 5
											},
											Graphic = new SimpleImageModel
											{
												TextureName = "pallet",
												TextureRegion = new TextureRegionModel
												{
													TextureRegionType = TextureRegionType.Fill,
													TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_858585)
												}
											},
											Text = new SimpleTextModel
                                            {
												TextLines =
												[
													new TextLineModel
													{
														IsManualBreak = true,
														Text = "Top Right"
													}
												],
												TextColor = Color.Black,
												FontName = FontNames.MonoBold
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
					Name = "BottomRightZone",
					ResizeTexture = true,
					VerticalJustificationType = UiVerticalJustificationType.Bottom,
					UiZonePositionType = UiZonePositionType.Row3Col4,
					BackgroundTexture = new SimpleImageModel
					{
						TextureName = "pallet",
						TextureRegion = new TextureRegionModel
						{
							TextureRegionType = TextureRegionType.Fill,
							TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_00396D)
						}
					},
					Blocks =
					[
						new UiBlockModel
						{
							Name = "BottomRightBlock",
							ResizeTexture = true,
							HorizontalJustificationType = UiHorizontalJustificationType.Right,
							VerticalJustificationType = UiVerticalJustificationType.Bottom,
							BackgroundTexture = new SimpleImageModel
							{
								TextureName = "pallet",
								TextureRegion = new TextureRegionModel
								{
									TextureRegionType = TextureRegionType.Fill,
									TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_5D5D5D)
								}
							},
							Rows =
							[
								new UiRowModel
								{
									Name = "BottomRightRow",
									ResizeTexture = true,
									Margin = new UiMarginModel
									{
										TopMargin = 5,
										BottomMargin = 5,
										LeftMargin = 5,
										RightMargin = 5
									},
									HorizontalJustificationType = UiHorizontalJustificationType.Right,
									VerticalJustificationType = UiVerticalJustificationType.Bottom,
									BackgroundTexture = new SimpleImageModel
									{
										TextureName = "pallet",
										TextureRegion = new TextureRegionModel
										{
											TextureRegionType = TextureRegionType.Fill,
											TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_622461)
										}
									},
									Elements =
									[
										new UiTextModel
										{
											Name = "BottomRightElement",
											ResizeTexture = true,
											HorizontalSizeType = UiElementSizeType.Large,
											VerticalSizeType = UiElementSizeType.Medium,
											Margin = new UiMarginModel
											{
												TopMargin = 5,
												BottomMargin = 5,
												LeftMargin = 5,
												RightMargin = 5
											},
											Graphic = new SimpleImageModel
											{
												TextureName = "pallet",
												TextureRegion = new TextureRegionModel
												{
													TextureRegionType = TextureRegionType.Fill,
													TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_858585)
												}
											},
											Text = new SimpleTextModel
                                            {
												TextLines =
												[
													new TextLineModel
													{
														IsManualBreak = true,
														Text = "Bottom Right"
													}
												],
												TextColor = Color.Black,
												FontName = FontNames.MonoBold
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
					Name = "BottomLeftZone",
					ResizeTexture = true,
					VerticalJustificationType = UiVerticalJustificationType.Bottom,
					UiZonePositionType = UiZonePositionType.Row3Col1,
					BackgroundTexture = new SimpleImageModel
					{
						TextureName = "pallet",
						TextureRegion = new TextureRegionModel
						{
							TextureRegionType = TextureRegionType.Fill,
							TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_00396D)
						}
					},
					Blocks =
					[
						new UiBlockModel
						{
							Name = "BottomLeftBLock",
							ResizeTexture = true,
							HorizontalJustificationType = UiHorizontalJustificationType.Left,
							VerticalJustificationType = UiVerticalJustificationType.Bottom,
							BackgroundTexture = new SimpleImageModel
							{
								TextureName = "pallet",
								TextureRegion = new TextureRegionModel
								{
									TextureRegionType = TextureRegionType.Fill,
									TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_5D5D5D)
								}
							},
							Rows =
							[
								new UiRowModel
								{
									Name = "BottomLeftRow",
									ResizeTexture = true,
									Margin = new UiMarginModel
									{
										TopMargin = 5,
										BottomMargin = 5,
										LeftMargin = 5,
										RightMargin = 5
									},
									HorizontalJustificationType = UiHorizontalJustificationType.Left,
									VerticalJustificationType = UiVerticalJustificationType.Bottom,
									BackgroundTexture = new SimpleImageModel
									{
										TextureName = "pallet",
										TextureRegion = new TextureRegionModel
										{
											TextureRegionType = TextureRegionType.Fill,
											TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_622461)
										}
									},
									Elements =
									[
										new UiTextModel
										{
											Name = "BottomLeftElement",
											ResizeTexture = true,
											HorizontalSizeType = UiElementSizeType.Large,
											VerticalSizeType = UiElementSizeType.Medium,
											Margin = new UiMarginModel
											{
												TopMargin = 5,
												BottomMargin = 5,
												LeftMargin = 5,
												RightMargin = 5
											},
											Graphic = new SimpleImageModel
											{
												TextureName = "pallet",
												TextureRegion = new TextureRegionModel
												{
													TextureRegionType = TextureRegionType.Fill,
													TextureBox = PalletColorToTextureBoxHelper.GetPalletColorTextureBox(PalletColors.Hex_858585)
												}
											},
											Text = new SimpleTextModel
                                            {
												TextLines =
												[
													new TextLineModel
													{
														IsManualBreak = true,
														Text = "Bottom Left"
													}
												],
												TextColor = Color.Black,
												FontName = FontNames.MonoBold
											}
										}
									]
								}
							]
						}
					]
				},
			]; 
			
			return result;
		}

	}
}
