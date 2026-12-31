using Microsoft.Xna.Framework;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Drawing
{
	public sealed class WritableTextModel : GraphicalTextModel
	{
		[JsonPropertyName("textHighlightColor")]
		public Color? TextHighlightColor { get; set; }

		[JsonPropertyName("textCursorColor")]
		public Color? TextCursorColor { get; set; }
	}
}
