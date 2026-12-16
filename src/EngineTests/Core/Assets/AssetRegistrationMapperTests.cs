using Engine.Core.Assets;
using Engine.Core.Assets.Models;
using Engine.Core.Assets.Models.BuiltIn;
using Engine.Core.Assets.Services;
using Engine.Core.Assets.Services.Contracts;
using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Services;
using Engine.Core.Initialization.Services.Contracts;
using Engine.Debugging.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Moq;

namespace EngineTests.Core.Assets
{
	public class AssetRegistrationMapperTests
	{
		private sealed class CustomAsset : AssetType;

		private static ContentManagerLinkage Link(string contentManagerName, string contentName)
		{
			var result = new ContentManagerLinkage
			{
				ContentManagerName = contentManagerName,
				ContentName = contentName,
			};

			return result;
		}

		private static GameServiceContainer CreateGameServices(out AssetService assetService)
		{
			assetService = new AssetService(new Mock<ILoggingService>().Object);
			var instructions = new LoadingInstructions
			{
				ContentManagers = new Dictionary<string, ContentManager> { ["Game"] = new ContentManager(new GameServiceContainer()) },
				ControlLinkages = [],
				FontLinkages = [Link("Game", "Mono")],
				TilesetLinkages = [],
				ImageLinkages = [Link("Game", "Hero")],
			};
			var gameServices = new GameServiceContainer();
			gameServices.AddService(typeof(IAssetService), assetService);
			gameServices.AddService(typeof(ILoggingService), new Mock<ILoggingService>().Object);
			gameServices.AddService(typeof(ILoadingInstructionsService), new LoadingInstructionsService(instructions));

			return gameServices;
		}

		[Fact]
		public void LoadAssetRegistrations_AppliesEveryRegistration()
		{
			var gameServices = CreateGameServices(out var assetService);

			AssetRegistrationMapper.LoadAssetRegistrations(gameServices, [AssetRegistration.For<CustomAsset>()]);

			Assert.False(assetService.AddAssetType<CustomAsset>());
		}

		[Fact]
		public void LoadAssetRegistrations_SkipsATypeThatWasAlreadyAdded()
		{
			var gameServices = CreateGameServices(out var assetService);
			_ = assetService.AddAssetType<CustomAsset>();

			var exception = Record.Exception(() => AssetRegistrationMapper.LoadAssetRegistrations(gameServices, [AssetRegistration.For<CustomAsset>()]));

			Assert.Null(exception);
		}

		[Fact]
		public void LoadEngineAssetRegistrations_AddsEveryBuiltInAssetType()
		{
			var gameServices = CreateGameServices(out var assetService);

			AssetRegistrationMapper.LoadEngineAssetRegistrations(gameServices);

			Assert.False(assetService.AddAssetType<TextureAsset>());
			Assert.False(assetService.AddAssetType<SpriteFontAsset>());
			Assert.False(assetService.AddAssetType<SoundEffectAsset>());
			Assert.False(assetService.AddAssetType<SongAsset>());
			Assert.False(assetService.AddAssetType<ShaderAsset>());
		}

		[Fact]
		public void LoadEngineAssetRegistrations_RegistersTheImagesAndFontsOfTheContent()
		{
			var gameServices = CreateGameServices(out var assetService);

			AssetRegistrationMapper.LoadEngineAssetRegistrations(gameServices);

			Assert.Equal(["Hero"], assetService.GetAssetNames<TextureAsset>());
			Assert.Equal(["Mono"], assetService.GetAssetNames<SpriteFontAsset>());
			Assert.False(assetService.IsLoaded<TextureAsset>("Hero"));
		}

		[Fact]
		public void LoadAssetRegistrations_ThrowsNamingTheService_WhenTheAssetServiceIsMissing()
		{
			var gameServices = CreateGameServices(out _);
			gameServices.RemoveService(typeof(IAssetService));

			var exception = Assert.Throws<InvalidOperationException>(() => AssetRegistrationMapper.LoadAssetRegistrations(gameServices, []));

			Assert.Contains(nameof(IAssetService), exception.Message);
		}

		[Fact]
		public void LoadEngineAssetRegistrations_ThrowsNamingTheService_WhenTheLoadingInstructionsServiceIsMissing()
		{
			var gameServices = CreateGameServices(out _);
			gameServices.RemoveService(typeof(ILoadingInstructionsService));

			var exception = Assert.Throws<InvalidOperationException>(() => AssetRegistrationMapper.LoadEngineAssetRegistrations(gameServices));

			Assert.Contains(nameof(ILoadingInstructionsService), exception.Message);
		}
	}
}
