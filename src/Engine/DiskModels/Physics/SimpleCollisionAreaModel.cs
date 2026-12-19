using System.Text.Json.Serialization;

namespace Engine.DiskModels.Physics
{
	public sealed class SimpleCollisionAreaModel : CollisionAreaBaseModel
	{
		[JsonPropertyName("area")]
		public OffsetAreaModel Area { get; set; } = null!;

		[JsonPropertyName("collisionType")]
		public CollisionTypeBaseModel CollisionType { get; set; } = null!;
	}
}
