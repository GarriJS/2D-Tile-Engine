using Microsoft.Xna.Framework;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Drawing.Abstract
{
	public abstract class GraphicalTextBaseModel : BaseDiskModel
	{
		[JsonPropertyName("textColor")]
		public Color TextColor { get; set; }

		[JsonPropertyName("fontName")]
		public string FontName { get; set; } = null!;

		[JsonPropertyName("maxLineCharacterCount")]
		public int? MaxLineCharacterCount { get; set; }

		[JsonPropertyName("maxLinesCount")]
		public int? MaxLinesCount { get; set; }

		[JsonPropertyName("textLines")]
		public TextLineModel[] TextLines { get; set; } = null!;
	}
}
