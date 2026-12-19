using Engine.Cameras.Models;
using Engine.Graphics.Models.Contracts;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;
using System;

namespace LevelEditor.Scenes.Models
{
	/// <summary>
	/// Represents a grid drawn behind the cursor across everything the camera sees. It is drawn in the world, so it pans, zooms and
	/// turns with the tiles.
	/// </summary>
	/// <remarks>
	/// Each draw, the graphic is resized to cover the camera's visible area, then drawn from a corner on the world's grid, so the
	/// pattern always lines up with the world's origin.
	/// </remarks>
	public sealed class GridBackground : IAmDrawable
	{
		/// <summary>
		/// The size the graphic is drawn at, kept to avoid a new one each draw.
		/// </summary>
		private readonly SubArea _dimensions = new()
		{
			Width = 0,
			Height = 0,
		};

		/// <inheritdoc />
		public required int DrawLayer { get; set; }

		/// <summary>
		/// Gets or sets the camera, whose visible area the grid covers.
		/// </summary>
		public required Camera Camera { get; set; }

		/// <summary>
		/// Gets or sets the graphic, which should repeat to fill the size it is drawn at, such as a tiled texture region.
		/// </summary>
		public required IAmAGraphic Graphic { get; set; }

		/// <summary>
		/// Gets or sets the world distance after which the graphic's pattern repeats, such as the width of its texture.
		/// </summary>
		public required int PatternSize { get; set; }

		/// <inheritdoc />
		public void Draw(GameTime gameTime, DrawContext drawContext)
		{
			var visibleArea = this.Camera.VisibleArea;
			var left = this.RoundDownToPattern(visibleArea.Left);
			var top = this.RoundDownToPattern(visibleArea.Top);
			var right = this.RoundUpToPattern(visibleArea.Right);
			var bottom = this.RoundUpToPattern(visibleArea.Bottom);
			this._dimensions.Width = right - left;
			this._dimensions.Height = bottom - top;
			this.Graphic.SetDrawDimensions(this._dimensions);
			var coordinates = new Vector2
			{
				X = left,
				Y = top,
			};
			this.Graphic.Draw(gameTime, drawContext, coordinates, Color.White);
		}

		/// <summary>
		/// Rounds a world coordinate down to a multiple of the pattern size.
		/// </summary>
		/// <param name="coordinate">The coordinate.</param>
		/// <returns>The largest multiple of the pattern size that is not more than the coordinate.</returns>
		private int RoundDownToPattern(int coordinate)
		{
			var patterns = (int)MathF.Floor(coordinate / (float)this.PatternSize);
			var result = patterns * this.PatternSize;

			return result;
		}

		/// <summary>
		/// Rounds a world coordinate up to a multiple of the pattern size.
		/// </summary>
		/// <param name="coordinate">The coordinate.</param>
		/// <returns>The smallest multiple of the pattern size that is not less than the coordinate.</returns>
		private int RoundUpToPattern(int coordinate)
		{
			var patterns = (int)MathF.Ceiling(coordinate / (float)this.PatternSize);
			var result = patterns * this.PatternSize;

			return result;
		}
	}
}
