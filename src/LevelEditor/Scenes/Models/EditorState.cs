namespace LevelEditor.Scenes.Models
{
	/// <summary>
	/// Represents the state shared between the level editor services.
	/// </summary>
	public sealed class EditorState
	{
		/// <summary>
		/// Gets or sets the parameters of the tile selected for adding.
		/// </summary>
		public AddTileParams AddTileParameters { get; set; }
	}
}
