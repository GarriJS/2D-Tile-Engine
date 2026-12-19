using System.Text.Json.Serialization;

namespace Engine.DiskModels.Physics.Abstract
{
	public abstract class SimpleCollisionAreaBaseModel : CollisionAreaBaseModel
	{
		[JsonPropertyName("width")]
		public float Width { get; set; }

		[JsonPropertyName("height")]
		public float Height { get; set; }

		[JsonPropertyName("collisionType")]
		public CollisionTypeBaseModel CollisionType { get; set; } = null!;
	}
}
