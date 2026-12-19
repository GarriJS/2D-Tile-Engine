using Engine.DiskModels.Physics.Abstract;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Physics
{
	public sealed class CollisionAreaCollectionModel : CollisionAreaBaseModel
	{
		[JsonPropertyName("position")]
		public PositionModel Position { get; set; } = null!;

		[JsonPropertyName("collisionAreas")]
		public SimpleCollisionAreaModel[]? CollisionAreas { get; set; }
	}
}
