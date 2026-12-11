using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Models.Contracts;
using Engine.Physics.Models.SubAreas;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Linq;

namespace Engine.Graphics.Models
{
	/// <summary>
	/// Represents a composite image.
	/// </summary>
	public sealed class CompositeImage : IAmAImage
	{
		/// <summary>
		/// Gets or sets the texture name.
		/// </summary>
		public required string TextureName { get; set; }

		/// <summary>
		/// Gets the dimensions.
		/// </summary>
		public SubArea Dimensions => new()
		{
			Width = this.TextureRegions[0].Sum(e => e.DisplayArea.Width),
			Height = this.TextureRegions.Sum(e => e[0].DisplayArea.Height)
		};

		/// <summary>
		/// Gets or sets the texture.
		/// </summary>
		public required Texture2D Texture { get; set; }

		/// <summary>
		/// Gets or sets the texture regions.
		/// </summary>
		/// <remarks>Each row must be the same width, and each column must be the same height.</remarks>
		public required TextureRegion[][] TextureRegions { get; set; }

		/// <summary>
		/// Sets the draw dimensions.
		/// </summary>
		/// <param name="dimensions">The dimensions.</param>
		public void SetDrawDimensions(SubArea dimensions)
		{
			var topCornersWidth = this.TextureRegions[0][0].DisplayArea.Width + this.TextureRegions[0][^1].DisplayArea.Width;
			var leftCornersHeight = this.TextureRegions[0][0].DisplayArea.Height + this.TextureRegions[^1][0].DisplayArea.Height;
			var middleSetWidth = dimensions.Width - topCornersWidth;
			var middleSetHeight = dimensions.Height - leftCornersHeight;

			if (0 >= middleSetWidth)
			{
				// LOGGING
				middleSetWidth = 0;
			}

			if (0 >= middleSetHeight)
			{
				// LOGGING
				middleSetHeight = 0;
			}

			// Several middle columns or rows share the space left between the corners.
			var middleWidth = middleSetWidth / Math.Max(1, this.TextureRegions[0].Length - 2);
			var middleHeight = middleSetHeight / Math.Max(1, this.TextureRegions.Length - 2);

			for (int row = 0; row < this.TextureRegions.Length; row++)
				for (int column = 1; column < this.TextureRegions[row].Length - 1; column++)
					this.TextureRegions[row][column].DisplayArea.Width = middleWidth;

			for (int row = 1; row < this.TextureRegions.Length - 1; row++)
				for (int column = 0; column < this.TextureRegions[row].Length; column++)
					this.TextureRegions[row][column].DisplayArea.Height = middleHeight;
		}

		/// <summary>
		/// Draws the sub drawable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="coordinates">The coordinates.</param>
		/// <param name="color">The color.</param>
		/// <param name="offset">The offset.</param>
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
					textureRegion.Draw(drawContext.DrawingService, this.Texture, textureRegionOffset + drawCoordinates);
					horizontalRowOffset += textureRegion.DisplayArea.Width;
				}

				verticalRowOffset += textureRegionRow[0].DisplayArea.Height;
			}
		}

		/// <summary>
		/// Converts the object to a serialization model.
		/// </summary>
		/// <returns>The serialization model.</returns>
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

		/// <summary>
		/// Disposes of the draw data texture.
		/// </summary>
		public void Dispose()
		{
			this.Texture?.Dispose();
		}
	}
}
