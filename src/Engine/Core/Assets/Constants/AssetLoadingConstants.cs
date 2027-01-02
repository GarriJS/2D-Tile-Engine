namespace Engine.Core.Assets.Constants
{
	/// <summary>
	/// Holds the constants of background asset loading.
	/// </summary>
	public static class AssetLoadingConstants
	{
		/// <summary>
		/// Gets how long, in milliseconds, background loads may run on the main thread each frame in
		/// <see cref="Enums.AssetLoadingMode.MainThread"/> mode. At least one asset is loaded each frame, however long it takes.
		/// </summary>
		public static double MAIN_THREAD_FRAME_BUDGET_MILLISECONDS { get; } = 2;
	}
}
