using Engine.Core.Types.Models;
using Engine.Physics.Collisions.Models;

namespace EngineTests.Core.Types
{
	public sealed class NamedTypeTests
	{
		[Fact]
		public void Equals_IsTrue_ForTheSameKindAndName()
		{
			var shared = new CollisionType { Name = "water" };
			var rebuilt = new CollisionType { Name = "water" };

			var result = shared == rebuilt;

			Assert.True(result);
		}

		[Fact]
		public void Equals_IsFalse_ForAnotherName()
		{
			var water = new CollisionType { Name = "water" };
			var wall = new CollisionType { Name = "wall" };

			var result = water == wall;

			Assert.False(result);
		}

		[Fact]
		public void Equals_IsFalse_ForAnotherKindWithTheSameName()
		{
			NamedType collisionType = new CollisionType { Name = "hit" };
			NamedType otherType = new TestNamedType { Name = "hit" };

			var result = collisionType.Equals(otherType);

			Assert.False(result);
		}

		[Fact]
		public void DictionaryLookup_FindsTheEntry_WithARebuiltKey()
		{
			var shared = new CollisionType { Name = "water" };
			var dictionary = new Dictionary<CollisionType, int> { [shared] = 7 };
			var rebuilt = new CollisionType { Name = "water" };

			var found = dictionary.TryGetValue(rebuilt, out var result);

			Assert.True(found);
			Assert.Equal(7, result);
		}
	}
}
