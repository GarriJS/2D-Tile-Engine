using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Services;
using Engine.Debugging.Services.Contracts;
using Engine.DiskModels.Physics.Abstract;
using Engine.Physics.Collisions.Models;
using Engine.Physics.Collisions.Models.Contracts;
using Engine.Physics.Collisions.Services;
using Engine.Physics.Positions.Models;
using Microsoft.Xna.Framework;
using Moq;
using System.Text.Json.Serialization;

namespace EngineTests.Physics.Collisions
{
	internal static class CollisionTestHelpers
	{
		internal const string TestRuleName = "TEST_COLLISION_RULE";

		internal sealed class TestCollisionType : IAmACollisionType
		{
			public required string Name { get; set; }

			public CollisionTypeBaseModel ToModel()
			{
				var result = new TestCollisionTypeModel { Name = this.Name };

				return result;
			}
		}

		public sealed class TestCollisionTypeModel : CollisionTypeBaseModel
		{
			[JsonPropertyName("name")]
			public string Name { get; set; } = null!;
		}

		internal sealed class TestOwner : IHaveCollision
		{
			public required Position Position { get; init; }

			public required IAmACollisionArea CollisionArea { get; init; }
		}

		internal static CollisionService CreateService(Delegate? collisionRule = null, string? collisionRuleName = null)
		{
			var functionService = new FunctionService();
			var modelProcessingService = new ModelProcessingService(new Mock<ILoggingService>().Object);
			modelProcessingService.AddModelProcessor(ModelProcessor.For<TestCollisionTypeModel, TestCollisionType>(e => new TestCollisionType { Name = e.Name }));

			// Naming a rule without passing a name tests the usual case, where the project registers the rule it names.
			if (collisionRule is not null)
			{
				collisionRuleName ??= TestRuleName;
				functionService.AddFunction(TestRuleName, collisionRule);
			}

			var result = new CollisionService(functionService, modelProcessingService, collisionRuleName);
			result.PostLoadInitialize();

			return result;
		}

		internal static SimpleCollisionArea CreateSimpleArea(float width, float height, string name = "solid")
		{
			var result = new SimpleCollisionArea
			{
				Width = width,
				Height = height,
				CollisionType = new TestCollisionType { Name = name },
			};

			return result;
		}

		internal static OffsetCollisionArea CreateOffsetArea(float horizontalOffset, float verticalOffset, float width, float height, string name = "solid")
		{
			var result = new OffsetCollisionArea
			{
				Width = width,
				Height = height,
				HorizontalOffset = horizontalOffset,
				VerticalOffset = verticalOffset,
				CollisionType = new TestCollisionType { Name = name },
			};

			return result;
		}

		internal static TestOwner CreateOwner(float x, float y, IAmACollisionArea collisionArea)
		{
			var result = new TestOwner
			{
				Position = new Position { Coordinates = new Vector2(x, y) },
				CollisionArea = collisionArea,
			};

			return result;
		}

		internal static TestOwner CreateBox(float x, float y, float width, float height, string name = "solid")
		{
			var collisionArea = CreateSimpleArea(width, height, name);
			var result = CreateOwner(x, y, collisionArea);

			return result;
		}

		internal static string GetName(IAmACollisionType collisionType)
		{
			var result = ((TestCollisionType)collisionType).Name;

			return result;
		}
	}
}
