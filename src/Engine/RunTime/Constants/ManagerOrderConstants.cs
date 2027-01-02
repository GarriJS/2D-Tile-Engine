namespace Engine.RunTime.Constants
{
	/// <summary>
	/// Contains the order MonoGame updates and draws the engine's managers in, which decides, for example, that input is read
	/// before anything moves.
	/// </summary>
	public static class ManagerOrderConstants
	{
		/// <summary>
		/// Gets the unused order.
		/// </summary>
		public static int UNUSED_ORDER { get; } = 9999;

		/// <summary>
		/// Gets the asset loading manager update order. It is first, so assets loaded in the background are usable by everything
		/// that updates in the same frame.
		/// </summary>
		public static int ASSET_LOADING_MANAGER_UPDATE_ORDER { get; } = 0;

		/// <summary>
		/// Gets the control manager update order.
		/// </summary>
		public static int CONTROL_MANAGER_UPDATE_ORDER { get; } = 1;

		/// <summary>
		/// Gets the update manager update order.
		/// </summary>
		public static int UPDATE_MANAGER_UPDATE_ORDER { get; } = 2;

		/// <summary>
		/// Gets the camera manager update order. It comes after the update manager, so the camera sees where things moved to
		/// this frame.
		/// </summary>
		public static int CAMERA_MANAGER_UPDATE_ORDER { get; } = 3;

		/// <summary>
		/// Gets the world draw manager draw order.
		/// </summary>
		public static int WORLD_DRAW_MANAGER_DRAW_ORDER { get; } = 1;

		/// <summary>
		/// Gets the overlaid draw manager draw order.
		/// </summary>
		public static int OVERLAID_DRAW_MANAGER_DRAW_ORDER { get; } = 2;
	}
}
