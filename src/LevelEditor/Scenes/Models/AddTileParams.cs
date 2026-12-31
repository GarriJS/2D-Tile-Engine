using Engine.DiskModels.Drawing.Abstract;

namespace LevelEditor.Scenes.Models
{
	/// <summary>
	/// Represents what the next placed tile will look like, chosen by clicking a spritesheet button.
	/// </summary>
	public sealed class AddTileParams
	{
		/// <summary>
		/// Gets or sets the tile graphic.
		/// </summary>
		public GraphicBaseModel TileGraphic { get; set; }
	}
}
