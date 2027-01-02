using Microsoft.Xna.Framework;

namespace Engine.Cameras.Models
{
	/// <summary>
	/// Represents what a camera looks at: where, how closely and at what angle. Used to remember a view or to aim for one.
	/// </summary>
	/// <remarks>
	/// A value type, so the pan and return tasks, which blend a new view every frame, allocate nothing.
	/// </remarks>
	public readonly struct CameraView
	{
		/// <summary>
		/// Gets the world coordinates at the center of the screen.
		/// </summary>
		public required Vector2 Center { get; init; }

		/// <summary>
		/// Gets the zoom, where 1 draws one world unit as one pixel and 2 draws it as two.
		/// </summary>
		public required float Zoom { get; init; }

		/// <summary>
		/// Gets the rotation of the camera, in radians. The world appears turned the opposite way.
		/// </summary>
		public required float Rotation { get; init; }

		/// <summary>
		/// Gets the view part way between two views. The rotation turns the shortest way round.
		/// </summary>
		/// <param name="from">The view at an amount of 0.</param>
		/// <param name="to">The view at an amount of 1.</param>
		/// <param name="amount">How far from the first view to the second, from 0 to 1.</param>
		/// <returns>The view between them.</returns>
		public static CameraView Blend(CameraView from, CameraView to, float amount)
		{
			var center = Vector2.Lerp(from.Center, to.Center, amount);
			var zoom = MathHelper.Lerp(from.Zoom, to.Zoom, amount);
			var rotationChange = MathHelper.WrapAngle(to.Rotation - from.Rotation);
			var rotation = MathHelper.WrapAngle(from.Rotation + (rotationChange * amount));
			var result = new CameraView
			{
				Center = center,
				Zoom = zoom,
				Rotation = rotation,
			};

			return result;
		}
	}
}
