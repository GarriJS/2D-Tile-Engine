using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Drawing;
using Engine.Graphics.Enums;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.Graphics.Models
{
	/// <summary>
	/// Represents a box cut from a texture, and the area it is drawn into. Its <see cref="TextureRegionType"/> decides whether
	/// it is drawn as is, stretched or repeated to fill that area.
	/// </summary>
	public sealed class TextureRegion : ICanBeSerialized<TextureRegionModel>
	{
		/// <summary>
		/// Gets or sets the texture region type.
		/// </summary>
		public required TextureRegionType TextureRegionType { get; set; }

		/// <summary>
		/// Gets or sets the texture box.
		/// </summary>
		public required Rectangle TextureBox { get; set; }

		/// <summary>
		/// Gets or sets the display area.
		/// </summary>
		public required SubArea DisplayArea { get; set; }

		/// <summary>
		/// Draws the texture region.
		/// </summary>
		/// <param name="drawingService">The drawing service.</param>
		/// <param name="texture">The texture.</param>
		/// <param name="drawCoordinates">The draw coordinates.</param>
		/// <param name="color">The color the texture is tinted with. White draws it unchanged.</param>
		public void Draw(IDrawingService drawingService, Texture2D texture, Vector2 drawCoordinates, Color color)
		{
			switch (this.TextureRegionType)
			{
				case TextureRegionType.Tile:
					this.DrawTiledTextureRegion(drawingService, texture, drawCoordinates, color);

					break;
				case TextureRegionType.Fill:
					this.DrawFilledTextureRegion(drawingService, texture, drawCoordinates, color);

					break;
				default:
					drawingService.Draw(texture, drawCoordinates, this.TextureBox, color);

					break;
			}
		}

		/// <summary>
		/// Draws the filled texture region.
		/// </summary>
		/// <param name="drawingService">The drawing service.</param>
		/// <param name="texture">The texture.</param>
		/// <param name="drawCoordinates">The draw coordinates.</param>
		/// <param name="color">The color the texture is tinted with. White draws it unchanged.</param>
		private void DrawFilledTextureRegion(IDrawingService drawingService, Texture2D texture, Vector2 drawCoordinates, Color color)
		{
			drawingService.Draw(texture, drawCoordinates, this.TextureBox, this.DisplayArea.Size, color);
		}

		/// <summary>
		/// Draws the tiled texture region.
		/// </summary>
		/// <param name="drawingService">The drawing service.</param>
		/// <param name="texture">The texture.</param>
		/// <param name="drawCoordinates">The draw coordinates.</param>
		/// <param name="color">The color the texture is tinted with. White draws it unchanged.</param>
		private void DrawTiledTextureRegion(IDrawingService drawingService, Texture2D texture, Vector2 drawCoordinates, Color color)
		{
			var horizontalRepeats = (int)(this.DisplayArea.Width / this.TextureBox.Width);
			var verticalRepeats = (int)(this.DisplayArea.Height / this.TextureBox.Height);
			var remainderX = (int)(this.DisplayArea.Width % this.TextureBox.Width);
			var remainderY = (int)(this.DisplayArea.Height % this.TextureBox.Height);

			for (var x = 0; x < horizontalRepeats; x++)
				for (var y = 0; y < verticalRepeats; y++)
				{
					var repeatOffset = new Vector2
					{
						X = x * this.TextureBox.Width,
						Y = y * this.TextureBox.Height,
					};
					drawingService.Draw(texture, repeatOffset + drawCoordinates, this.TextureBox, color);
				}

			if (0 < remainderX)
			{
				var remainderBox = new Rectangle
				{
					X = this.TextureBox.X,
					Y = this.TextureBox.Y,
					Width = remainderX,
					Height = this.TextureBox.Height,
				};

				for (var y = 0; y < verticalRepeats; y++)
				{
					var repeatOffset = new Vector2
					{
						X = horizontalRepeats * this.TextureBox.Width,
						Y = y * this.TextureBox.Height,
					};
					drawingService.Draw(texture, repeatOffset + drawCoordinates, remainderBox, color);
				}
			}

			if (0 < remainderY)
			{
				var remainderBox = new Rectangle
				{
					X = this.TextureBox.X,
					Y = this.TextureBox.Y,
					Width = this.TextureBox.Width,
					Height = remainderY,
				};

				for (var x = 0; x < horizontalRepeats; x++)
				{
					var repeatOffset = new Vector2
					{
						X = x * this.TextureBox.Width,
						Y = verticalRepeats * this.TextureBox.Height,
					};
					drawingService.Draw(texture, repeatOffset + drawCoordinates, remainderBox, color);
				}
			}

			if ((0 < remainderX) &&
				(0 < remainderY))
			{
				var remainderBox = new Rectangle
				{
					X = this.TextureBox.X,
					Y = this.TextureBox.Y,
					Width = remainderX,
					Height = remainderY,
				};
				var repeatOffset = new Vector2
				{
					X = horizontalRepeats * this.TextureBox.Width,
					Y = verticalRepeats * this.TextureBox.Height,
				};
				drawingService.Draw(texture, repeatOffset + drawCoordinates, remainderBox, color);
			}
		}

		/// <inheritdoc />
		public TextureRegionModel ToModel()
		{
			var subAreaModel = this.DisplayArea.ToModel();
			var result = new TextureRegionModel
			{
				TextureRegionType = this.TextureRegionType,
				TextureBox = this.TextureBox,
				DisplayArea = subAreaModel
			};

			return result;
		}
	}
}
