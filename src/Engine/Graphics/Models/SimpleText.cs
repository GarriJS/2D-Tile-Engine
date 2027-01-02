using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Models.Abstract;

namespace Engine.Graphics.Models
{
	/// <summary>
	/// Represents text that is only drawn, never edited.
	/// </summary>
	public sealed class SimpleText : GraphicalTextBase
	{
		/// <inheritdoc />
		public override GraphicalTextBaseModel ToModel()
		{
			var textLineModels = this.GetTextLineModels();
			var result = new SimpleTextModel
			{
				TextColor = this.TextColor,
				FontName = this.FontName,
				MaxLineCharacterCount = this.MaxLineCharacterCount,
				MaxLinesCount = this.MaxLinesCount,
				TextLines = textLineModels,
			};

			return result;
		}
	}
}
