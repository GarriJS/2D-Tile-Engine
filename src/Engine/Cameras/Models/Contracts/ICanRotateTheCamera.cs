using Engine.Controls.Models;
using Microsoft.Xna.Framework;

namespace Engine.Cameras.Models.Contracts
{
	/// <summary>
	/// Represents a control context that can rotate the camera. The camera asks for the rotation while a task that allows it is
	/// running, after the controls have been read.
	/// </summary>
	public interface ICanRotateTheCamera
	{
		/// <summary>
		/// Gets how far to turn the camera this frame.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="controlState">The control state.</param>
		/// <param name="priorControlState">The prior control state.</param>
		/// <param name="camera">The camera, to read from. It must not be changed.</param>
		/// <returns>The angle, in radians.</returns>
		public float GetCameraRotationChange(GameTime gameTime, ControlState controlState, ControlState priorControlState, Camera camera);
	}
}
