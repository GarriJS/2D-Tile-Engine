namespace LevelEditor.Core.Constants
{
    /// <summary>
    /// Constants for user interface event names.
    /// </summary>
    static public class UiEventName
    {
        /// <summary>
        /// Gets the unload scene click event name.
        /// </summary>
        static public string UnloadSceneClick { get; } = "UNLOAD_SCENE_CLICK";

        /// <summary>
        /// Gets the spritesheet button click event name.
        /// </summary>
        static public string SpritesheetButtonClick { get; } = "SPRITESHEET_BUTTON_CLICK";

        /// <summary>
        /// Gets the create scene click event name.
        /// </summary>
        static public string CreateSceneClick { get; } = "CREATE_SCENE_CLICK";

		/// <summary>
		/// Gets the open save scene modal click event name.
		/// </summary>
		static public string OpenSaveSceneModalClick { get; } = "OPEN_SAVE_SCENE_MODAL_CLICK";

		/// <summary>
		/// Gets the toggle tile grid click event name.
		/// </summary>
		static public string ToggleTileGridClick { get; } = "TOGGLE_TILE_GRID_CLICK";

        /// <summary>
        /// Gets the load scene click event name.
        /// </summary>
        static public string LoadSceneClick { get; } = "LOAD_SCENE_CLICK";

        /// <summary>
        /// Gets the save scene click event name.
        /// </summary>
        static public string SaveSceneClick { get; } = "SAVE_SCENE_CLICK";

        /// <summary>
        /// Gets the close save scene modal click event name.
        /// </summary>
        static public string CloseSaveSceneModalClick { get; } = "CLOSE_SAVE_SCENE_MODAL_CLICK";
    }
}
