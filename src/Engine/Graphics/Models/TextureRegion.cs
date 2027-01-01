using Engine.Core.Files.Models.Contracts;
using Engine.DiskModels.Drawing;
using Engine.Graphics.Enums;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Engine.Graphics.Models
{
	/// <summary>
	/// Represents a box cut from a texture, and the area it is drawn into. Its <see cref="TextureRegionMode"/> decides whether
	/// it is drawn as is, stretched or repeated to fill that area.
	/// </summary>
	public sealed class TextureRegion : ICanBeSerialized<TextureRegionModel>
	{
		/// <summary>
		/// Gets or sets the texture region mode.
		/// </summary>
		public required TextureRegionMode TextureRegionMode { get; set; }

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
		/// <remarks>
		/// A tiled region draws only the repeats that overlap <see cref="DrawContext.VisibleArea"/>, so a large tiled area
		/// costs only what is on screen. Simple and filled regions are one draw each and leave culling to their owner.
		/// </remarks>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="texture">The texture.</param>
		/// <param name="drawCoordinates">The draw coordinates.</param>
		/// <param name="color">The color the texture is tinted with. White draws it unchanged.</param>
		public void Draw(DrawContext drawContext, Texture2D texture, Vector2 drawCoordinates, Color color)
		{
			switch (this.TextureRegionMode)
			{
				case TextureRegionMode.Tile:
					this.DrawTiledTextureRegion(drawContext, texture, drawCoordinates, color);

					break;
				case TextureRegionMode.Fill:
					drawContext.DrawingService.Draw(texture, drawCoordinates, this.TextureBox, this.DisplayArea.Size, color);

					break;
				default:
					drawContext.DrawingService.Draw(texture, drawCoordinates, this.TextureBox, color);

					break;
			}
		}

		/// <summary>
		/// Draws the texture box repeated over the display area, with the last column and row cut to fit, skipping the repeats
		/// outside the visible area.
		/// </summary>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="texture">The texture.</param>
		/// <param name="drawCoordinates">The draw coordinates.</param>
		/// <param name="color">The color the texture is tinted with. White draws it unchanged.</param>
		private void DrawTiledTextureRegion(DrawContext drawContext, Texture2D texture, Vector2 drawCoordinates, Color color)
		{
			var tileWidth = this.TextureBox.Width;
			var tileHeight = this.TextureBox.Height;
			var fullColumnCount = (int)(this.DisplayArea.Width / tileWidth);
			var fullRowCount = (int)(this.DisplayArea.Height / tileHeight);
			var lastColumnWidth = (int)(this.DisplayArea.Width % tileWidth);
			var lastRowHeight = (int)(this.DisplayArea.Height % tileHeight);
			var columnCount = (0 < lastColumnWidth) ? fullColumnCount + 1 : fullColumnCount;
			var rowCount = (0 < lastRowHeight) ? fullRowCount + 1 : fullRowCount;
			var firstColumn = 0;
			var lastColumn = columnCount - 1;
			var firstRow = 0;
			var lastRow = rowCount - 1;

			if (drawContext.VisibleArea is Rectangle visibleArea)
			{
				firstColumn = GetFirstVisibleRepeat(drawCoordinates.X, tileWidth, columnCount, visibleArea.Left);
				lastColumn = GetLastVisibleRepeat(drawCoordinates.X, tileWidth, columnCount, visibleArea.Right);
				firstRow = GetFirstVisibleRepeat(drawCoordinates.Y, tileHeight, rowCount, visibleArea.Top);
				lastRow = GetLastVisibleRepeat(drawCoordinates.Y, tileHeight, rowCount, visibleArea.Bottom);
			}

			for (var column = firstColumn; column <= lastColumn; column++)
				for (var row = firstRow; row <= lastRow; row++)
				{
					var sourceBox = new Rectangle
					{
						X = this.TextureBox.X,
						Y = this.TextureBox.Y,
						Width = (column < fullColumnCount) ? tileWidth : lastColumnWidth,
						Height = (row < fullRowCount) ? tileHeight : lastRowHeight,
					};
					var repeatOffset = new Vector2
					{
						X = column * tileWidth,
						Y = row * tileHeight,
					};
					drawContext.DrawingService.Draw(texture, repeatOffset + drawCoordinates, sourceBox, color);
				}
		}

		/// <summary>
		/// Gets the first repeat along one axis that ends after the start of the visible area.
		/// </summary>
		/// <param name="regionStart">Where the region starts along the axis.</param>
		/// <param name="repeatSize">The size of one repeat along the axis.</param>
		/// <param name="repeatCount">The number of repeats along the axis.</param>
		/// <param name="visibleStart">Where the visible area starts along the axis.</param>
		/// <returns>The index of the repeat, or the repeat count when none is visible.</returns>
		private static int GetFirstVisibleRepeat(float regionStart, int repeatSize, int repeatCount, int visibleStart)
		{
			// Clamped before the cast, so a region far off screen cannot overflow the index.
			var repeat = MathF.Floor((visibleStart - regionStart) / repeatSize);
			var result = (int)Math.Clamp(repeat, 0, repeatCount);

			return result;
		}

		/// <summary>
		/// Gets the last repeat along one axis that starts before the end of the visible area.
		/// </summary>
		/// <param name="regionStart">Where the region starts along the axis.</param>
		/// <param name="repeatSize">The size of one repeat along the axis.</param>
		/// <param name="repeatCount">The number of repeats along the axis.</param>
		/// <param name="visibleEnd">Where the visible area ends along the axis, which is outside it.</param>
		/// <returns>The index of the repeat, or -1 when none is visible.</returns>
		private static int GetLastVisibleRepeat(float regionStart, int repeatSize, int repeatCount, int visibleEnd)
		{
			// Clamped before the cast, so a region far off screen cannot overflow the index.
			var repeat = MathF.Ceiling((visibleEnd - regionStart) / repeatSize) - 1;
			var result = (int)Math.Clamp(repeat, -1, repeatCount - 1);

			return result;
		}

		/// <inheritdoc />
		public TextureRegionModel ToModel()
		{
			var subAreaModel = this.DisplayArea.ToModel();
			var result = new TextureRegionModel
			{
				TextureRegionMode = this.TextureRegionMode,
				TextureBox = this.TextureBox,
				DisplayArea = subAreaModel
			};

			return result;
		}
	}
}
