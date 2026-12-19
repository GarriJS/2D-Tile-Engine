using Engine.DiskModels.Physics.Abstract;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Physics
{
	public sealed class CollisionAreaCollectionModel : CollisionAreaBaseModel
	{
		[JsonPropertyName("collisionAreas")]
		public SimpleCollisionAreaBaseModel[]? CollisionAreas { get; set; }
	}
}
