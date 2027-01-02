using Engine.Core.Assets.Enums;
using Engine.Core.Assets.Managers;
using Engine.Core.Assets.Models;
using Engine.Core.Assets.Services;
using Engine.Debugging.Enums;
using Engine.Debugging.Services.Contracts;
using EngineTests.RunTime;
using Microsoft.Xna.Framework;
using Moq;

namespace EngineTests.Core.Assets
{
	[Collection(GameCollection.Name)]
	public sealed class AssetLoadingManagerTests(GameFixture gameFixture) : GameTestBase(gameFixture)
	{
		private static readonly TimeSpan WorkerTimeout = TimeSpan.FromSeconds(5);

		private readonly Mock<ILoggingService> _loggingService = new();

		private (AssetLoadingManager manager, AssetService assetService) Create(AssetLoadingMode loadingMode)
		{
			var manager = new AssetLoadingManager(this.Game, this._loggingService.Object, loadingMode);
			var assetService = new AssetService(this._loggingService.Object, manager);
			_ = assetService.AddAssetType<FakeAsset>();

			return (manager, assetService);
		}

		private static AssetScope CreateScope(AssetService assetService, params string[] assetNames)
		{
			var result = assetService.CreateScope("Level");

			foreach (var assetName in assetNames)
				_ = assetService.AddToScope<FakeAsset>(assetName, result);

			return result;
		}

		private static void RunUntilDone(AssetLoadingManager manager, AssetScopeLoad load)
		{
			var deadline = DateTime.UtcNow + WorkerTimeout;

			while ((false == load.IsDone) &&
				   (DateTime.UtcNow < deadline))
			{
				manager.Update(new GameTime());
				Thread.Sleep(1);
			}
		}

		[Theory]
		[InlineData(AssetLoadingMode.MainThread)]
		[InlineData(AssetLoadingMode.WorkerThread)]
		public void LoadScope_IsDoneAtOnce_WhenEveryAssetIsLoaded(AssetLoadingMode loadingMode)
		{
			var (manager, assetService) = this.Create(loadingMode);
			using var disposableManager = manager;
			_ = assetService.Register("grass", () => new FakeAsset(), _ => { });
			var scope = assetService.CreateScope("Level");
			_ = assetService.Persist<FakeAsset>("grass", scope);

			var result = manager.LoadScope(scope);

			Assert.True(result.IsDone);
			Assert.Equal(1f, result.Progress);
			Assert.Equal(0, result.TotalCount);
			Assert.False(manager.IsLoadingOnWorkerThread);
		}

		[Fact]
		public void LoadScope_Throws_WhenTheScopeIsDestroyed()
		{
			var (manager, assetService) = this.Create(AssetLoadingMode.MainThread);
			using var disposableManager = manager;
			var scope = assetService.CreateScope("Level");
			assetService.DestroyScope(scope);

			Assert.Throws<ArgumentException>(() => manager.LoadScope(scope));
		}

		[Fact]
		public void MainThread_LoadsNothingUntilUpdate_ThenLoadsTheScopesAssets()
		{
			var (manager, assetService) = this.Create(AssetLoadingMode.MainThread);
			using var disposableManager = manager;
			_ = assetService.Register("grass", () => new FakeAsset(), _ => { });
			_ = assetService.Register("stone", () => new FakeAsset(), _ => { });
			var scope = CreateScope(assetService, "grass", "stone");

			var load = manager.LoadScope(scope);
			var loadedBeforeUpdate = assetService.IsLoaded<FakeAsset>("grass");
			manager.Update(new GameTime());

			Assert.False(loadedBeforeUpdate);
			Assert.True(load.IsDone);
			Assert.Equal((2, 2), (load.LoadedCount, load.TotalCount));
			Assert.True(assetService.IsLoaded<FakeAsset>("grass"));
			Assert.True(assetService.IsLoaded<FakeAsset>("stone"));
		}

		[Fact]
		public void MainThread_SpreadsLoadsAcrossFrames_WhenTheyGoOverTheFrameBudget()
		{
			var (manager, assetService) = this.Create(AssetLoadingMode.MainThread);
			using var disposableManager = manager;
			string[] assetNames = ["a", "b", "c"];

			foreach (var assetName in assetNames)
				_ = assetService.Register(assetName, () => { Thread.Sleep(10); return new FakeAsset(); }, _ => { });

			var load = manager.LoadScope(CreateScope(assetService, assetNames));

			manager.Update(new GameTime());

			Assert.Equal(1, load.LoadedCount);
			Assert.Equal(1f / 3, load.Progress, 3);
			Assert.False(load.IsDone);
		}

		[Fact]
		public void MainThread_CountsAndLogsAFailedAsset_AndLoadsTheRest()
		{
			var (manager, assetService) = this.Create(AssetLoadingMode.MainThread);
			using var disposableManager = manager;
			_ = assetService.Register<FakeAsset>("broken", () => throw new InvalidOperationException("bad file"), _ => { });
			_ = assetService.Register("grass", () => new FakeAsset(), _ => { });
			var load = manager.LoadScope(CreateScope(assetService, "broken", "grass"));

			RunUntilDone(manager, load);

			Assert.True(load.IsDone);
			Assert.Equal(["broken"], load.FailedAssetNames);
			Assert.Equal(1, load.LoadedCount);
			this._loggingService.Verify(e => e.Log(LogLevel.Error, nameof(AssetLoadingManager), It.Is<string>(m => m.Contains("'broken'") && m.Contains("bad file"))), Times.Once);
		}

		[Fact]
		public void WorkerThread_LoadsOnAnotherThread_AndKeepsTheAssetsOnlyInUpdate()
		{
			var (manager, assetService) = this.Create(AssetLoadingMode.WorkerThread);
			using var disposableManager = manager;
			var mainThreadId = Environment.CurrentManagedThreadId;
			var loadThreadId = mainThreadId;
			using var loaded = new ManualResetEventSlim();
			_ = assetService.Register("grass", () => { loadThreadId = Environment.CurrentManagedThreadId; loaded.Set(); return new FakeAsset(); }, _ => { });
			var scope = CreateScope(assetService, "grass");

			var load = manager.LoadScope(scope);
			var isLoadingAfterStart = manager.IsLoadingOnWorkerThread;
			Assert.True(loaded.Wait(WorkerTimeout));
			Thread.Sleep(20);
			var keptBeforeUpdate = assetService.IsLoaded<FakeAsset>("grass");
			RunUntilDone(manager, load);

			Assert.True(isLoadingAfterStart);
			Assert.False(keptBeforeUpdate);
			Assert.NotEqual(mainThreadId, loadThreadId);
			Assert.True(load.IsDone);
			Assert.True(assetService.IsLoaded<FakeAsset>("grass"));
			Assert.False(manager.IsLoadingOnWorkerThread);
		}

		[Fact]
		public void WorkerThread_CountsAFailedAsset_AndStopsLoading()
		{
			var (manager, assetService) = this.Create(AssetLoadingMode.WorkerThread);
			using var disposableManager = manager;
			_ = assetService.Register<FakeAsset>("broken", () => throw new InvalidOperationException("bad file"), _ => { });

			var load = manager.LoadScope(CreateScope(assetService, "broken"));
			RunUntilDone(manager, load);

			Assert.True(load.IsDone);
			Assert.Equal(["broken"], load.FailedAssetNames);
			Assert.False(manager.IsLoadingOnWorkerThread);
		}

		[Fact]
		public void WorkerThread_AssetServiceRefusesToLoadAnotherAssetOrSweep_UntilTheLoadIsDone()
		{
			var (manager, assetService) = this.Create(AssetLoadingMode.WorkerThread);
			using var disposableManager = manager;
			using var release = new ManualResetEventSlim();
			_ = assetService.Register("slow", () => { release.Wait(WorkerTimeout); return new FakeAsset(); }, _ => { });
			_ = assetService.Register("other", () => new FakeAsset(), _ => { });
			var load = manager.LoadScope(CreateScope(assetService, "slow"));
			var holder = new object();

			var checkedOutWhileLoading = assetService.TryCheckout<FakeAsset>("other", holder, out _);
			release.Set();
			RunUntilDone(manager, load);
			var checkedOutAfterLoading = assetService.TryCheckout<FakeAsset>("other", holder, out _);

			Assert.False(checkedOutWhileLoading);
			Assert.True(checkedOutAfterLoading);
			this._loggingService.Verify(e => e.Log(LogLevel.Warn, nameof(AssetService), It.Is<string>(m => m.Contains("'other'"))), Times.Once);
		}
	}
}
