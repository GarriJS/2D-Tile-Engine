using Microsoft.Xna.Framework;

namespace Common.UserInterface.Models
{
	/// <summary>
	/// The saved form of a piece of text.
	/// </summary>
	public sealed class TextNodeModel : UiNodeModel
	{
		/// <summary>
		/// Gets or sets the text.
		/// </summary>
		public string Text { get; set; }

		/// <summary>
		/// Gets or sets the font name.
		/// </summary>
		public string FontName { get; set; }

		/// <summary>
		/// Gets or sets the text color.
		/// </summary>
		public Color TextColor { get; set; }
	}
}
