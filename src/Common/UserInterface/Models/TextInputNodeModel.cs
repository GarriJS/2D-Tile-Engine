using Engine.DiskModels.Drawing.Abstract;
using Microsoft.Xna.Framework;

namespace Common.UserInterface.Models
{
	/// <summary>
	/// The saved form of a text input.
	/// </summary>
	public sealed class TextInputNodeModel : UiNodeModel
	{
		/// <summary>
		/// Gets or sets the text.
		/// </summary>
		public string Text { get; set; }

		/// <summary>
		/// Gets or sets the max characters.
		/// </summary>
		public int MaxCharacters { get; set; }

		/// <summary>
		/// Gets or sets the font name.
		/// </summary>
		public string FontName { get; set; }

		/// <summary>
		/// Gets or sets the text color.
		/// </summary>
		public Color TextColor { get; set; }

		/// <summary>
		/// Gets or sets the active background.
		/// </summary>
		public ImageBaseModel ActiveBackground { get; set; }
	}
}
