using Engine.DiskModels;
using Engine.DiskModels.Physics;
using Engine.DiskModels.Physics.Abstract;
using Engine.Physics.Collisions.Models;
using Engine.Physics.Collisions.Models.Contracts;
using Microsoft.Xna.Framework;
using Moq;
using System.Text.Json;
using static EngineTests.Physics.Collisions.CollisionTestHelpers;

namespace EngineTests.Physics.Collisions
{
	public sealed class CollisionServiceTests
	{
		private static JsonSerializerOptions CreateJsonOptions()
		{
			var resolver = new DiskModelTypeResolver();
			resolver.RegisterAssembly(typeof(CollisionAreaBaseModel).Assembly);
			var result = resolver.SerializerOptions;

			return result;
		}

		[Fact]
		public void GetCollisions_ReturnsNothing_WhenTheAreasDoNotOverlap()
		{
			var service = CreateService();
			var results = new List<CollisionContext>();

			service.GetCollisions(CreateBox(0, 0, 10, 10), [CreateBox(20, 0, 10, 10)], results);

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

			service.GetCollisions(CreateBox(0, 0, 10, 10), [CreateBox(x, y, 10, 10)], results);

			Assert.Empty(results);
		}

		[Fact]
		public void GetCollisions_ReturnsEveryOverlap_WhenNoRuleIsNamed()
		{
			var service = CreateService();
			var subject = CreateBox(0, 0, 10, 10, "boat");
			var other = CreateBox(9.5f, 9.5f, 10, 10, "water");
			var results = new List<CollisionContext>();

			service.GetCollisions(subject, [other], results);

			var collision = Assert.Single(results);
			Assert.Same(subject, collision.Subject);
			Assert.Same(other, collision.Other);
			Assert.Same(subject.CollisionArea, collision.SubjectArea);
			Assert.Same(other.CollisionArea, collision.OtherArea);
		}

		[Fact]
		public void GetCollisions_GivesEachAreasCoordinate_AtItsOwnersPosition()
		{
			var service = CreateService();
			var results = new List<CollisionContext>();

			service.GetCollisions(CreateBox(1, 2, 10, 20), [CreateBox(5, 6, 30, 40)], results);

			var collision = Assert.Single(results);
			Assert.Equal(new Vector2(1, 2), collision.SubjectCoordinate);
			Assert.Equal(new Vector2(5, 6), collision.OtherCoordinate);
		}

		[Fact]
		public void GetCollisions_DescribesTheOverlap_AndTheShortestMoveOutOfIt()
		{
			var service = CreateService();
			var results = new List<CollisionContext>();

			service.GetCollisions(CreateBox(10, 0, 16, 16), [CreateBox(20, 0, 16, 16)], results);

			var collision = Assert.Single(results);
			Assert.Equal(new Vector2(20, 0), collision.IntersectionCoordinate);
			Assert.Equal((6f, 16f), (collision.IntersectionWidth, collision.IntersectionHeight));
			Assert.Equal(new Vector2(-6, 0), collision.Separation);
		}

		[Fact]
		public void GetCollisions_AllocatesNothing_WhenTheResultsListHasRoom()
		{
			var service = CreateService();
			var subject = CreateBox(10, 0, 16, 16);
			IHaveCollision[] others = [CreateBox(20, 0, 16, 16), CreateBox(0, 10, 16, 16)];
			var results = new List<CollisionContext>(4);
			service.GetCollisions(subject, others, results);
			results.Clear();

			var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
			service.GetCollisions(subject, others, results);
			var allocated = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;

			Assert.Equal(0, allocated);
			Assert.Equal(2, results.Count);
		}

		[Fact]
		public void GetCollisions_GivesTheRuleTheOverlap()
		{
			var separations = new List<Vector2>();
			var service = CreateService(new Func<CollisionContext, bool>(e => { separations.Add(e.Separation); return true; }));
			var results = new List<CollisionContext>();

			service.GetCollisions(CreateBox(0, 10, 16, 16), [CreateBox(0, 20, 16, 16)], results);

			Assert.Equal([new Vector2(0, -6)], separations);
		}

		[Fact]
		public void GetCollisions_SkipsTheOverlap_WhenTheRuleReturnsFalse()
		{
			var waterType = new CollisionType { Name = "water" };
			var service = CreateService(new Func<CollisionContext, bool>(e => waterType != e.OtherArea.CollisionType));
			var subject = CreateBox(0, 0, 10, 10);
			var water = CreateBox(5, 0, 10, 10, "water");
			var wall = CreateBox(0, 5, 10, 10, "wall");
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
				seen.Add((e.SubjectArea.CollisionType.Name, e.OtherArea.CollisionType.Name));

				return true;
			}));

			service.GetCollisions(CreateBox(0, 0, 10, 10, "boat"), [CreateBox(5, 5, 10, 10, "water")], []);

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

			service.GetCollisions(CreateBox(0, 0, 10, 10), [CreateBox(50, 50, 10, 10)], []);

			Assert.Equal(0, calls);
		}

		[Fact]
		public void GetCollisions_PlacesAnOffsetArea_AtItsOffsetFromTheOwner()
		{
			var service = CreateService();
			var subject = CreateOwner(0, 0, CreateOffsetArea(100, 100, 10, 10));
			var nearPosition = CreateBox(0, 0, 10, 10);
			var nearOffset = CreateBox(105, 105, 10, 10);
			var results = new List<CollisionContext>();

			service.GetCollisions(subject, [nearPosition, nearOffset], results);

			var collision = Assert.Single(results);
			Assert.Same(nearOffset, collision.Other);
			Assert.Equal(new Vector2(100, 100), collision.SubjectCoordinate);
		}

		[Fact]
		public void GetCollisions_ChecksEachArea_OfTheSubjectsCollection()
		{
			var service = CreateService();
			var right = CreateOffsetArea(30, 0, 10, 10, "right");
			var subject = CreateOwner(100, 0, new CollisionAreaCollection { CollisionAreas = [CreateOffsetArea(0, 0, 10, 10, "left"), right] });
			var results = new List<CollisionContext>();

			service.GetCollisions(subject, [CreateBox(135, 0, 10, 10)], results);

			var collision = Assert.Single(results);
			Assert.Same(right, collision.SubjectArea);
			Assert.Equal(new Vector2(130, 0), collision.SubjectCoordinate);
		}

		[Fact]
		public void GetCollisions_ChecksEachArea_OfTheOthersCollection()
		{
			var service = CreateService();
			var other = CreateOwner(0, 0, new CollisionAreaCollection { CollisionAreas = [CreateOffsetArea(0, 0, 10, 10, "top"), CreateOffsetArea(0, 30, 10, 10, "bottom")] });
			var results = new List<CollisionContext>();

			service.GetCollisions(CreateBox(0, 0, 10, 40), [other], results);

			Assert.Equal(["top", "bottom"], results.Select(e => e.OtherArea.CollisionType.Name));
			Assert.All(results, e => Assert.Same(other, e.Other));
		}

		[Fact]
		public void GetCollisions_FollowsTheOwner_WhenItsPositionMoves()
		{
			var service = CreateService();
			var subject = CreateOwner(0, 0, CreateOffsetArea(5, 5, 10, 10));
			var other = CreateBox(100, 100, 10, 10);
			var results = new List<CollisionContext>();

			service.GetCollisions(subject, [other], results);
			subject.Position.Coordinates = new Vector2(90, 90);
			service.GetCollisions(subject, [other], results);

			var collision = Assert.Single(results);
			Assert.Equal(new Vector2(95, 95), collision.SubjectCoordinate);
		}

		[Fact]
		public void GetCollisions_PlacesASharedCollisionArea_AtEachOwnersPosition()
		{
			var service = CreateService();
			var feet = CreateSimpleArea(10, 10);
			var first = CreateOwner(0, 0, feet);
			var second = CreateOwner(100, 0, feet);
			var results = new List<CollisionContext>();

			service.GetCollisions(CreateBox(105, 0, 10, 10), [first, second], results);

			var collision = Assert.Single(results);
			Assert.Same(second, collision.Other);
		}

		[Fact]
		public void GetCollisions_SkipsTheSubject_WhenItIsAlsoAmongTheOthers()
		{
			var service = CreateService();
			var subject = CreateBox(0, 0, 10, 10);
			var other = CreateBox(5, 5, 10, 10);
			var results = new List<CollisionContext>();

			service.GetCollisions(subject, [subject, other], results);

			var collision = Assert.Single(results);
			Assert.Same(other, collision.Other);
		}

		[Fact]
		public void GetCollisions_DoesNotCheckTheAreas_OfOneOwnerAgainstEachOther()
		{
			var service = CreateService();
			var subject = CreateOwner(0, 0, new CollisionAreaCollection { CollisionAreas = [CreateSimpleArea(10, 10), CreateOffsetArea(5, 0, 10, 10)] });
			var results = new List<CollisionContext>();

			service.GetCollisions(subject, [subject], results);

			Assert.Empty(results);
		}

		[Fact]
		public void GetCollisions_KeepsTheResultsAlreadyInTheList()
		{
			var service = CreateService();
			var subject = CreateBox(0, 0, 10, 10);
			var results = new List<CollisionContext>();

			service.GetCollisions(subject, [CreateBox(5, 0, 10, 10)], results);
			service.GetCollisions(subject, [CreateBox(0, 5, 10, 10)], results);

			Assert.Equal(2, results.Count);
		}

		[Fact]
		public void GetCollisions_ChecksTheSimpleCollisionAreas_OfAProjectDefinedCollisionArea()
		{
			var service = CreateService();
			var part = CreateOffsetArea(20, 0, 10, 10);
			var projectArea = new Mock<IAmACollisionArea>();
			projectArea.SetupGet(e => e.SimpleCollisionAreas).Returns([part]);
			var subject = CreateOwner(0, 0, projectArea.Object);
			var other = CreateBox(25, 0, 10, 10);
			var subjectResults = new List<CollisionContext>();
			var otherResults = new List<CollisionContext>();

			service.GetCollisions(subject, [other], subjectResults);
			service.GetCollisions(other, [subject], otherResults);

			Assert.Same(part, Assert.Single(subjectResults).SubjectArea);
			Assert.Same(part, Assert.Single(otherResults).OtherArea);
		}

		[Fact]
		public void SimpleCollisionAreas_OfASimpleCollisionArea_IsTheSameListEachTime()
		{
			var collisionArea = CreateSimpleArea(10, 10);

			var first = collisionArea.SimpleCollisionAreas;
			var second = collisionArea.SimpleCollisionAreas;

			Assert.Same(collisionArea, Assert.Single(first));
			Assert.Same(first, second);
		}

		[Fact]
		public void Prepare_Throws_WhenTheRuleHasTheWrongType()
		{
			var exception = Assert.Throws<InvalidOperationException>(() => CreateService(new Func<CollisionContext, int>(e => 1)));

			Assert.Contains(TestRuleName, exception.Message);
		}

		[Fact]
		public void Prepare_Throws_WhenTheNamedRuleIsNotRegistered()
		{
			var exception = Assert.Throws<InvalidOperationException>(() => CreateService(collisionRuleName: "MISSING_RULE"));

			Assert.Contains("MISSING_RULE", exception.Message);
		}

		[Fact]
		public void GetCollisionAreaFromModel_ReturnsASimpleCollisionArea_ForASimpleCollisionAreaModel()
		{
			var model = new SimpleCollisionAreaModel { Width = 10, Height = 20, CollisionType = "water" };

			var result = CreateService().GetCollisionAreaFromModel(model);

			var collisionArea = Assert.IsType<SimpleCollisionArea>(result);
			Assert.Equal((10f, 20f), (collisionArea.Width, collisionArea.Height));
			Assert.Equal("water", collisionArea.CollisionType.Name);
		}

		[Fact]
		public void GetCollisionAreaFromModel_ReturnsAnOffsetCollisionArea_ForAnOffsetCollisionAreaModel()
		{
			var model = new OffsetCollisionAreaModel { Width = 10, Height = 20, HorizontalOffset = 3, VerticalOffset = 4, CollisionType = "a" };

			var result = CreateService().GetCollisionAreaFromModel(model);

			var collisionArea = Assert.IsType<OffsetCollisionArea>(result);
			Assert.Equal((10f, 20f, 3f, 4f), (collisionArea.Width, collisionArea.Height, collisionArea.HorizontalOffset, collisionArea.VerticalOffset));
		}

		[Fact]
		public void GetCollisionAreaFromModel_BuildsEachArea_OfACollection()
		{
			var model = new CollisionAreaCollectionModel
			{
				CollisionAreas =
				[
					new SimpleCollisionAreaModel { Width = 1, Height = 2, CollisionType = "a" },
					new OffsetCollisionAreaModel { Width = 3, Height = 4, HorizontalOffset = 5, CollisionType = "b" },
				],
			};

			var result = CreateService().GetCollisionAreaFromModel<CollisionAreaCollection>(model);

			Assert.IsType<SimpleCollisionArea>(result.CollisionAreas[0]);
			var offsetCollisionArea = Assert.IsType<OffsetCollisionArea>(result.CollisionAreas[1]);
			Assert.Equal(5f, offsetCollisionArea.HorizontalOffset);
			Assert.Equal(["a", "b"], result.CollisionAreas.Select(e => e.CollisionType.Name));
		}

		[Theory]
		[InlineData(null)]
		[InlineData(" ")]
		public void GetCollisionAreaFromModel_Throws_WhenASimpleCollisionAreaHasNoCollisionType(string? collisionType)
		{
			var model = new SimpleCollisionAreaModel { Width = 1, Height = 1, CollisionType = collisionType! };

			var exception = Assert.Throws<ArgumentException>(() => CreateService().GetCollisionAreaFromModel(model));

			Assert.Contains("collision type", exception.Message);
		}

		[Fact]
		public void GetCollisionAreaFromModel_ThrowsAnArgumentException_WhenTheModelIsNotAKindTheServiceBuilds()
		{
			var model = new Mock<CollisionAreaBaseModel>().Object;

			var exception = Assert.Throws<ArgumentException>(() => CreateService().GetCollisionAreaFromModel(model));

			Assert.Contains("No collision area can be built", exception.Message);
		}

		[Fact]
		public void GetCollisionAreaFromModel_ThrowsAnArgumentException_WhenASimpleCollisionAreaIsNeitherSimpleNorOffset()
		{
			var model = new Mock<SimpleCollisionAreaBaseModel>().Object;
			model.CollisionType = "a";

			var exception = Assert.Throws<ArgumentException>(() => CreateService().GetCollisionAreaFromModel(model));

			Assert.Contains("No simple collision area can be built", exception.Message);
		}

		[Fact]
		public void GetCollisionAreaFromModel_Throws_WhenACollectionHasAMissingCollisionArea()
		{
			var model = new CollisionAreaCollectionModel
			{
				CollisionAreas = [new SimpleCollisionAreaModel { Width = 1, Height = 1, CollisionType = "a" }, null!],
			};

			var exception = Assert.Throws<ArgumentException>(() => CreateService().GetCollisionAreaFromModel(model));

			Assert.Contains("missing collision area", exception.Message);
		}

		[Fact]
		public void GetCollisionAreaFromModel_Throws_WhenAPartOfACollectionHasNoCollisionType()
		{
			var model = new CollisionAreaCollectionModel
			{
				CollisionAreas =
				[
					new SimpleCollisionAreaModel { Width = 1, Height = 2, CollisionType = "a" },
					new OffsetCollisionAreaModel { Width = 3, Height = 4, CollisionType = "" },
				],
			};

			_ = Assert.Throws<ArgumentException>(() => CreateService().GetCollisionAreaFromModel(model));
		}

		[Fact]
		public void GetCollisionAreaFromModel_Throws_WhenTheModelMakesAnotherType()
		{
			var model = new SimpleCollisionAreaModel { Width = 1, Height = 1, CollisionType = "a" };

			var exception = Assert.Throws<InvalidCastException>(() => CreateService().GetCollisionAreaFromModel<CollisionAreaCollection>(model));

			Assert.Contains(nameof(SimpleCollisionAreaModel), exception.Message);
			Assert.Contains(nameof(CollisionAreaCollection), exception.Message);
		}

		[Fact]
		public void CollisionAreaCollection_SurvivesAJsonRoundTrip()
		{
			var service = CreateService();
			var options = CreateJsonOptions();
			var collection = new CollisionAreaCollection { CollisionAreas = [CreateSimpleArea(10, 10, "wall"), CreateOffsetArea(10, 0, 10, 10, "water")] };

			var json = JsonSerializer.Serialize<CollisionAreaBaseModel>(collection.ToModel(), options);
			var model = JsonSerializer.Deserialize<CollisionAreaBaseModel>(json, options)!;
			var result = service.GetCollisionAreaFromModel<CollisionAreaCollection>(model);

			Assert.IsType<SimpleCollisionArea>(result.CollisionAreas[0]);
			Assert.IsType<OffsetCollisionArea>(result.CollisionAreas[1]);
			Assert.Equal(["wall", "water"], result.CollisionAreas.Select(e => e.CollisionType.Name));
		}

		[Fact]
		public void CollisionArea_SavesNoPosition()
		{
			var options = CreateJsonOptions();
			var collection = new CollisionAreaCollection { CollisionAreas = [CreateSimpleArea(10, 10), CreateOffsetArea(10, 0, 10, 10)] };

			var json = JsonSerializer.Serialize<CollisionAreaBaseModel>(collection.ToModel(), options);

			Assert.DoesNotContain("\"position\"", json);
		}

		[Fact]
		public void GetCollisionAreaFromModel_Throws_WhenTheModelIsNull()
		{
			_ = Assert.Throws<ArgumentNullException>(() => CreateService().GetCollisionAreaFromModel(null!));
		}
	}
}
