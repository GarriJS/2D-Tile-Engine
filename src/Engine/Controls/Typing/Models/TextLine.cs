using Engine.Core.Files.Models.Contracts;
using Engine.DiskModels.Drawing;

namespace Engine.Controls.Typing.Models
{
	/// <summary>
	/// Represents one line of editable text, and whether it ends where the user pressed enter or where the text was wrapped.
	/// Only wrapped lines are re-flowed when the text changes.
	/// </summary>
	public sealed class TextLine : ICanBeSerialized<TextLineModel>
	{
		/// <summary>
		/// Gets or sets a value indicating if this text line is a manual break.
		/// </summary>
		public required bool IsManualBreak { get; set; }

		/// <summary>
		/// Gets or sets the text.
		/// </summary>
		public required string Text { get; set; }

		/// <inheritdoc />
		public TextLineModel ToModel()
		{
			var result = new TextLineModel
			{
				IsManualBreak = this.IsManualBreak,
				Text = this.Text
			};

			return result;
		}
	}
}
