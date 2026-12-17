using BaseContent.BaseContentConstants.Controls;
using Engine.Controls.Models;
using Microsoft.Xna.Framework;

namespace Common.Controls.Cameras
{
	/// <summary>
	/// Represents a helper that turns the camera controls (the arrow keys, in base_controls.json) into camera movement, for
	/// control contexts that can move the camera.
	/// </summary>
	public static class CameraMovementHelper
	{
		/// <summary>
		/// How far the camera moves each second while a camera control is held, in screen pixels, so it feels the same at
		/// every zoom.
		/// </summary>
		private const float ScreenPixelsPerSecond = 600;

		/// <summary>
		/// Gets how far to move the camera this frame, from the camera controls that are held.
		/// </summary>
		/// <remarks>
		/// Moving diagonally is as fast as moving straight, and opposite controls held together cancel out.
		/// </remarks>
		/// <param name="gameTime">The game time.</param>
		/// <param name="controlState">The control state.</param>
		/// <returns>The distance on the screen, in pixels, where positive X moves the view right and positive Y moves it down.</returns>
		public static Vector2 GetCameraMovement(GameTime gameTime, ControlState controlState)
		{
			var direction = Vector2.Zero;

			if (true == controlState.ActionNameIsActive(BaseControlNames.CameraUp))
				direction.Y -= 1;

			if (true == controlState.ActionNameIsActive(BaseControlNames.CameraDown))
				direction.Y += 1;

			if (true == controlState.ActionNameIsActive(BaseControlNames.CameraLeft))
				direction.X -= 1;

			if (true == controlState.ActionNameIsActive(BaseControlNames.CameraRight))
				direction.X += 1;

			if (Vector2.Zero == direction)
				return direction;

			direction.Normalize();
			var seconds = (float)gameTime.ElapsedGameTime.TotalSeconds;
			var result = direction * ScreenPixelsPerSecond * seconds;

			return result;
		}
	}
}
