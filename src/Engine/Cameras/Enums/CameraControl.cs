namespace Engine.Cameras.Enums
{
	/// <summary>
	/// Represents one way the active control context may change the camera while a task runs.
	/// </summary>
	public enum CameraControl
	{
		/// <summary>
		/// The control context may move the camera, if it implements <see cref="Models.Contracts.ICanMoveTheCamera"/>.
		/// </summary>
		Move = 0,

		/// <summary>
		/// The control context may zoom the camera, if it implements <see cref="Models.Contracts.ICanZoomTheCamera"/>.
		/// </summary>
		Zoom = 1,

		/// <summary>
		/// The control context may rotate the camera, if it implements <see cref="Models.Contracts.ICanRotateTheCamera"/>.
		/// </summary>
		Rotate = 2,
	}
}
