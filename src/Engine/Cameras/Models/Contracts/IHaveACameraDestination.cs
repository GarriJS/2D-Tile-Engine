namespace Engine.Cameras.Models.Contracts
{
	/// <summary>
	/// Represents a camera task that knows the view it would put the camera at, so a return pan can blend toward it.
	/// </summary>
	public interface IHaveACameraDestination
	{
		/// <summary>
		/// Gets the view the task would put the camera at if it ran now. It may change from frame to frame, such as when
		/// following a moving target.
		/// </summary>
		/// <param name="camera">The camera.</param>
		/// <returns>The view.</returns>
		public CameraView GetDestination(Camera camera);
	}
}
