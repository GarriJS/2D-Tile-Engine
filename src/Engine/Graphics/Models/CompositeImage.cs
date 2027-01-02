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
		/// <summary>
		/// The size the image is drawn at, worked out whenever the texture regions are set or resized.
		/// </summary>
		private readonly SubArea _dimensions = new()
		{
			Width = 0,
			Height = 0,
		};

		/// <summary>
		/// The texture regions.
		/// </summary>
		private TextureRegion[][] _textureRegions = [];

		/// <inheritdoc />
		public required string TextureName { get; set; }

		/// <inheritdoc />
		/// <remarks>
		/// It is worked out when the texture regions are set or resized, not on each read, as culling reads it every frame. It is
		/// the image's own object and follows the image's size, so read it rather than change it, and resize the image only
		/// through <see cref="SetDrawDimensions"/>.
		/// </remarks>
		public SubArea Dimensions { get => this._dimensions; }

		/// <inheritdoc />
		public required Texture2D Texture { get; set; }

		/// <summary>
		/// Gets or sets the texture regions.
		/// </summary>
		/// <remarks>
		/// Each row must be the same width, and each column must be the same height. Resize them only through
		/// <see cref="SetDrawDimensions"/>, so <see cref="Dimensions"/> stays right.
		/// </remarks>
		public required TextureRegion[][] TextureRegions
		{
			get => this._textureRegions;
			set
			{
				this._textureRegions = value;
				this.UpdateDimensions();
			}
		}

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

			this.UpdateDimensions();
		}

		/// <summary>
		/// Works out the size the image is drawn at from its texture regions: the widths of the first row and the heights of the
		/// first column, added up. An image with no regions has no size.
		/// </summary>
		private void UpdateDimensions()
		{
			var width = 0f;
			var height = 0f;

			if ((0 < this._textureRegions.Length) &&
				(0 < this._textureRegions[0].Length))
			{
				foreach (var textureRegion in this._textureRegions[0])
					width += textureRegion.DisplayArea.Width;

				foreach (var textureRegionRow in this._textureRegions)
					height += textureRegionRow[0].DisplayArea.Height;
			}

			this._dimensions.Width = width;
			this._dimensions.Height = height;
		}

		/// <inheritdoc />
		public void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			var drawCoordinates = coordinates + offset;
			var transform = DrawTransform.IDENTITY with
			{
				Tint = color,
			};
			this.Draw(gameTime, drawContext, drawCoordinates, transform);
		}

		/// <inheritdoc />
		public void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, DrawTransform transform)
		{
			var size = this.Dimensions.Size;

			if (true == transform.IsMoveOnly)
			{
				var topLeft = transform.GetTopLeft(coordinates, size);
				this.DrawRegions(drawContext, topLeft, transform.Tint);

				return;
			}

			var verticalRowOffset = 0f;

			foreach (var textureRegionRow in this.TextureRegions)
			{
				var horizontalRowOffset = 0f;

				foreach (var textureRegion in textureRegionRow)
				{
					var regionTopLeft = new Vector2
					{
						X = horizontalRowOffset,
						Y = verticalRowOffset,
					};
					textureRegion.Draw(drawContext, this.Texture, regionTopLeft, size, coordinates, transform);
					horizontalRowOffset += textureRegion.DisplayArea.Width;
				}

				verticalRowOffset += textureRegionRow[0].DisplayArea.Height;
			}
		}

		/// <summary>
		/// Draws every region at its own size and orientation, from the top left.
		/// </summary>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="drawCoordinates">The image's top left.</param>
		/// <param name="color">The color to tint with.</param>
		private void DrawRegions(DrawContext drawContext, Vector2 drawCoordinates, Color color)
		{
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
					textureRegion.Draw(drawContext, this.Texture, textureRegionOffset + drawCoordinates, color);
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
