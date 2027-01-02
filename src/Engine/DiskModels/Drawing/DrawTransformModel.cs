using Microsoft.Xna.Framework;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Drawing
{
	public sealed class DrawTransformModel : BaseDiskModel
	{
		[JsonPropertyName("rotation")]
		public float Rotation { get; set; }

		[JsonPropertyName("scaleX")]
		public float ScaleX { get; set; } = 1;

		[JsonPropertyName("scaleY")]
		public float ScaleY { get; set; } = 1;

		[JsonPropertyName("originX")]
		public float OriginX { get; set; }

		[JsonPropertyName("originY")]
		public float OriginY { get; set; }

		[JsonPropertyName("flipHorizontally")]
		public bool FlipHorizontally { get; set; }

		[JsonPropertyName("flipVertically")]
		public bool FlipVertically { get; set; }

		[JsonPropertyName("tint")]
		public Color Tint { get; set; } = Color.White;
	}
}
