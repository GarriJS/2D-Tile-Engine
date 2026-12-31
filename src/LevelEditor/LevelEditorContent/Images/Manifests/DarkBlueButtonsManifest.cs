using Engine.DiskModels.Drawing;
using Engine.DiskModels.Physics;
using Engine.Graphics.Enums;
using Microsoft.Xna.Framework;

namespace LevelEditor.LevelEditorContent.Images.Manifests
{
	/// <summary>
	/// Contains where each button sits in the dark blue buttons spritesheet, as ready-made image models for the user
	/// interface.
	/// </summary>
	public static class DarkBlueButtonsManifest
	{
		/// <summary>
		/// Gets the button width.
		/// </summary>
		public const int ButtonWidth = 64;

		/// <summary>
		/// Gets the button height.
		/// </summary>
		public const int ButtonHeight = 64;

		/// <summary>
		/// Creates the textureRegions model.
		/// </summary>
		/// <param name="x">The x value.</param>
		/// <param name="y">The y value.</param>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		/// <returns>The textureRegions model.</returns>
		private static SimpleImageModel Create(int x, int y, int width = ButtonWidth, int height = ButtonHeight) => new()
		{
			TextureName = SpritesheetName,
			TextureRegion = new TextureRegionModel
			{
				TextureRegionType = TextureRegionType.Simple,
				TextureBox = new Rectangle
				{
					X = x,
					Y = y,
					Width = width,
					Height = height
				}
			}
		};

		/// <summary>
		/// Gets the spritesheet name.
		/// </summary>
		public static string SpritesheetName { get; } = "dark_blue_buttons";

		/// <summary>
		/// Gets the unpressed composite empty button.
		/// </summary>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		/// <returns>The composite image model.</returns>
		public static CompositeImageModel GetUnpressedCompositeEmptyButton(int width, int height)
		{
			const int cornerLength = 7;
			const int edgeLength = 50;

			TextureRegionModel[][] textureRegions =
			[
				[
					new TextureRegionModel{ TextureRegionType = TextureRegionType.Fill, TextureBox = new Rectangle(0, 0, cornerLength, cornerLength), DisplayArea = new SubAreaModel{ Width = cornerLength, Height = cornerLength } },
					new TextureRegionModel{ TextureRegionType = TextureRegionType.Fill, TextureBox = new Rectangle(cornerLength, 0, edgeLength, cornerLength), DisplayArea = new SubAreaModel{ Width = width, Height = cornerLength } },
					new TextureRegionModel{ TextureRegionType = TextureRegionType.Fill, TextureBox = new Rectangle(edgeLength + cornerLength, 0, cornerLength, cornerLength), DisplayArea = new SubAreaModel{ Width = cornerLength, Height = cornerLength} }
				],
				[
					new TextureRegionModel{ TextureRegionType = TextureRegionType.Fill, TextureBox = new Rectangle(0, cornerLength, cornerLength, edgeLength), DisplayArea = new SubAreaModel{ Width = cornerLength, Height = height } } ,
					new TextureRegionModel{ TextureRegionType = TextureRegionType.Fill, TextureBox = new Rectangle(cornerLength, cornerLength, edgeLength, edgeLength), DisplayArea = new SubAreaModel{ Width = width, Height = height } } ,
					new TextureRegionModel{ TextureRegionType = TextureRegionType.Fill, TextureBox = new Rectangle(edgeLength + cornerLength, cornerLength, cornerLength, edgeLength), DisplayArea = new SubAreaModel{ Width = cornerLength, Height = height } }
				],
				[
					new TextureRegionModel{ TextureRegionType = TextureRegionType.Fill, TextureBox = new Rectangle(0, edgeLength + cornerLength, cornerLength, cornerLength), DisplayArea = new SubAreaModel{ Width = cornerLength, Height = cornerLength } } ,
					new TextureRegionModel{ TextureRegionType = TextureRegionType.Fill, TextureBox = new Rectangle(cornerLength, edgeLength + cornerLength, edgeLength, cornerLength), DisplayArea = new SubAreaModel{ Width = width, Height = cornerLength } } ,
					new TextureRegionModel{ TextureRegionType = TextureRegionType.Fill, TextureBox = new Rectangle(edgeLength + cornerLength, edgeLength + cornerLength, cornerLength, cornerLength), DisplayArea = new SubAreaModel{ Width = cornerLength, Height = cornerLength }	 }
				]
			];

			var result = new CompositeImageModel
			{
				TextureName = SpritesheetName,
				TextureRegions = textureRegions,
			};

			return result;
		}

		/// <summary>
		/// Gets the pressed composite empty button.
		/// </summary>
		/// <param name="width">The width.</param>
		/// <param name="height">The height.</param>
		/// <returns>The composite image model.</returns>
		public static CompositeImageModel GetPressedCompositeEmptyButton(int width, int height)
		{
			const int cornerLength = 7;
			const int edgeLength = 50;

			TextureRegionModel[][] textureRegions =
			[
				[
					new TextureRegionModel{ TextureRegionType = TextureRegionType.Fill, TextureBox = new Rectangle(64, 0, cornerLength, cornerLength), DisplayArea = new SubAreaModel{ Width = cornerLength, Height = cornerLength } },
					new TextureRegionModel{ TextureRegionType = TextureRegionType.Fill, TextureBox = new Rectangle(64 + cornerLength, 0, edgeLength, cornerLength), DisplayArea = new SubAreaModel{ Width = width, Height = cornerLength } },
					new TextureRegionModel{ TextureRegionType = TextureRegionType.Fill, TextureBox = new Rectangle(64 + edgeLength + cornerLength, 0, cornerLength, cornerLength), DisplayArea = new SubAreaModel{ Width = cornerLength, Height = cornerLength} }
				],
				[
					new TextureRegionModel{ TextureRegionType = TextureRegionType.Fill, TextureBox = new Rectangle(64, cornerLength, cornerLength, edgeLength), DisplayArea = new SubAreaModel{ Width = cornerLength, Height = height } } ,
					new TextureRegionModel{ TextureRegionType = TextureRegionType.Fill, TextureBox = new Rectangle(64 + cornerLength, cornerLength, edgeLength, edgeLength), DisplayArea = new SubAreaModel{ Width = width, Height = height } } ,
					new TextureRegionModel{ TextureRegionType = TextureRegionType.Fill, TextureBox = new Rectangle(64 + edgeLength + cornerLength, cornerLength, cornerLength, edgeLength), DisplayArea = new SubAreaModel{ Width = cornerLength, Height = height } }
				],
				[
					new TextureRegionModel{ TextureRegionType = TextureRegionType.Fill, TextureBox = new Rectangle(64, edgeLength + cornerLength, cornerLength, cornerLength), DisplayArea = new SubAreaModel{ Width = cornerLength, Height = cornerLength } } ,
					new TextureRegionModel{ TextureRegionType = TextureRegionType.Fill, TextureBox = new Rectangle(64 + cornerLength, edgeLength + cornerLength, edgeLength, cornerLength), DisplayArea = new SubAreaModel{ Width = width, Height = cornerLength } } ,
					new TextureRegionModel{ TextureRegionType = TextureRegionType.Fill, TextureBox = new Rectangle(64 + edgeLength + cornerLength, edgeLength + cornerLength, cornerLength, cornerLength), DisplayArea = new SubAreaModel{ Width = cornerLength, Height = cornerLength }  }
				]
			];

			var result = new CompositeImageModel
			{
				TextureName = SpritesheetName,
				TextureRegions = textureRegions,
			};

			return result;
		}

		/// <summary>
		/// Gets the unpressed empty button textureRegions model.
		/// </summary>
		public static SimpleImageModel UnpressedEmptyButton { get => Create(0, 0); }

		/// <summary>
		/// Gets the pressed empty button textureRegions model.
		/// </summary>
		public static SimpleImageModel PressedEmptyButton { get => Create(64, 0); }

		/// <summary>
		/// Gets the unpressed enter button textureRegions model.
		/// </summary>
		public static SimpleImageModel UnpressedEnterButton { get => Create(0, 64); }

		/// <summary>
		/// Gets the pressed enter button textureRegions model.
		/// </summary>
		public static SimpleImageModel PressedEnterButton { get => Create(64, 64); }

		/// <summary>
		/// Gets the unpressed tab button textureRegions model.
		/// </summary>
		public static SimpleImageModel UnpressedTabButton { get => Create(0, 128); }

		/// <summary>
		/// Gets the pressed tab button textureRegions model.
		/// </summary>
		public static SimpleImageModel PressedTabButton { get => Create(64, 128); }

		/// <summary>
		/// Gets the unpressed plus button textureRegions model.
		/// </summary>
		public static SimpleImageModel UnpressedPlusButton { get => Create(0, 192); }

		/// <summary>
		/// Gets the pressed plus button textureRegions model.
		/// </summary>
		public static SimpleImageModel PressedPlusButton { get => Create(64, 192); }

		/// <summary>
		/// Gets the unpressed minus button textureRegions model.
		/// </summary>
		public static SimpleImageModel UnpressedMinusButton { get => Create(0, 256); }

		/// <summary>
		/// Gets the pressed minus button textureRegions model.
		/// </summary>
		public static SimpleImageModel PressedMinusButton { get => Create(64, 256); }
	}
}
