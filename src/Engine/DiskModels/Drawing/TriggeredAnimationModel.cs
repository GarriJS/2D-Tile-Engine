using Engine.DiskModels.Drawing.Abstract;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Drawing
{
	public sealed class TriggeredAnimationModel : AnimationBaseModel
	{
		[JsonPropertyName("restingFrameIndex")]
		public int RestingFrameIndex { get; set; }
	}
}
