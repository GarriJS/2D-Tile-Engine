using Engine.Controls.Models;
using Microsoft.Xna.Framework;

namespace Engine.Cameras.Models.Contracts
{
	/// <summary>
	/// Represents a control context that can move the camera. The camera asks for the movement while a task that allows it is
	/// running, after the controls have been read.
	/// </summary>
	public interface ICanMoveTheCamera
	{
		/// <summary>
		/// Gets how far to move the camera this frame.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="controlState">The control state.</param>
		/// <param name="priorControlState">The prior control state.</param>
		/// <param name="camera">The camera, to read from. It must not be changed.</param>
		/// <returns>
		/// The distance on the screen, in pixels, where positive X moves the view right and positive Y moves it down, whatever the
		/// rotation and zoom.
		/// </returns>
		public Vector2 GetCameraMovement(GameTime gameTime, ControlState controlState, ControlState priorControlState, Camera camera);
	}
}
