using Engine.DiskModels.Drawing.Abstract;
using Microsoft.Xna.Framework;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Drawing
{
	public sealed class WritableTextModel : GraphicalTextBaseModel
	{
		[JsonPropertyName("textHighlightColor")]
		public Color? TextHighlightColor { get; set; }

		[JsonPropertyName("textCursorColor")]
		public Color? TextCursorColor { get; set; }
	}
}
