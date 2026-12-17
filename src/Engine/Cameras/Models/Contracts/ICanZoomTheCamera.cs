using Engine.Controls.Models;
using Microsoft.Xna.Framework;

namespace Engine.Cameras.Models.Contracts
{
	/// <summary>
	/// Represents a control context that can zoom the camera. The camera asks for the zoom while a task that allows it is
	/// running, after the controls have been read.
	/// </summary>
	public interface ICanZoomTheCamera
	{
		/// <summary>
		/// Gets how much to zoom the camera this frame.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="controlState">The control state.</param>
		/// <param name="priorControlState">The prior control state.</param>
		/// <param name="camera">The camera, to read from. It must not be changed.</param>
		/// <returns>
		/// The factor to multiply the zoom by, where 1 changes nothing and 2 zooms in twice as close. Factors of 0 or less
		/// change nothing.
		/// </returns>
		public float GetCameraZoomFactor(GameTime gameTime, ControlState controlState, ControlState priorControlState, Camera camera);
	}
}
