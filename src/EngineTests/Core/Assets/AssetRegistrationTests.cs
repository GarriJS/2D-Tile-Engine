using Engine.Core.Assets.Models;
using Engine.Core.Assets.Services;
using Engine.Core.Assets.Services.Contracts;
using Engine.Debugging.Services.Contracts;
using Moq;

namespace EngineTests.Core.Assets
{
	public class AssetRegistrationTests
	{
		private sealed class FakeAsset : AssetType;

		private sealed class FakeProvider(params string[] assetNames) : IAssetProvider<FakeAsset>
		{
			public IList<string> GetAssetNames()
			{
				return assetNames;
			}

			public FakeAsset Load(string assetName)
			{
				return new FakeAsset();
			}

			public void Unload(string assetName, FakeAsset asset)
			{
			}
		}

		[Fact]
		public void Apply_AddsTheAssetType_AndRegistersEveryAssetOfTheProvider()
		{
			var assetService = new AssetService(new Mock<ILoggingService>().Object);
			var registration = AssetRegistration.For(new FakeProvider("grass", "stone"));

			registration.Apply(assetService);

			Assert.False(assetService.AddAssetType<FakeAsset>());
			Assert.Equal(["grass", "stone"], assetService.GetAssetNames<FakeAsset>().OrderBy(e => e));
		}

		[Fact]
		public void Apply_AddsTheAssetType_WhenThereIsNoProvider()
		{
			var assetService = new AssetService(new Mock<ILoggingService>().Object);
			var registration = AssetRegistration.For<FakeAsset>();

			registration.Apply(assetService);

			Assert.False(assetService.AddAssetType<FakeAsset>());
			Assert.Empty(assetService.GetAssetNames<FakeAsset>());
		}

		[Fact]
		public void Apply_CanBeDoneTwice_WithoutRegisteringAnAssetTwice()
		{
			var assetService = new AssetService(new Mock<ILoggingService>().Object);
			var registration = AssetRegistration.For(new FakeProvider("grass"));

			registration.Apply(assetService);
			registration.Apply(assetService);

			Assert.Equal(["grass"], assetService.GetAssetNames<FakeAsset>());
		}

		[Fact]
		public void Apply_Throws_WhenThereIsNoAssetService()
		{
			var registration = AssetRegistration.For<FakeAsset>();

			Assert.Throws<ArgumentNullException>(() => registration.Apply(null!));
		}
	}
}
