using Engine.Core.Assets.Models;

namespace EngineTests.Core.Assets
{
	public class AssetEntryTests
	{
		private sealed class FakeAsset : AssetType;

		private static AssetEntry CreateEntry()
		{
			var entry = new AssetEntry
			{
				Name = "grass",
				Load = () => new FakeAsset(),
				Unload = _ => { },
			};

			return entry;
		}

		[Fact]
		public void CheckOut_TracksTheHolderOnce_WhenTheSameHolderChecksOutAgain()
		{
			var entry = CreateEntry();
			var holder = new object();

			_ = entry.CheckOut(holder);
			_ = entry.CheckOut(holder);
			_ = entry.CheckOut(holder);

			Assert.Equal(1, entry.HolderCount);
		}

		[Fact]
		public void CheckOut_TracksEachHolder_WhenDifferentHoldersCheckOut()
		{
			var entry = CreateEntry();
			var firstHolder = new object();
			var secondHolder = new object();

			_ = entry.CheckOut(firstHolder);
			_ = entry.CheckOut(secondHolder);

			Assert.Equal(2, entry.HolderCount);
		}

		[Fact]
		public void UnloadIfUnused_KeepsTheAsset_WhenTheSameHolderCheckedOutTwice()
		{
			var entry = CreateEntry();
			var holder = new object();
			_ = entry.CheckOut(holder);
			_ = entry.CheckOut(holder);

			entry.UnloadIfUnused();

			Assert.True(entry.IsLoaded);
			GC.KeepAlive(holder);
		}
	}
}
