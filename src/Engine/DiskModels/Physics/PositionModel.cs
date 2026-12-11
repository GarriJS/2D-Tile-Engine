using System.Text.Json.Serialization;

namespace Engine.DiskModels.Physics
{
	public sealed class PositionModel : BaseDiskModel
	{
		[JsonPropertyName("x")]
		public float X { get; set; }

		[JsonPropertyName("y")]
		public float Y { get; set; }
	}
}
