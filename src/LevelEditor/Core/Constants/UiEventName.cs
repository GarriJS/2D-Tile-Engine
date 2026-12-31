namespace LevelEditor.Core.Constants
{
	/// <summary>
	/// Contains the names user interface nodes give for their click events, which the level editor registers handlers under.
	/// </summary>
	public static class UiEventName
	{
		/// <summary>
		/// Gets the unload scene click event name.
		/// </summary>
		public static string UnloadSceneClick { get; } = "UNLOAD_SCENE_CLICK";

		/// <summary>
		/// Gets the spritesheet button click event name.
		/// </summary>
		public static string SpritesheetButtonClick { get; } = "SPRITESHEET_BUTTON_CLICK";

		/// <summary>
		/// Gets the create scene click event name.
		/// </summary>
		public static string CreateSceneClick { get; } = "CREATE_SCENE_CLICK";

		/// <summary>
		/// Gets the open save scene modal click event name.
		/// </summary>
		public static string OpenSaveSceneModalClick { get; } = "OPEN_SAVE_SCENE_MODAL_CLICK";

		/// <summary>
		/// Gets the toggle tile grid click event name.
		/// </summary>
		public static string ToggleTileGridClick { get; } = "TOGGLE_TILE_GRID_CLICK";

		/// <summary>
		/// Gets the load scene click event name.
		/// </summary>
		public static string LoadSceneClick { get; } = "LOAD_SCENE_CLICK";

		/// <summary>
		/// Gets the save scene click event name.
		/// </summary>
		public static string SaveSceneClick { get; } = "SAVE_SCENE_CLICK";

		/// <summary>
		/// Gets the close save scene modal click event name.
		/// </summary>
		public static string CloseSaveSceneModalClick { get; } = "CLOSE_SAVE_SCENE_MODAL_CLICK";
	}
}
