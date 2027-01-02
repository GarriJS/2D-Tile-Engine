using Engine.Core.Assets.Models;
using Engine.Core.Assets.Services;
using Engine.Core.Assets.Services.Contracts;
using Engine.Debugging.Services.Contracts;
using Moq;

namespace EngineTests.Core.Assets
{
	public sealed class AssetRegistrationTests
	{
		[Fact]
		public void Apply_AddsTheAssetType_AndRegistersEveryAssetOfTheProvider()
		{
			var assetService = new AssetService(new Mock<ILoggingService>().Object, new Mock<IAssetLoadingService>().Object);
			var registration = AssetRegistration.For(new FakeProvider("grass", "stone"));

			registration.Apply(assetService);

			Assert.False(assetService.AddAssetType<FakeAsset>());
			Assert.Equal(["grass", "stone"], assetService.GetAssetNames<FakeAsset>().OrderBy(e => e));
		}

		[Fact]
		public void Apply_AddsTheAssetType_WhenThereIsNoProvider()
		{
			var assetService = new AssetService(new Mock<ILoggingService>().Object, new Mock<IAssetLoadingService>().Object);
			var registration = AssetRegistration.For<FakeAsset>();

			registration.Apply(assetService);

			Assert.False(assetService.AddAssetType<FakeAsset>());
			Assert.Empty(assetService.GetAssetNames<FakeAsset>());
		}

		[Fact]
		public void Apply_CanBeDoneTwice_WithoutRegisteringAnAssetTwice()
		{
			var assetService = new AssetService(new Mock<ILoggingService>().Object, new Mock<IAssetLoadingService>().Object);
			var registration = AssetRegistration.For(new FakeProvider("grass"));

			registration.Apply(assetService);
			registration.Apply(assetService);

			Assert.Equal(["grass"], assetService.GetAssetNames<FakeAsset>());
		}

		[Fact]
		public void AssetType_IsTheTypeTheRegistrationIsFor()
		{
			var withProvider = AssetRegistration.For(new FakeProvider("grass"));
			var withoutProvider = AssetRegistration.For<OtherAsset>();

			Assert.Equal(typeof(FakeAsset), withProvider.AssetType);
			Assert.Equal(typeof(OtherAsset), withoutProvider.AssetType);
		}

		[Fact]
		public void Apply_Throws_WhenThereIsNoAssetService()
		{
			var registration = AssetRegistration.For<FakeAsset>();

			Assert.Throws<ArgumentNullException>(() => registration.Apply(null!));
		}
	}
}
