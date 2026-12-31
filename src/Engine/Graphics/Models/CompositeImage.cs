using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Models.Contracts;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Linq;

namespace Engine.Graphics.Models
{
	/// <summary>
	/// Represents an image built from a grid of texture regions, such as a nine-slice panel, that can be drawn at any size
	/// without stretching its corners.
	/// </summary>
	public sealed class CompositeImage : IAmAImage
	{
		/// <inheritdoc />
		public required string TextureName { get; set; }

		/// <inheritdoc />
		public SubArea Dimensions
		{
			get => new()
			{
				Width = this.TextureRegions[0].Sum(e => e.DisplayArea.Width),
				Height = this.TextureRegions.Sum(e => e[0].DisplayArea.Height)
			};
		}

		/// <inheritdoc />
		public required Texture2D Texture { get; set; }

		/// <summary>
		/// Gets or sets the texture regions.
		/// </summary>
		/// <remarks>Each row must be the same width, and each column must be the same height.</remarks>
		public required TextureRegion[][] TextureRegions { get; set; }

		/// <inheritdoc />
		/// <remarks>
		/// The corners keep their size and the middle columns and rows stretch to fill the rest. A size smaller than the corners
		/// leaves no room for the middle, so the image is drawn at the size of its corners. That is expected while a container
		/// shrinks, which is why it is not logged.
		/// </remarks>
		public void SetDrawDimensions(SubArea dimensions)
		{
			var topCornersWidth = this.TextureRegions[0][0].DisplayArea.Width + this.TextureRegions[0][^1].DisplayArea.Width;
			var leftCornersHeight = this.TextureRegions[0][0].DisplayArea.Height + this.TextureRegions[^1][0].DisplayArea.Height;
			var middleSetWidth = Math.Max(0, dimensions.Width - topCornersWidth);
			var middleSetHeight = Math.Max(0, dimensions.Height - leftCornersHeight);

			// Several middle columns or rows share the space left between the corners.
			var middleWidth = middleSetWidth / Math.Max(1, this.TextureRegions[0].Length - 2);
			var middleHeight = middleSetHeight / Math.Max(1, this.TextureRegions.Length - 2);

			for (var row = 0; row < this.TextureRegions.Length; row++)
				for (var column = 1; column < this.TextureRegions[row].Length - 1; column++)
					this.TextureRegions[row][column].DisplayArea.Width = middleWidth;

			for (var row = 1; row < this.TextureRegions.Length - 1; row++)
				for (var column = 0; column < this.TextureRegions[row].Length; column++)
					this.TextureRegions[row][column].DisplayArea.Height = middleHeight;
		}

		/// <inheritdoc />
		public void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			var drawCoordinates = coordinates + offset;
			var verticalRowOffset = 0f;

			foreach (var textureRegionRow in this.TextureRegions)
			{
				var horizontalRowOffset = 0f;

				foreach (var textureRegion in textureRegionRow)
				{
					var textureRegionOffset = new Vector2
					{
						X = horizontalRowOffset,
						Y = verticalRowOffset
					};
					textureRegion.Draw(drawContext.DrawingService, this.Texture, textureRegionOffset + drawCoordinates, color);
					horizontalRowOffset += textureRegion.DisplayArea.Width;
				}

				verticalRowOffset += textureRegionRow[0].DisplayArea.Height;
			}
		}

		/// <inheritdoc />
		public GraphicBaseModel ToModel()
		{
			var textureRegionModels = this.TextureRegions.Select(e => e.Select(r => r.ToModel())
																	   .ToArray())
														 .ToArray();
			var result = new CompositeImageModel
			{
				TextureName = this.TextureName,
				TextureRegions = textureRegionModels
			};

			return result;
		}
	}
}
