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

			Assert.False(collection._pendingListAdds.ContainsKey(2));

			collection.CurrentKey = null;
			collection.ResolvePendingLists();

			Assert.False(collection._activeModels.ContainsKey(2));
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

			Assert.Equal([kept], collection._activeModels[2]);
		}
	}
}
