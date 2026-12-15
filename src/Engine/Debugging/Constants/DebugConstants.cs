namespace Engine.Debugging.Constants
{
	/// <summary>
	/// Constants for debugging.
	/// </summary>
	public static class DebugConstants
	{
		/// <summary>
		/// Gets the debug draw layer.
		/// </summary>
		public static int DEBUG_DRAW_LAYER { get; } = 999;

		/// <summary>
		/// Gets the debug update order.
		/// </summary>
		public static int DEBUG_UPDATE_ORDER { get; } = 999;

		/// <summary>
		/// Gets the name of the game state flag that turns debug mode on and off.
		/// </summary>
		public static string DEBUG_FLAG_NAME { get; } = "DebugModeActive";
	}
}
