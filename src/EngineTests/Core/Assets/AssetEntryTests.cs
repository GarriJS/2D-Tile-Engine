using Engine.Core.Assets.Models;
using System.Runtime.CompilerServices;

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

		[MethodImpl(MethodImplOptions.NoInlining)]
		private static void CheckOutAndDrop(AssetEntry entry, int holderCount)
		{
			for (var i = 0; i < holderCount; i++)
				_ = entry.CheckOut(new object());
		}

		[Fact]
		public void CheckOut_ForgetsCollectedHolders_WithoutASweep()
		{
			var entry = CreateEntry();
			CheckOutAndDrop(entry, 1000);
			GC.Collect();
			GC.WaitForPendingFinalizers();

			CheckOutAndDrop(entry, 1000);

			// Without pruning on checkout this would be 2000, as nothing sweeps the first 1000.
			Assert.InRange(entry.HolderCount, 0, 1000);
		}

		[Fact]
		public void CheckOut_KeepsLiveHolders_WhenItForgetsCollectedOnes()
		{
			var entry = CreateEntry();
			var liveHolders = new List<object>();

			for (var i = 0; i < 300; i++)
			{
				var holder = new object();
				liveHolders.Add(holder);
				_ = entry.CheckOut(holder);
			}

			GC.Collect();
			entry.UnloadIfUnused();

			Assert.Equal(300, entry.HolderCount);
			Assert.True(entry.IsLoaded);
			GC.KeepAlive(liveHolders);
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
