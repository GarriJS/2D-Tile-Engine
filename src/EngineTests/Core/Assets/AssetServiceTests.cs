using Engine.Core.Assets.Models;
using Engine.Core.Assets.Models.BuiltIn;
using Engine.Core.Assets.Services;
using Engine.Core.Assets.Services.Contracts;
using Engine.Debugging.Enums;
using Engine.Debugging.Services.Contracts;
using Moq;
using System.Runtime.CompilerServices;

namespace EngineTests.Core.Assets
{
	public class AssetServiceTests
	{
		private class FakeAsset : AssetType;

		private sealed class DerivedFakeAsset : FakeAsset;

		private sealed class SheetAsset : AssetType;

		private sealed class OtherAsset : AssetType;

		private sealed class Counter
		{
			public int Loads { get; set; }

			public int Unloads { get; set; }
		}

		private sealed class FakeProvider(params string[] assetNames) : IAssetProvider<FakeAsset>
		{
			public List<string> Loaded { get; } = [];

			public List<string> Unloaded { get; } = [];

			public IList<string> Conflicts { get; set; } = [];

			public IList<string> GetAssetNames()
			{
				return assetNames;
			}

			public IList<string> GetConflictingAssetNames()
			{
				return this.Conflicts;
			}

			public FakeAsset Load(string assetName)
			{
				this.Loaded.Add(assetName);

				return new FakeAsset();
			}

			public void Unload(string assetName, FakeAsset asset)
			{
				this.Unloaded.Add(assetName);
			}
		}

		private static (AssetService service, Counter counter) CreateService(string assetName = "grass")
		{
			var service = new AssetService(new Mock<ILoggingService>().Object);
			var counter = new Counter();
			_ = service.AddAssetType<FakeAsset>();
			_ = service.Register(assetName, () => { counter.Loads++; return new FakeAsset(); }, _ => counter.Unloads++);

			return (service, counter);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private static void CheckoutAndDrop<TAsset>(AssetService service, string assetName) where TAsset : AssetType
		{
			var holder = new object();
			_ = service.TryCheckout<TAsset>(assetName, holder, out _);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private static void CreateScopeAndDrop(AssetService service)
		{
			var scope = service.CreateScope("Dropped");
			_ = service.Persist<FakeAsset>("grass", scope);
		}

		[Fact]
		public void AddAssetType_ReturnsTrue_ForANewType()
		{
			var service = new AssetService(new Mock<ILoggingService>().Object);

			var added = service.AddAssetType<FakeAsset>();

			Assert.True(added);
		}

		[Fact]
		public void GetAssetNames_ReturnsTheNamesRegisteredUnderTheType()
		{
			var (service, _) = CreateService("grass");
			_ = service.Register("stone", () => new FakeAsset(), _ => { });
			_ = service.AddAssetType<OtherAsset>();
			_ = service.Register("moss", () => new OtherAsset(), _ => { });

			var result = service.GetAssetNames<FakeAsset>();

			Assert.Equal(["grass", "stone"], result.OrderBy(e => e));
		}

		[Fact]
		public void GetAssetNames_IncludesTheAssetsOfAProvider_WithoutLoadingThem()
		{
			var service = new AssetService(new Mock<ILoggingService>().Object);
			_ = service.AddAssetType<FakeAsset>();
			var provider = new FakeProvider("grass", "stone");
			_ = service.AddProvider(provider);

			var result = service.GetAssetNames<FakeAsset>();

			Assert.Equal(["grass", "stone"], result.OrderBy(e => e));
			Assert.Empty(provider.Loaded);
		}

		[Fact]
		public void GetAssetNames_ReturnsNothing_ForATypeThatWasNotAdded()
		{
			var service = new AssetService(new Mock<ILoggingService>().Object);

			var result = service.GetAssetNames<FakeAsset>();

			Assert.Empty(result);
		}

		[Fact]
		public void AddAssetType_ReturnsFalse_WhenTheTypeWasAlreadyAdded()
		{
			var (service, _) = CreateService();

			var added = service.AddAssetType<FakeAsset>();

			Assert.False(added);
		}

		[Fact]
		public void Register_ReturnsTrue_ForABuiltInType()
		{
			var service = new AssetService(new Mock<ILoggingService>().Object);
			_ = service.AddAssetType<SoundEffectAsset>();

			var registered = service.Register<SoundEffectAsset>("boom", () => null!, _ => { });

			Assert.True(registered);
		}

		[Fact]
		public void Register_ReturnsFalse_WhenTheTypeWasNotAdded()
		{
			var service = new AssetService(new Mock<ILoggingService>().Object);

			var registered = service.Register("grass", () => new FakeAsset(), _ => { });

			Assert.False(registered);
		}

		[Fact]
		public void Register_ReturnsFalse_WhenTheNameIsTakenInTheSameType()
		{
			var (service, _) = CreateService();

			var registered = service.Register("grass", () => new FakeAsset(), _ => { });

			Assert.False(registered);
		}

		[Fact]
		public void Register_DoesNotLoadTheAsset()
		{
			var (service, counter) = CreateService();

			Assert.False(service.IsLoaded<FakeAsset>("grass"));
			Assert.Equal(0, counter.Loads);
		}

		[Fact]
		public void Register_AllowsTheSameName_InDifferentTypes()
		{
			var (service, _) = CreateService();
			_ = service.AddAssetType<OtherAsset>();

			var registered = service.Register("grass", () => new OtherAsset(), _ => { });

			Assert.True(registered);
		}

		[Fact]
		public void TryCheckout_ReturnsTheAssetOfTheRequestedType_WithItsName()
		{
			var (service, _) = CreateService();
			var holder = new object();

			var found = service.TryCheckout<FakeAsset>("grass", holder, out var asset);

			Assert.True(found);
			Assert.NotNull(asset);
			Assert.Equal("grass", asset.Name);
			GC.KeepAlive(holder);
		}

		[Fact]
		public void TryCheckout_KeepsTwoTypesWithTheSameNameApart()
		{
			var (service, _) = CreateService();
			_ = service.AddAssetType<SheetAsset>();
			_ = service.Register("grass", () => new SheetAsset(), _ => { });
			var holder = new object();

			_ = service.TryCheckout<FakeAsset>("grass", holder, out var fake);
			_ = service.TryCheckout<SheetAsset>("grass", holder, out var tileset);

			Assert.NotNull(fake);
			Assert.NotNull(tileset);
			Assert.Equal("grass", fake.Name);
			Assert.Equal("grass", tileset.Name);
			GC.KeepAlive(holder);
		}

		[Fact]
		public void TryCheckout_LooksUpByTheExactType_NotItsBaseType()
		{
			var (service, counter) = CreateService();
			_ = service.AddAssetType<DerivedFakeAsset>();
			_ = service.Register("grass", () => new DerivedFakeAsset(), _ => { });
			_ = service.Register("moss", () => new DerivedFakeAsset(), _ => { });

			var foundByBase = service.TryCheckout<FakeAsset>("moss", new object(), out var baseAsset);
			var foundByDerived = service.TryCheckout<DerivedFakeAsset>("moss", new object(), out var derivedAsset);

			Assert.False(foundByBase);
			Assert.Null(baseAsset);
			Assert.True(foundByDerived);
			Assert.NotNull(derivedAsset);
			Assert.Equal(0, counter.Loads);
		}

		[Fact]
		public void TryCheckout_LoadsOnce_ForEveryHolder()
		{
			var (service, counter) = CreateService();
			var firstHolder = new object();
			var secondHolder = new object();

			_ = service.TryCheckout<FakeAsset>("grass", firstHolder, out var first);
			_ = service.TryCheckout<FakeAsset>("grass", secondHolder, out var second);

			Assert.Same(first, second);
			Assert.Equal(1, counter.Loads);
			GC.KeepAlive(firstHolder);
			GC.KeepAlive(secondHolder);
		}

		[Fact]
		public void TryCheckout_Throws_WhenLoadingProducesNothing()
		{
			var service = new AssetService(new Mock<ILoggingService>().Object);
			_ = service.AddAssetType<SoundEffectAsset>();
			_ = service.Register<SoundEffectAsset>("boom", () => null!, _ => { });

			Assert.Throws<InvalidOperationException>(() => service.TryCheckout<SoundEffectAsset>("boom", new object(), out _));
		}

		[Fact]
		public void TryCheckout_ReturnsFalse_ForAnUnknownAsset()
		{
			var (service, _) = CreateService();

			var found = service.TryCheckout<FakeAsset>("missing", new object(), out var asset);

			Assert.False(found);
			Assert.Null(asset);
		}

		[Fact]
		public void TryCheckout_ReturnsFalse_ForAnAssetOfAnotherType()
		{
			var (service, counter) = CreateService();
			_ = service.AddAssetType<OtherAsset>();

			var found = service.TryCheckout<OtherAsset>("grass", new object(), out var asset);

			Assert.False(found);
			Assert.Null(asset);
			Assert.Equal(0, counter.Loads);
		}

		[Fact]
		public void TryCheckout_ReturnsFalse_ForATypeThatWasNotAdded()
		{
			var service = new AssetService(new Mock<ILoggingService>().Object);

			var found = service.TryCheckout<FakeAsset>("grass", new object(), out var asset);

			Assert.False(found);
			Assert.Null(asset);
		}

		[Fact]
		public void Sweep_KeepsTheAsset_WhileAHolderIsAlive()
		{
			var (service, counter) = CreateService();
			var holder = new object();
			_ = service.TryCheckout<FakeAsset>("grass", holder, out _);

			service.Sweep();

			Assert.True(service.IsLoaded<FakeAsset>("grass"));
			Assert.Equal(0, counter.Unloads);
			GC.KeepAlive(holder);
		}

		[Fact]
		public void CollectAndSweep_UnloadsTheAsset_WhenEveryHolderIsGone()
		{
			var (service, counter) = CreateService();
			CheckoutAndDrop<FakeAsset>(service, "grass");
			CheckoutAndDrop<FakeAsset>(service, "grass");

			service.CollectAndSweep();

			Assert.False(service.IsLoaded<FakeAsset>("grass"));
			Assert.Equal(1, counter.Unloads);
		}

		[Fact]
		public void CollectAndSweep_KeepsTheAsset_WhileOneHolderRemains()
		{
			var (service, counter) = CreateService();
			var holder = new object();
			_ = service.TryCheckout<FakeAsset>("grass", holder, out _);
			CheckoutAndDrop<FakeAsset>(service, "grass");

			service.CollectAndSweep();

			Assert.True(service.IsLoaded<FakeAsset>("grass"));
			Assert.Equal(0, counter.Unloads);
			GC.KeepAlive(holder);
		}

		[Fact]
		public void CollectAndSweep_OnlyUnloadsTheAssetOfTheTypeThatWasDropped()
		{
			var (service, _) = CreateService();
			_ = service.AddAssetType<SheetAsset>();
			_ = service.Register("grass", () => new SheetAsset(), _ => { });
			var holder = new object();
			_ = service.TryCheckout<SheetAsset>("grass", holder, out _);
			CheckoutAndDrop<FakeAsset>(service, "grass");

			service.CollectAndSweep();

			Assert.False(service.IsLoaded<FakeAsset>("grass"));
			Assert.True(service.IsLoaded<SheetAsset>("grass"));
			GC.KeepAlive(holder);
		}

		[Fact]
		public void TryCheckout_LoadsAgain_AfterTheAssetWasUnloaded()
		{
			var (service, counter) = CreateService();
			CheckoutAndDrop<FakeAsset>(service, "grass");
			service.CollectAndSweep();
			var holder = new object();

			_ = service.TryCheckout<FakeAsset>("grass", holder, out _);

			Assert.True(service.IsLoaded<FakeAsset>("grass"));
			Assert.Equal(2, counter.Loads);
			GC.KeepAlive(holder);
		}

		[Fact]
		public void CreateScope_ReturnsALiveScope_TheServiceKeeps()
		{
			var (service, _) = CreateService();

			var scope = service.CreateScope("Level 1");

			Assert.Equal("Level 1", scope.Name);
			Assert.False(scope.IsDestroyed);
			Assert.Contains(scope, service.Scopes);
		}

		[Fact]
		public void Persist_LoadsTheAsset_AndKeepsItWithoutHolders()
		{
			var (service, counter) = CreateService();
			var scope = service.CreateScope("Level 1");

			var persisted = service.Persist<FakeAsset>("grass", scope);
			service.CollectAndSweep();

			Assert.True(persisted);
			Assert.True(service.IsLoaded<FakeAsset>("grass"));
			Assert.Equal(1, counter.Loads);
			Assert.Equal(0, counter.Unloads);
		}

		[Fact]
		public void Persist_KeepsTheAsset_WhenTheCallerDropsTheScope()
		{
			var (service, _) = CreateService();
			CreateScopeAndDrop(service);

			service.CollectAndSweep();

			Assert.True(service.IsLoaded<FakeAsset>("grass"));
			Assert.Single(service.Scopes);
		}

		[Fact]
		public void Persist_ReturnsFalse_ForAnUnknownAsset()
		{
			var (service, _) = CreateService();
			var scope = service.CreateScope("Level 1");

			var persisted = service.Persist<FakeAsset>("missing", scope);

			Assert.False(persisted);
		}

		[Fact]
		public void Persist_LoadsOnce_WhenTheScopePersistsTheAssetTwice()
		{
			var (service, counter) = CreateService();
			var scope = service.CreateScope("Level 1");

			_ = service.Persist<FakeAsset>("grass", scope);
			_ = service.Persist<FakeAsset>("grass", scope);
			service.DestroyScope(scope);
			service.Sweep();

			Assert.Equal(1, counter.Loads);
			Assert.Equal(1, counter.Unloads);
		}

		[Fact]
		public void Persist_Throws_ForADestroyedScope()
		{
			var (service, _) = CreateService();
			var scope = service.CreateScope("Level 1");
			service.DestroyScope(scope);

			Assert.Throws<ArgumentException>(() => service.Persist<FakeAsset>("grass", scope));
		}

		[Fact]
		public void Persist_Throws_ForAScopeOfAnotherService()
		{
			var (service, _) = CreateService();
			var (otherService, _) = CreateService();
			var scope = otherService.CreateScope("Level 1");

			Assert.Throws<ArgumentException>(() => service.Persist<FakeAsset>("grass", scope));
		}

		[Fact]
		public void DestroyScope_UnloadsTheAssetOnTheNextSweep_WithoutACollection()
		{
			var (service, counter) = CreateService();
			var scope = service.CreateScope("Level 1");
			_ = service.Persist<FakeAsset>("grass", scope);

			service.DestroyScope(scope);

			Assert.True(scope.IsDestroyed);
			Assert.Empty(service.Scopes);
			Assert.True(service.IsLoaded<FakeAsset>("grass"));
			service.Sweep();
			Assert.False(service.IsLoaded<FakeAsset>("grass"));
			Assert.Equal(1, counter.Unloads);
		}

		[Fact]
		public void DestroyScope_KeepsTheAsset_WhileAnotherScopePersistsIt()
		{
			var (service, _) = CreateService();
			var firstScope = service.CreateScope("First");
			var secondScope = service.CreateScope("Second");
			_ = service.Persist<FakeAsset>("grass", firstScope);
			_ = service.Persist<FakeAsset>("grass", secondScope);

			service.DestroyScope(firstScope);
			service.Sweep();

			Assert.True(service.IsLoaded<FakeAsset>("grass"));
		}

		[Fact]
		public void DestroyScope_KeepsTheAsset_WhileAHolderIsAlive()
		{
			var (service, _) = CreateService();
			var scope = service.CreateScope("Level 1");
			var holder = new object();
			_ = service.Persist<FakeAsset>("grass", scope);
			_ = service.TryCheckout<FakeAsset>("grass", holder, out _);

			service.DestroyScope(scope);
			service.Sweep();

			Assert.True(service.IsLoaded<FakeAsset>("grass"));
			GC.KeepAlive(holder);
		}

		[Fact]
		public void DestroyScope_CanBeCalledTwice()
		{
			var (service, _) = CreateService();
			var scope = service.CreateScope("Level 1");

			service.DestroyScope(scope);
			service.DestroyScope(scope);

			Assert.True(scope.IsDestroyed);
		}

		[Fact]
		public void AddProvider_RegistersEveryAssetWithoutLoadingAny()
		{
			var service = new AssetService(new Mock<ILoggingService>().Object);
			_ = service.AddAssetType<FakeAsset>();
			var provider = new FakeProvider("grass", "stone");

			var added = service.AddProvider(provider);

			Assert.True(added);
			Assert.False(service.IsLoaded<FakeAsset>("grass"));
			Assert.False(service.IsLoaded<FakeAsset>("stone"));
			Assert.Empty(provider.Loaded);
		}

		[Fact]
		public void AddProvider_LogsAWarningNamingTheAsset_WhenTheNameIsAlreadyRegistered()
		{
			var loggingService = new Mock<ILoggingService>();
			var service = new AssetService(loggingService.Object);
			_ = service.AddAssetType<FakeAsset>();
			_ = service.AddProvider(new FakeProvider("grass"));

			_ = service.AddProvider(new FakeProvider("grass"));

			loggingService.Verify(e => e.Log(LogLevel.Warn, nameof(AssetService), It.Is<string>(message => message.Contains("'grass'"))), Times.Once);
		}

		[Fact]
		public void AddProvider_LogsAWarningNamingTheAsset_WhenTheProviderReportsAConflict()
		{
			var loggingService = new Mock<ILoggingService>();
			var service = new AssetService(loggingService.Object);
			_ = service.AddAssetType<FakeAsset>();
			var provider = new FakeProvider("hero")
			{
				Conflicts = ["hero"],
			};

			_ = service.AddProvider(provider);

			loggingService.Verify(e => e.Log(LogLevel.Warn, nameof(AssetService), It.Is<string>(message => message.Contains("'hero'"))), Times.Once);
		}

		[Fact]
		public void AddProvider_ReturnsFalse_WhenTheTypeWasNotAdded()
		{
			var service = new AssetService(new Mock<ILoggingService>().Object);

			var added = service.AddProvider(new FakeProvider("grass"));

			Assert.False(added);
		}

		[Fact]
		public void AddProvider_LoadsAndUnloadsThroughTheProvider_ByAssetName()
		{
			var service = new AssetService(new Mock<ILoggingService>().Object);
			_ = service.AddAssetType<FakeAsset>();
			var provider = new FakeProvider("grass", "stone");
			_ = service.AddProvider(provider);

			CheckoutAndDrop<FakeAsset>(service, "stone");
			service.CollectAndSweep();

			Assert.Equal(["stone"], provider.Loaded);
			Assert.Equal(["stone"], provider.Unloaded);
		}

		[Fact]
		public void AddProvider_KeepsTheExistingAsset_WhenANameIsAlreadyRegistered()
		{
			var (service, counter) = CreateService("grass");
			var provider = new FakeProvider("grass");
			_ = service.AddProvider(provider);
			var holder = new object();

			_ = service.TryCheckout<FakeAsset>("grass", holder, out _);

			Assert.Equal(1, counter.Loads);
			Assert.Empty(provider.Loaded);
			GC.KeepAlive(holder);
		}

		[Fact]
		public void AddProvider_RegistersTheAssetsOfASecondProvider_UnderTheSameType()
		{
			var service = new AssetService(new Mock<ILoggingService>().Object);
			_ = service.AddAssetType<FakeAsset>();
			var images = new FakeProvider("hero", "grass");
			var tilesets = new FakeProvider("grass", "stone");

			_ = service.AddProvider(images);
			_ = service.AddProvider(tilesets);
			CheckoutAndDrop<FakeAsset>(service, "grass");
			service.CollectAndSweep();

			Assert.Equal(["grass", "hero", "stone"], service.GetAssetNames<FakeAsset>().OrderBy(e => e));
			Assert.Equal(["grass"], images.Loaded);
			Assert.Empty(tilesets.Loaded);
		}

		[Fact]
		public void CustomAssetType_CanBeAdded_AndItsAssetsCheckedOut()
		{
			var service = new AssetService(new Mock<ILoggingService>().Object);
			var customAsset = new OtherAsset();
			_ = service.AddAssetType<OtherAsset>();
			_ = service.Register("one", () => customAsset, _ => { });
			var holder = new object();

			var found = service.TryCheckout<OtherAsset>("one", holder, out var asset);

			Assert.True(found);
			Assert.Same(customAsset, asset);
			Assert.Equal("one", asset.Name);
			GC.KeepAlive(holder);
		}
	}
}
