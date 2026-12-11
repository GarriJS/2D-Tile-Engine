using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Drawing;

namespace Engine.Controls.Typing.Models
{
	/// <summary>
	/// Represents a text line.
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

		/// <summary>
		/// Converts the object to a serialization model.
		/// </summary>
		/// <returns>The serialization model.</returns>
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
