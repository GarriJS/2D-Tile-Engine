namespace Engine.Debugging.Constants
{
	/// <summary>
	/// Contains the layer and order debug drawing and updating use, set high so debug output goes on
	/// top and runs last.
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
	}
}
