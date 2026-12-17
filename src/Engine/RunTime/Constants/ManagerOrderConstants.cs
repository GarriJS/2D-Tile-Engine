namespace Engine.RunTime.Constants
{
	/// <summary>
	/// Contains constants for the manager order.
	/// </summary>
	public static class ManagerOrderConstants
	{
		/// <summary>
		/// Gets the early update order.
		/// </summary>
		public static int EarlyUpdateOrder { get; } = -100;

		/// <summary>
		/// Gets the unused order.
		/// </summary>
		public static int UnusedOrder { get; } = 9999;

		/// <summary>
		/// Gets the control manager update order.
		/// </summary>
		public static int ControlManagerUpdateOrder { get; } = 1;

		/// <summary>
		/// Gets the update manager update order.
		/// </summary>
		public static int UpdateManagerUpdateOrder { get; } = 2;

		/// <summary>
		/// Gets the camera manager update order. It comes after the update manager, so the camera sees where things moved to
		/// this frame.
		/// </summary>
		public static int CameraManagerUpdateOrder { get; } = 3;

		/// <summary>
		/// Gets the draw manager draw order.
		/// </summary>
		public static int DrawManagerDrawOrder { get; } = 1;

		/// <summary>
		/// Gets the overlaid draw manager draw order.
		/// </summary>
		public static int OverlaidDrawManagerDrawOrder { get; } = 2;
	}
}
