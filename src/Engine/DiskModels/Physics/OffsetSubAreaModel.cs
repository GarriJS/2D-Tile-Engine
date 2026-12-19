using Engine.DiskModels.Physics.Abstract;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Physics
{
	public sealed class OffsetSubAreaModel : SubAreaBaseModel
	{
		[JsonPropertyName("horizontalOffset")]
		public float HorizontalOffset { get; set; }

		[JsonPropertyName("verticalOffset")]
		public float VerticalOffset { get; set; }
	}
}
