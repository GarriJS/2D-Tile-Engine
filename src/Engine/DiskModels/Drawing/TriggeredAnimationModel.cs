using System.Text.Json.Serialization;

namespace Engine.DiskModels.Drawing
{
	public sealed class TriggeredAnimationModel : AnimationModel
	{
		[JsonPropertyName("restingFrameIndex")]
		public int RestingFrameIndex { get; set; }

		public override bool Equals(object obj)
		{
			var result = base.Equals(obj);

			return result;
		}
	}
}
