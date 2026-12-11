using Engine.RunTime.Models;

namespace EngineTests.RunTime
{
	public class RunTimeCollectionTests
	{
		private sealed class Item
		{
			public int Key { get; init; }
		}

		private static RunTimeCollection<Item> CreateCollectionIteratingKey(int currentKey)
		{
			return new RunTimeCollection<Item>
			{
				CurrentKey = currentKey,
				KeyFunction = item => item.Key
			};
		}

		[Fact]
		public void RemoveModel_ShouldCancelPendingListAdd_WhenLayerDoesNotExistYet()
		{
			var collection = CreateCollectionIteratingKey(1);
			var item = new Item { Key = 2 };

			collection.AddModel(item);
			collection.RemoveModel(item);

			Assert.False(collection.PendingListAdds.ContainsKey(2));

			collection.CurrentKey = null;
			collection.ResolvePendingLists();

			Assert.False(collection.ActiveModels.ContainsKey(2));
		}

		[Fact]
		public void RemoveModel_ShouldKeepOtherPendingModels_WhenLayerDoesNotExistYet()
		{
			var collection = CreateCollectionIteratingKey(1);
			var removed = new Item { Key = 2 };
			var kept = new Item { Key = 2 };

			collection.AddModel(removed);
			collection.AddModel(kept);
			collection.RemoveModel(removed);
			collection.CurrentKey = null;
			collection.ResolvePendingLists();

			Assert.Equal([kept], collection.ActiveModels[2]);
		}

		[Fact]
		public void AddModel_DoesNotDuplicate_WhenReAddedOnTheLayerBeingIterated()
		{
			var collection = CreateCollectionIteratingKey(1);
			var item = new Item { Key = 1 };
			collection.ActiveModels[1] = [item];

			collection.AddModel(item);
			collection.ResolvePendingModels();

			Assert.Equal([item], collection.ActiveModels[1]);
		}

		[Fact]
		public void AddModel_AddsTheModel_AfterRemovingOneThatWasNotThereYet()
		{
			var collection = CreateCollectionIteratingKey(1);
			var existing = new Item { Key = 1 };
			var item = new Item { Key = 1 };
			collection.ActiveModels[1] = [existing];

			collection.RemoveModel(item);
			collection.AddModel(item);
			collection.ResolvePendingModels();

			Assert.Equal([existing, item], collection.ActiveModels[1]);
		}

		[Fact]
		public void ForEachActive_VisitsModelsInKeyOrder_SkippingPendingRemovals()
		{
			var collection = new RunTimeCollection<Item>
			{
				CurrentKey = null,
				KeyFunction = item => item.Key
			};
			var first = new Item { Key = 1 };
			var second = new Item { Key = 2 };
			var removedDuringVisit = new Item { Key = 2 };
			collection.AddModel(second);
			collection.AddModel(removedDuringVisit);
			collection.AddModel(first);
			var visited = new List<Item>();

			collection.ForEachActive(item =>
			{
				visited.Add(item);

				if (item == second)
					collection.RemoveModel(removedDuringVisit);
			});

			Assert.Equal([first, second], visited);
			Assert.Null(collection.CurrentKey);
			Assert.Equal([second], collection.ActiveModels[2]);
		}
	}
}
