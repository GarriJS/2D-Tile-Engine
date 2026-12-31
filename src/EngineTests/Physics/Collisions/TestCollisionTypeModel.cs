using Engine.DiskModels.Physics.Abstract;
using System.Text.Json.Serialization;

namespace EngineTests.Physics.Collisions
{
	public sealed class TestCollisionTypeModel : CollisionTypeBaseModel
	{
		[JsonPropertyName("name")]
		public string Name { get; set; } = null!;
	}
}
