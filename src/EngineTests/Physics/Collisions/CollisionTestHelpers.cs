using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Services;
using Engine.Debugging.Services.Contracts;
using Engine.DiskModels.Physics.Abstract;
using Engine.Physics.Areas.Models;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.Physics.Areas.Services;
using Engine.Physics.Collisions.Models;
using Engine.Physics.Collisions.Models.Contracts;
using Engine.Physics.Collisions.Services;
using Engine.Physics.Positions.Models;
using Engine.Physics.Positions.Services;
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

		internal static CollisionService CreateService(Delegate? collisionRule = null, string? collisionRuleName = null)
		{
			var functionService = new FunctionService();
			var positionService = new PositionService();
			var areaService = new AreaService(positionService);
			var modelProcessingService = new ModelProcessingService(new Mock<ILoggingService>().Object);
			modelProcessingService.AddModelProcessor(ModelProcessor.For<TestCollisionTypeModel, TestCollisionType>(e => new TestCollisionType { Name = e.Name }));

			// Naming a rule without passing a name tests the usual case, where the project registers the rule it names.
			if (collisionRule is not null)
			{
				collisionRuleName ??= TestRuleName;
				functionService.AddFunction(TestRuleName, collisionRule);
			}

			var result = new CollisionService(functionService, positionService, areaService, modelProcessingService, collisionRuleName);
			result.PostLoadInitialize();

			return result;
		}

		internal static SimpleCollisionArea CreateCollisionArea(float x, float y, float width, float height, string name = "solid")
		{
			var result = new SimpleCollisionArea
			{
				Area = new SimpleArea { Width = width, Height = height, Position = new Position { Coordinates = new Vector2(x, y) } },
				CollisionType = new TestCollisionType { Name = name },
			};

			return result;
		}

		internal static SimpleCollisionArea CreateOffsetCollisionArea(Position position, float horizontalOffset, float verticalOffset, float width, float height, string name = "solid")
		{
			var result = new SimpleCollisionArea
			{
				Area = new OffsetArea { Width = width, Height = height, Position = position, HorizontalOffset = horizontalOffset, VerticalOffset = verticalOffset },
				CollisionType = new TestCollisionType { Name = name },
			};

			return result;
		}

		internal static SubCollisionArea CreatePart(float horizontalOffset, float verticalOffset, float width, float height, string name = "solid")
		{
			var result = new SubCollisionArea
			{
				SubArea = new OffsetSubArea { Width = width, Height = height, HorizontalOffset = horizontalOffset, VerticalOffset = verticalOffset },
				CollisionType = new TestCollisionType { Name = name },
			};

			return result;
		}

		internal static CollisionAreaCollection CreateCollection(float x, float y, params SubCollisionArea[] parts)
		{
			var result = new CollisionAreaCollection
			{
				Position = new Position { Coordinates = new Vector2(x, y) },
				CollisionAreas = parts,
			};

			return result;
		}

		internal static string GetName(IAmACollisionType collisionType)
		{
			var result = ((TestCollisionType)collisionType).Name;

			return result;
		}
	}
}
