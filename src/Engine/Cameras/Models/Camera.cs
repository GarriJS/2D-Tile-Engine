using Engine.Physics.Areas.Models.SubAreas;
using Engine.Physics.Positions.Models;
using Engine.Physics.Positions.Models.Contracts;
using Microsoft.Xna.Framework;
using System;

namespace Engine.Cameras.Models
{
	/// <summary>
	/// Represents a camera, which decides which part of the world is drawn to the screen and how.
	/// </summary>
	public sealed class Camera : IHavePosition
	{
		/// <summary>
		/// The lowest value either zoom limit can take. A zoom of zero or below would divide by zero or flip the view.
		/// </summary>
		private const float SmallestZoomLimit = 0.001f;

		/// <summary>
		/// The zoom.
		/// </summary>
		private float _zoom = 1;

		/// <summary>
		/// The rotation, in radians.
		/// </summary>
		private float _rotation;

		/// <summary>
		/// The smallest zoom allowed.
		/// </summary>
		private float _minimumZoom = 0.1f;

		/// <summary>
		/// The largest zoom allowed.
		/// </summary>
		private float _maximumZoom = 10f;

		/// <summary>
		/// Gets the position of the camera, which is the world coordinates at the center of the screen. Unlike the position of an
		/// area, it is not the top left corner.
		/// </summary>
		/// <remarks>
		/// The camera owns its position and it cannot be swapped for another, as keeping the camera inside its world limits changes it
		/// in place, which would move anything sharing it. Set its coordinates instead, or follow something with a
		/// <see cref="Tasks.FollowCameraTask"/>.
		/// </remarks>
		public Position Position { get; } = new Position
		{
			Coordinates = Vector2.Zero,
		};

		/// <summary>
		/// Gets the size of the screen area the camera draws to, in pixels.
		/// </summary>
		/// <remarks>
		/// The camera owns its viewport and it cannot be swapped for another, as the camera manager writes the window size into
		/// it each frame, which would resize anything sharing it. Set its width and height instead.
		/// </remarks>
		public SubArea Viewport { get; } = new SubArea
		{
			Width = 0,
			Height = 0,
		};

		/// <summary>
		/// Gets or sets the smallest zoom allowed. Setting it above <see cref="MaximumZoom"/> raises the maximum to match.
		/// </summary>
		/// <remarks>
		/// The limits push each other rather than refuse a value, so they can be set in either order and the minimum is never
		/// above the maximum. Setting a limit moves the current zoom inside the new limits. A limit is never below 0.001, so a
		/// value of zero, below zero or not a number sets it to 0.001.
		/// </remarks>
		public float MinimumZoom
		{
			get => this._minimumZoom;
			set
			{
				var limit = GetZoomLimit(value);
				this._minimumZoom = limit;
				this._maximumZoom = Math.Max(this._maximumZoom, limit);
				this._zoom = Math.Clamp(this._zoom, this._minimumZoom, this._maximumZoom);
			}
		}

		/// <summary>
		/// Gets or sets the largest zoom allowed. Setting it below <see cref="MinimumZoom"/> lowers the minimum to match.
		/// </summary>
		/// <remarks>Like <see cref="MinimumZoom"/>, it is never below 0.001.</remarks>
		public float MaximumZoom
		{
			get => this._maximumZoom;
			set
			{
				var limit = GetZoomLimit(value);
				this._maximumZoom = limit;
				this._minimumZoom = Math.Min(this._minimumZoom, limit);
				this._zoom = Math.Clamp(this._zoom, this._minimumZoom, this._maximumZoom);
			}
		}

		/// <summary>
		/// Gets or sets the zoom, where 1 draws one world unit as one pixel and 2 draws it as two. It is kept between
		/// <see cref="MinimumZoom"/> and <see cref="MaximumZoom"/>, including when a limit changes. Setting it to a value that
		/// is not a number changes nothing.
		/// </summary>
		public float Zoom
		{
			get => this._zoom;
			set
			{
				// Clamping keeps a value that is not a number, which would break the transform and the visible area.
				if (true == float.IsNaN(value))
					return;

				this._zoom = Math.Clamp(value, this.MinimumZoom, this.MaximumZoom);
			}
		}

		/// <summary>
		/// Gets or sets the rotation of the camera, in radians, kept between -π and π. The world appears turned the opposite way.
		/// Setting it to a value that is not a number or is infinite changes nothing.
		/// </summary>
		public float Rotation
		{
			get => this._rotation;
			set
			{
				// Wrapping keeps a value that is not a number, and turns an infinite one into one, which would break the transform
				// and the visible area for good.
				if (false == float.IsFinite(value))
					return;

				this._rotation = MathHelper.WrapAngle(value);
			}
		}

		/// <summary>
		/// Gets or sets the world area the camera must stay inside, or null for no limits. When the camera sees more than the
		/// limits hold, it is centered on them.
		/// </summary>
		public Rectangle? WorldLimits { get; set; }

		/// <summary>
		/// Gets the matrix that turns world coordinates into screen coordinates.
		/// </summary>
		public Matrix Transform { get => this.GetTransform(); }

		/// <summary>
		/// Gets the smallest world rectangle that holds everything the camera sees. When the camera is rotated, the rectangle
		/// also holds some of the world just outside the corners of the screen.
		/// </summary>
		public Rectangle VisibleArea { get => this.GetVisibleArea(); }

		/// <summary>
		/// Gets the current view.
		/// </summary>
		/// <returns>A copy of the current view, which later camera changes do not affect.</returns>
		public CameraView GetView()
		{
			var result = new CameraView
			{
				Center = this.Position.Coordinates,
				Zoom = this.Zoom,
				Rotation = this.Rotation,
			};

			return result;
		}

		/// <summary>
		/// Sets the view. The zoom is kept between the camera's limits.
		/// </summary>
		/// <param name="view">The view.</param>
		public void SetView(CameraView view)
		{
			this.Position.Coordinates = view.Center;
			this.Zoom = view.Zoom;
			this.Rotation = view.Rotation;
		}

		/// <summary>
		/// Moves the camera by a distance on the screen, so moving up always moves up the screen whatever the rotation and zoom.
		/// </summary>
		/// <param name="screenDistance">The distance, in pixels.</param>
		public void MoveByScreenDistance(Vector2 screenDistance)
		{
			var rotation = Matrix.CreateRotationZ(this.Rotation);
			var worldDistance = Vector2.Transform(screenDistance, rotation) / this.Zoom;
			this.Position.Coordinates += worldDistance;
		}

		/// <summary>
		/// Multiplies the zoom by the factor. Factors of 0 or less, and a factor that is not a number, change nothing.
		/// </summary>
		/// <param name="factor">The factor, where 1 changes nothing and 2 zooms in twice as close.</param>
		public void ZoomBy(float factor)
		{
			if ((0 >= factor) ||
				(true == float.IsNaN(factor)))
				return;

			this.Zoom *= factor;
		}

		/// <summary>
		/// Turns the camera by the angle. An angle that is not a number or is infinite changes nothing.
		/// </summary>
		/// <param name="angle">The angle, in radians.</param>
		public void RotateBy(float angle)
		{
			this.Rotation += angle;
		}

		/// <summary>
		/// Turns a point on the screen into world coordinates.
		/// </summary>
		/// <param name="screenPoint">The point on the screen, in pixels.</param>
		/// <returns>The world coordinates.</returns>
		public Vector2 ScreenToWorld(Vector2 screenPoint)
		{
			var transform = this.GetTransform();
			var inverse = Matrix.Invert(transform);
			var result = Vector2.Transform(screenPoint, inverse);

			return result;
		}

		/// <summary>
		/// Turns world coordinates into a point on the screen.
		/// </summary>
		/// <param name="worldPoint">The world coordinates.</param>
		/// <returns>The point on the screen, in pixels.</returns>
		public Vector2 WorldToScreen(Vector2 worldPoint)
		{
			var transform = this.GetTransform();
			var result = Vector2.Transform(worldPoint, transform);

			return result;
		}

		/// <summary>
		/// Moves the camera back inside the world limits, if it has any.
		/// </summary>
		public void KeepInsideWorldLimits()
		{
			if (this.WorldLimits is not Rectangle worldLimits)
				return;

			var halfSize = this.GetVisibleHalfSize();
			this.Position.X = KeepInsideRange(this.Position.X, worldLimits.Left, worldLimits.Right, halfSize.X);
			this.Position.Y = KeepInsideRange(this.Position.Y, worldLimits.Top, worldLimits.Bottom, halfSize.Y);
		}

		/// <summary>
		/// Gets the matrix that turns world coordinates into screen coordinates.
		/// </summary>
		/// <returns>The matrix.</returns>
		private Matrix GetTransform()
		{
			var toCenter = Matrix.CreateTranslation(-this.Position.X, -this.Position.Y, 0);
			var rotation = Matrix.CreateRotationZ(-this.Rotation);
			var scale = Matrix.CreateScale(this.Zoom, this.Zoom, 1);
			var screenCenter = this.Viewport.Size / 2;
			var toScreenCenter = Matrix.CreateTranslation(screenCenter.X, screenCenter.Y, 0);
			var result = toCenter * rotation * scale * toScreenCenter;

			// Whole pixel offsets keep point sampled sprites from shimmering while the camera moves.
			result.M41 = MathF.Round(result.M41);
			result.M42 = MathF.Round(result.M42);

			return result;
		}

		/// <summary>
		/// Gets the smallest world rectangle that holds every corner of the screen.
		/// </summary>
		/// <returns>The rectangle.</returns>
		private Rectangle GetVisibleArea()
		{
			var transform = this.GetTransform();
			var inverse = Matrix.Invert(transform);
			var topRightCorner = new Vector2
			{
				X = this.Viewport.Width,
				Y = 0,
			};
			var bottomLeftCorner = new Vector2
			{
				X = 0,
				Y = this.Viewport.Height,
			};
			var bottomRightCorner = this.Viewport.Size;
			var topLeft = Vector2.Transform(Vector2.Zero, inverse);
			var topRight = Vector2.Transform(topRightCorner, inverse);
			var bottomLeft = Vector2.Transform(bottomLeftCorner, inverse);
			var bottomRight = Vector2.Transform(bottomRightCorner, inverse);
			var topMinimum = Vector2.Min(topLeft, topRight);
			var bottomMinimum = Vector2.Min(bottomLeft, bottomRight);
			var minimum = Vector2.Min(topMinimum, bottomMinimum);
			var topMaximum = Vector2.Max(topLeft, topRight);
			var bottomMaximum = Vector2.Max(bottomLeft, bottomRight);
			var maximum = Vector2.Max(topMaximum, bottomMaximum);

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

		/// <summary>
		/// Gets half the size of the smallest world rectangle around what the camera sees, before the offset is cut to whole pixels.
		/// </summary>
		/// <returns>Half the width and height, in world units.</returns>
		private Vector2 GetVisibleHalfSize()
		{
			var cosine = MathF.Abs(MathF.Cos(this.Rotation));
			var sine = MathF.Abs(MathF.Sin(this.Rotation));
			var width = this.Viewport.Width;
			var height = this.Viewport.Height;
			var halfWidth = ((cosine * width) + (sine * height)) / (2 * this.Zoom);
			var halfHeight = ((sine * width) + (cosine * height)) / (2 * this.Zoom);
			var result = new Vector2
			{
				X = halfWidth,
				Y = halfHeight,
			};

			return result;
		}

		/// <summary>
		/// Gets a zoom limit that is at least <see cref="SmallestZoomLimit"/>.
		/// </summary>
		/// <param name="value">The limit asked for.</param>
		/// <returns>The limit asked for, or <see cref="SmallestZoomLimit"/> when it is lower or not a number.</returns>
		private static float GetZoomLimit(float value)
		{
			// Written as a comparison rather than Math.Max, which would keep a value that is not a number.
			var result = (SmallestZoomLimit < value) ? value : SmallestZoomLimit;

			return result;
		}

		/// <summary>
		/// Keeps a center inside a range so that the half size around it stays in the range, or centers it when it cannot.
		/// </summary>
		/// <param name="center">The center.</param>
		/// <param name="minimum">The start of the range.</param>
		/// <param name="maximum">The end of the range.</param>
		/// <param name="halfSize">The half size around the center.</param>
		/// <returns>The center, kept inside the range.</returns>
		private static float KeepInsideRange(float center, float minimum, float maximum, float halfSize)
		{
			if ((maximum - minimum) <= (2 * halfSize))
			{
				var middle = (minimum + maximum) / 2;

				return middle;
			}

			var result = Math.Clamp(center, minimum + halfSize, maximum - halfSize);

			return result;
		}
	}
}
