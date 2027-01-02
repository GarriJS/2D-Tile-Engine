using System.Text.Json.Serialization;

namespace Engine.DiskModels.Drawing.Abstract
{
	public abstract class AnimationBaseModel : GraphicBaseModel
	{
		[JsonPropertyName("currentFrameIndex")]
		public int CurrentFrameIndex { get; set; }

		[JsonPropertyName("frameDuration")]
		public int? FrameDuration { get; set; }

		[JsonPropertyName("frameMinDuration")]
		public int? FrameMinDuration { get; set; }

		[JsonPropertyName("frameMaxDuration")]
		public int? FrameMaxDuration { get; set; }

		[JsonPropertyName("frames")]
		public ImageBaseModel[]? Frames { get; set; }
	}
}
