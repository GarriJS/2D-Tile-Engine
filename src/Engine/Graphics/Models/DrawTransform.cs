using Engine.Core.Files.Models.Contracts;
using Engine.DiskModels.Drawing;
using Engine.Monogame;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Engine.Graphics.Models
{
	/// <summary>
	/// Represents how a graphic is drawn: rotated, scaled and flipped around an origin, and tinted. Start from
	/// <see cref="IDENTITY"/> and change what is needed, such as <c>DrawTransform.IDENTITY with { Rotation = angle }</c>.
	/// </summary>
	/// <remarks>
	/// The graphic is first flipped within its own bounds, then scaled and rotated around the origin, and the origin is drawn
	/// at the coordinates given. A graphic that isn't rotated is still drawn in whole pixels, so only rotation blurs edges.
	/// </remarks>
	public readonly struct DrawTransform : ICanBeSerialized<DrawTransformModel>
	{
		/// <summary>
		/// Gets the transform that draws a graphic as it is: not rotated, scaled or flipped, with its top left at the
		/// coordinates, in white.
		/// </summary>
		public static DrawTransform IDENTITY { get; } = new DrawTransform
		{
			Rotation = 0,
			Scale = Vector2.One,
			Origin = Vector2.Zero,
			FlipHorizontally = false,
			FlipVertically = false,
			Tint = Color.White,
		};

		/// <summary>
		/// Gets the rotation around the origin, in radians, clockwise on screen.
		/// </summary>
		public required float Rotation { get; init; }

		/// <summary>
		/// Gets the horizontal and vertical scale around the origin, where 1 is the graphic's own size. Both must be above 0;
		/// use the flips to mirror.
		/// </summary>
		public required Vector2 Scale { get; init; }

		/// <summary>
		/// Gets the point the graphic turns and scales around, which is drawn at the coordinates, as a share of the graphic's
		/// size: (0, 0) is the top left, (0.5, 0.5) the center and (0.5, 1) the middle of the bottom edge.
		/// </summary>
		public required Vector2 Origin { get; init; }

		/// <summary>
		/// Gets a value indicating whether the graphic is mirrored left to right, within its own bounds.
		/// </summary>
		public required bool FlipHorizontally { get; init; }

		/// <summary>
		/// Gets a value indicating whether the graphic is mirrored top to bottom, within its own bounds.
		/// </summary>
		public required bool FlipVertically { get; init; }

		/// <summary>
		/// Gets the color to tint with. White draws the graphic unchanged, and <c>Color.White * 0.5f</c> draws it half see-through.
		/// </summary>
		public required Color Tint { get; init; }

		/// <summary>
		/// Gets a value indicating whether the transform is only an origin and a tint, so the graphic is drawn at its own size
		/// and orientation.
		/// </summary>
		public bool IsMoveOnly { get => (0 == this.Rotation) && (Vector2.One == this.Scale) && (false == this.FlipHorizontally) && (false == this.FlipVertically); }

		/// <summary>
		/// Gets the flips as MonoGame's sprite effects.
		/// </summary>
		public SpriteEffects Effects
		{
			get => (true == this.FlipHorizontally ? SpriteEffects.FlipHorizontally : SpriteEffects.None) |
				   (true == this.FlipVertically ? SpriteEffects.FlipVertically : SpriteEffects.None);
		}

		/// <summary>
		/// Gets the top left corner of a graphic drawn with this transform, when <see cref="IsMoveOnly"/>.
		/// </summary>
		/// <param name="coordinates">The coordinates the origin is drawn at.</param>
		/// <param name="size">The graphic's size.</param>
		/// <returns>The top left corner.</returns>
		public Vector2 GetTopLeft(Vector2 coordinates, Vector2 size)
		{
			var result = coordinates - (this.Origin * size);

			return result;
		}

		/// <summary>
		/// Gets the smallest whole-pixel rectangle around a graphic drawn with this transform, for culling.
		/// </summary>
		/// <param name="coordinates">The coordinates the origin is drawn at.</param>
		/// <param name="size">The graphic's size.</param>
		/// <returns>The bounds.</returns>
		public Rectangle GetBounds(Vector2 coordinates, Vector2 size)
		{
			var pivot = this.Origin * size;

			if (0 == this.Rotation)
			{
				var topLeft = coordinates - (pivot * this.Scale);
				var scaledSize = size * this.Scale;
				var unrotatedResult = topLeft.ToPixelRectangle(scaledSize);

				return unrotatedResult;
			}

			var topRightCorner = new Vector2
			{
				X = size.X,
				Y = 0,
			};
			var bottomLeftCorner = new Vector2
			{
				X = 0,
				Y = size.Y,
			};
			var topLeftPoint = this.ToWorld(Vector2.Zero, pivot, coordinates);
			var topRightPoint = this.ToWorld(topRightCorner, pivot, coordinates);
			var bottomLeftPoint = this.ToWorld(bottomLeftCorner, pivot, coordinates);
			var bottomRightPoint = this.ToWorld(size, pivot, coordinates);
			var minimum = Vector2.Min(Vector2.Min(topLeftPoint, topRightPoint), Vector2.Min(bottomLeftPoint, bottomRightPoint));
			var maximum = Vector2.Max(Vector2.Max(topLeftPoint, topRightPoint), Vector2.Max(bottomLeftPoint, bottomRightPoint));
			var left = (int)MathF.Floor(minimum.X);
			var top = (int)MathF.Floor(minimum.Y);
			var right = (int)MathF.Ceiling(maximum.X);
			var bottom = (int)MathF.Ceiling(maximum.Y);
			var result = new Rectangle
			{
				X = left,
				Y = top,
				Width = right - left,
				Height = bottom - top,
			};

			return result;
		}

		/// <inheritdoc />
		public DrawTransformModel ToModel()
		{
			var result = new DrawTransformModel
			{
				Rotation = this.Rotation,
				ScaleX = this.Scale.X,
				ScaleY = this.Scale.Y,
				OriginX = this.Origin.X,
				OriginY = this.Origin.Y,
				FlipHorizontally = this.FlipHorizontally,
				FlipVertically = this.FlipVertically,
				Tint = this.Tint,
			};

			return result;
		}

		/// <summary>
		/// Turns a point of the graphic, relative to its top left, into where it is drawn, scaled and rotated around the pivot.
		/// </summary>
		/// <param name="point">The point, relative to the graphic's top left.</param>
		/// <param name="pivot">The origin, in pixels from the graphic's top left.</param>
		/// <param name="coordinates">The coordinates the origin is drawn at.</param>
		/// <returns>The point where it is drawn.</returns>
		private Vector2 ToWorld(Vector2 point, Vector2 pivot, Vector2 coordinates)
		{
			var scaled = (point - pivot) * this.Scale;
			var cosine = MathF.Cos(this.Rotation);
			var sine = MathF.Sin(this.Rotation);
			var result = new Vector2
			{
				X = coordinates.X + (scaled.X * cosine) - (scaled.Y * sine),
				Y = coordinates.Y + (scaled.X * sine) + (scaled.Y * cosine),
			};

			return result;
		}
	}
}
