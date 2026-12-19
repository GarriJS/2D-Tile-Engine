using Engine.DiskModels.Physics.Abstract;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Physics
{
	public sealed class SubCollisionAreaModel : BaseDiskModel
	{
		[JsonPropertyName("subArea")]
		public SubAreaBaseModel SubArea { get; set; } = null!;

		[JsonPropertyName("collisionType")]
		public CollisionTypeBaseModel CollisionType { get; set; } = null!;
	}
}
