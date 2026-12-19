using Engine.DiskModels;
using Engine.DiskModels.Physics;
using Engine.DiskModels.Physics.Abstract;
using Engine.Physics.Areas.Models;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.Physics.Collisions.Models;
using Engine.Physics.Collisions.Models.Contracts;
using Engine.Physics.Positions.Models;
using Microsoft.Xna.Framework;
using Moq;
using System.Text.Json;
using System.Text.RegularExpressions;
using static EngineTests.Physics.Collisions.CollisionTestHelpers;

namespace EngineTests.Physics.Collisions
{
	public class CollisionServiceTests
	{
		private static JsonSerializerOptions CreateJsonOptions()
		{
			var resolver = new DiskModelTypeResolver();
			resolver.RegisterAssembly(typeof(CollisionAreaBaseModel).Assembly);
			resolver.RegisterType<TestCollisionTypeModel>();
			var result = new JsonSerializerOptions { TypeInfoResolver = resolver };

			return result;
		}

		[Fact]
		public void GetCollisions_ReturnsNothing_WhenTheAreasDoNotOverlap()
		{
			var service = CreateService();
			var results = new List<CollisionContext>();

			service.GetCollisions(CreateCollisionArea(0, 0, 10, 10), [CreateCollisionArea(20, 0, 10, 10)], results);

			Assert.Empty(results);
		}

		[Theory]
		[InlineData(10, 0)]
		[InlineData(-10, 0)]
		[InlineData(0, 10)]
		[InlineData(0, -10)]
		public void GetCollisions_ReturnsNothing_WhenTheAreasOnlyTouchAlongAnEdge(float x, float y)
		{
			var service = CreateService();
			var results = new List<CollisionContext>();

			service.GetCollisions(CreateCollisionArea(0, 0, 10, 10), [CreateCollisionArea(x, y, 10, 10)], results);

			Assert.Empty(results);
		}

		[Fact]
		public void GetCollisions_ReturnsEveryOverlap_WhenNoRuleIsNamed()
		{
			var service = CreateService();
			var subject = CreateCollisionArea(0, 0, 10, 10, "boat");
			var other = CreateCollisionArea(9.5f, 9.5f, 10, 10, "water");
			var results = new List<CollisionContext>();

			service.GetCollisions(subject, [other], results);

			var collision = Assert.Single(results);
			Assert.Same(subject, collision.Subject);
			Assert.Same(other, collision.Other);
			Assert.Equal(("boat", "water"), (GetName(collision.SubjectType), GetName(collision.OtherType)));
		}

		[Fact]
		public void GetCollisions_GivesEachSidesWorldRectangle()
		{
			var service = CreateService();
			var results = new List<CollisionContext>();

			service.GetCollisions(CreateCollisionArea(1, 2, 10, 20), [CreateCollisionArea(5, 6, 30, 40)], results);

			var collision = Assert.Single(results);
			Assert.Equal(new Vector2(1, 2), collision.SubjectCoordinate);
			Assert.Equal((10f, 20f), (collision.SubjectSize.Width, collision.SubjectSize.Height));
			Assert.Equal(new Vector2(5, 6), collision.OtherCoordinate);
			Assert.Equal((30f, 40f), (collision.OtherSize.Width, collision.OtherSize.Height));
		}

		[Fact]
		public void GetCollisions_SkipsTheOverlap_WhenTheRuleReturnsFalse()
		{
			var service = CreateService(new Func<CollisionContext, bool>(e => "water" != GetName(e.OtherType)));
			var subject = CreateCollisionArea(0, 0, 10, 10);
			var water = CreateCollisionArea(5, 0, 10, 10, "water");
			var wall = CreateCollisionArea(0, 5, 10, 10, "wall");
			var results = new List<CollisionContext>();

			service.GetCollisions(subject, [water, wall], results);

			var collision = Assert.Single(results);
			Assert.Same(wall, collision.Other);
		}

		[Fact]
		public void GetCollisions_GivesTheRuleBothTypes()
		{
			var seen = new List<(string, string)>();
			var service = CreateService(new Func<CollisionContext, bool>(e =>
			{
				seen.Add((GetName(e.SubjectType), GetName(e.OtherType)));

				return true;
			}));

			service.GetCollisions(CreateCollisionArea(0, 0, 10, 10, "boat"), [CreateCollisionArea(5, 5, 10, 10, "water")], []);

			Assert.Equal([("boat", "water")], seen);
		}

		[Fact]
		public void GetCollisions_DoesNotAskTheRule_WhenTheAreasDoNotOverlap()
		{
			var calls = 0;
			var service = CreateService(new Func<CollisionContext, bool>(e =>
			{
				calls++;

				return true;
			}));

			service.GetCollisions(CreateCollisionArea(0, 0, 10, 10), [CreateCollisionArea(50, 50, 10, 10)], []);

			Assert.Equal(0, calls);
		}

		[Fact]
		public void GetCollisions_UsesTheOffsets_OfAnOffsetArea()
		{
			var service = CreateService();
			var position = new Position { Coordinates = Vector2.Zero };
			var subject = CreateOffsetCollisionArea(position, 100, 100, 10, 10);
			var nearPosition = CreateCollisionArea(0, 0, 10, 10);
			var nearOffset = CreateCollisionArea(105, 105, 10, 10);
			var results = new List<CollisionContext>();

			service.GetCollisions(subject, [nearPosition, nearOffset], results);

			var collision = Assert.Single(results);
			Assert.Same(nearOffset, collision.Other);
		}

		[Fact]
		public void GetCollisions_PlacesEachPart_OfASubjectCollection_AtItsPosition()
		{
			var service = CreateService();
			var subject = CreateCollection(100, 0, CreatePart(0, 0, 10, 10, "left"), CreatePart(30, 0, 10, 10, "right"));
			var other = CreateCollisionArea(135, 0, 10, 10);
			var results = new List<CollisionContext>();

			service.GetCollisions(subject, [other], results);

			var collision = Assert.Single(results);
			Assert.Same(subject, collision.Subject);
			Assert.Equal("right", GetName(collision.SubjectType));
			Assert.Equal(new Vector2(130, 0), collision.SubjectCoordinate);
		}

		[Fact]
		public void GetCollisions_ChecksEachPart_OfAnOtherCollection()
		{
			var service = CreateService();
			var other = CreateCollection(0, 0, CreatePart(0, 0, 10, 10, "top"), CreatePart(0, 30, 10, 10, "bottom"));
			var subject = CreateCollisionArea(0, 0, 10, 40);
			var results = new List<CollisionContext>();

			service.GetCollisions(subject, [other], results);

			Assert.Equal(["top", "bottom"], results.Select(e => GetName(e.OtherType)));
			Assert.All(results, e => Assert.Same(other, e.Other));
		}

		[Fact]
		public void GetCollisions_FollowsTheCollection_WhenItsPositionMoves()
		{
			var service = CreateService();
			var subject = CreateCollection(0, 0, CreatePart(5, 5, 10, 10));
			var other = CreateCollisionArea(100, 100, 10, 10);
			var results = new List<CollisionContext>();

			service.GetCollisions(subject, [other], results);
			subject.Position.Coordinates = new Vector2(90, 90);
			service.GetCollisions(subject, [other], results);

			var collision = Assert.Single(results);
			Assert.Equal(new Vector2(95, 95), collision.SubjectCoordinate);
		}

		[Fact]
		public void GetCollisions_PlacesASharedPart_AtEachCollectionThatHoldsIt()
		{
			var service = CreateService();
			var feet = CreatePart(0, 0, 10, 10);
			var first = CreateCollection(0, 0, feet);
			var second = CreateCollection(100, 0, feet);
			var results = new List<CollisionContext>();

			service.GetCollisions(CreateCollisionArea(105, 0, 10, 10), [first, second], results);

			var collision = Assert.Single(results);
			Assert.Same(second, collision.Other);
		}

		[Fact]
		public void GetCollisions_SkipsTheSubject_WhenItIsAlsoAmongTheOthers()
		{
			var service = CreateService();
			var subject = CreateCollisionArea(0, 0, 10, 10);
			var other = CreateCollisionArea(5, 5, 10, 10);
			var results = new List<CollisionContext>();

			service.GetCollisions(subject, [subject, other], results);

			var collision = Assert.Single(results);
			Assert.Same(other, collision.Other);
		}

		[Fact]
		public void GetCollisions_DoesNotCheckTheParts_OfACollectionAgainstEachOther()
		{
			var service = CreateService();
			var subject = CreateCollection(0, 0, CreatePart(0, 0, 10, 10), CreatePart(5, 0, 10, 10));
			var results = new List<CollisionContext>();

			service.GetCollisions(subject, [subject], results);

			Assert.Empty(results);
		}

		[Fact]
		public void GetCollisions_KeepsTheResultsAlreadyInTheList()
		{
			var service = CreateService();
			var subject = CreateCollisionArea(0, 0, 10, 10);
			var results = new List<CollisionContext>();

			service.GetCollisions(subject, [CreateCollisionArea(5, 0, 10, 10)], results);
			service.GetCollisions(subject, [CreateCollisionArea(0, 5, 10, 10)], results);

			Assert.Equal(2, results.Count);
		}

		[Fact]
		public void GetCollisions_Throws_ForAnUnknownKindOfCollisionArea()
		{
			var service = CreateService();
			var unknown = new Mock<IAmACollisionArea>().Object;

			Assert.Throws<NotSupportedException>(() => service.GetCollisions(unknown, [CreateCollisionArea(0, 0, 10, 10)], []));
			Assert.Throws<NotSupportedException>(() => service.GetCollisions(CreateCollisionArea(0, 0, 10, 10), [unknown], []));
		}

		[Fact]
		public void CollisionService_HandlesEveryKindOfCollisionArea_InTheEngine()
		{
			Type[] handled = [typeof(SimpleCollisionArea), typeof(CollisionAreaCollection)];

			var kinds = typeof(IAmACollisionArea).Assembly.GetTypes()
														  .Where(e => (false == e.IsAbstract) &&
																	  (false == e.IsInterface) &&
																	  (true == typeof(IAmACollisionArea).IsAssignableFrom(e)))
														  .ToArray();

			// A new kind of collision area has to be added to the switches in CollisionService, then to this list.
			Assert.Equal(handled.Order(new TypeNameComparer()), kinds.Order(new TypeNameComparer()));
		}

		[Fact]
		public void PostLoadInitialize_Throws_WhenTheRuleHasTheWrongType()
		{
			var exception = Assert.Throws<InvalidOperationException>(() => CreateService(new Func<CollisionContext, int>(e => 1)));

			Assert.Contains(TestRuleName, exception.Message);
		}

		[Fact]
		public void PostLoadInitialize_Throws_WhenTheNamedRuleIsNotRegistered()
		{
			var exception = Assert.Throws<InvalidOperationException>(() => CreateService(collisionRuleName: "MISSING_RULE"));

			Assert.Contains("MISSING_RULE", exception.Message);
		}

		[Fact]
		public void GetCollisionAreaFromModel_ReturnsASimpleCollisionArea_ForASimpleCollisionAreaModel()
		{
			var model = new SimpleCollisionAreaModel
			{
				Area = new OffsetAreaModel { Width = 10, Height = 20, HorizontalOffset = 3, VerticalOffset = 4, Position = new PositionModel { X = 1, Y = 2 } },
				CollisionType = new TestCollisionTypeModel { Name = "water" },
			};

			var result = CreateService().GetCollisionAreaFromModel(model);

			var collisionArea = Assert.IsType<SimpleCollisionArea>(result);
			var area = Assert.IsType<OffsetArea>(collisionArea.Area);
			Assert.Equal((10f, 20f, 3f, 4f), (area.Width, area.Height, area.HorizontalOffset, area.VerticalOffset));
			Assert.Equal(new Vector2(1, 2), area.Position.Coordinates);
			Assert.Equal("water", GetName(collisionArea.CollisionType));
		}

		[Fact]
		public void GetCollisionAreaFromModel_BuildsTheParts_OfACollection()
		{
			var model = new CollisionAreaCollectionModel
			{
				Position = new PositionModel { X = 7, Y = 9 },
				CollisionAreas =
				[
					new SubCollisionAreaModel { SubArea = new SubAreaModel { Width = 1, Height = 2 }, CollisionType = new TestCollisionTypeModel { Name = "a" } },
					new SubCollisionAreaModel { SubArea = new OffsetSubAreaModel { Width = 3, Height = 4, HorizontalOffset = 5 }, CollisionType = new TestCollisionTypeModel { Name = "b" } },
				],
			};

			var result = CreateService().GetCollisionAreaFromModel<CollisionAreaCollection>(model);

			Assert.Equal(new Vector2(7, 9), result.Position.Coordinates);
			Assert.IsType<SubArea>(result.CollisionAreas[0].SubArea);
			var offsetSubArea = Assert.IsType<OffsetSubArea>(result.CollisionAreas[1].SubArea);
			Assert.Equal(5f, offsetSubArea.HorizontalOffset);
			Assert.Equal(["a", "b"], result.CollisionAreas.Select(e => GetName(e.CollisionType)));
		}

		[Fact]
		public void GetCollisionAreaFromModel_UsesTheGivenPosition_InsteadOfTheModels()
		{
			var position = new Position { Coordinates = new Vector2(50, 60) };
			var model = new CollisionAreaCollectionModel
			{
				Position = new PositionModel { X = 1, Y = 2 },
				CollisionAreas = [],
			};

			var result = CreateService().GetCollisionAreaFromModel<CollisionAreaCollection>(model, position);

			Assert.Same(position, result.Position);
		}

		[Fact]
		public void GetCollisionAreaFromModel_Throws_WhenTheModelMakesAnotherType()
		{
			var model = new SimpleCollisionAreaModel
			{
				Area = new OffsetAreaModel { Width = 1, Height = 1, Position = new PositionModel() },
				CollisionType = new TestCollisionTypeModel { Name = "a" },
			};

			Assert.Throws<InvalidCastException>(() => CreateService().GetCollisionAreaFromModel<CollisionAreaCollection>(model));
		}

		[Fact]
		public void CollisionAreaCollection_SurvivesAJsonRoundTrip()
		{
			var service = CreateService();
			var options = CreateJsonOptions();
			var collection = CreateCollection(7, 9, CreatePart(0, 0, 10, 10, "wall"), CreatePart(10, 0, 10, 10, "water"));

			var json = JsonSerializer.Serialize<CollisionAreaBaseModel>(collection.ToModel(), options);
			var model = JsonSerializer.Deserialize<CollisionAreaBaseModel>(json, options)!;
			var result = service.GetCollisionAreaFromModel<CollisionAreaCollection>(model);

			Assert.Equal(new Vector2(7, 9), result.Position.Coordinates);
			Assert.Equal(["wall", "water"], result.CollisionAreas.Select(e => GetName(e.CollisionType)));
			Assert.Equal(new Vector2(17, 9), result.CollisionAreas[1].SubArea.GetTopLeft(result.Position.Coordinates));
		}

		[Fact]
		public void CollisionAreaCollection_SavesItsPositionOnce()
		{
			var options = CreateJsonOptions();
			var collection = CreateCollection(7, 9, CreatePart(0, 0, 10, 10), CreatePart(10, 0, 10, 10));

			var json = JsonSerializer.Serialize<CollisionAreaBaseModel>(collection.ToModel(), options);

			Assert.Single(Regex.Matches(json, "\"position\""));
		}

		[Fact]
		public void SimpleCollisionArea_WithASimpleArea_LoadsBackAsASimpleArea()
		{
			var service = CreateService();
			var options = CreateJsonOptions();

			var json = JsonSerializer.Serialize<CollisionAreaBaseModel>(CreateCollisionArea(10, 20, 30, 40).ToModel(), options);
			var model = JsonSerializer.Deserialize<CollisionAreaBaseModel>(json, options)!;
			var result = service.GetCollisionAreaFromModel<SimpleCollisionArea>(model);

			Assert.IsType<SimpleArea>(result.Area);
			Assert.Equal(new Vector2(10, 20), result.Area.TopLeft);
		}

		private sealed class TypeNameComparer : IComparer<Type>
		{
			public int Compare(Type? x, Type? y)
			{
				var result = string.CompareOrdinal(x?.FullName, y?.FullName);

				return result;
			}
		}
	}
}
