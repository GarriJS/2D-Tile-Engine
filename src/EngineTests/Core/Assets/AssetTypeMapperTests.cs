using Engine.Core.Assets;
using Engine.Core.Assets.Models;
using Engine.Core.Assets.Models.BuiltIn;
using Engine.Core.Assets.Services;
using Engine.Core.Assets.Services.Contracts;
using Microsoft.Xna.Framework;

namespace EngineTests.Core.Assets
{
	public class AssetTypeMapperTests
	{
		private sealed class CustomAsset : AssetType;

		private static GameServiceContainer CreateGameServices(out AssetService assetService)
		{
			assetService = new AssetService();
			var gameServices = new GameServiceContainer();
			gameServices.AddService(typeof(IAssetService), assetService);

			return gameServices;
		}

		[Fact]
		public void LoadAssetTypes_AddsEveryTypeTheProviderReturns()
		{
			var gameServices = CreateGameServices(out var assetService);

			AssetTypeMapper.LoadAssetTypes(gameServices, _ => [typeof(CustomAsset), typeof(TextureAsset)]);

			Assert.False(assetService.AddAssetType<CustomAsset>());
			Assert.False(assetService.AddAssetType<TextureAsset>());
		}

		[Fact]
		public void LoadAssetTypes_PassesTheGameServicesToTheProvider()
		{
			var gameServices = CreateGameServices(out _);
			GameServiceContainer? received = null;

			AssetTypeMapper.LoadAssetTypes(gameServices, e => { received = e; return []; });

			Assert.Same(gameServices, received);
		}

		[Fact]
		public void LoadAssetTypes_SkipsATypeThatWasAlreadyAdded()
		{
			var gameServices = CreateGameServices(out var assetService);
			_ = assetService.AddAssetType<CustomAsset>();

			var exception = Record.Exception(() => AssetTypeMapper.LoadAssetTypes(gameServices, _ => [typeof(CustomAsset)]));

			Assert.Null(exception);
		}

		[Fact]
		public void LoadAssetTypes_Throws_ForATypeThatIsNotAnAssetType()
		{
			var gameServices = CreateGameServices(out _);

			Assert.Throws<ArgumentException>(() => AssetTypeMapper.LoadAssetTypes(gameServices, _ => [typeof(string)]));
		}

		[Theory]
		[InlineData(typeof(TextureAsset))]
		[InlineData(typeof(SpriteFontAsset))]
		[InlineData(typeof(SoundEffectAsset))]
		[InlineData(typeof(SongAsset))]
		[InlineData(typeof(ShaderAsset))]
		public void LoadEngineAssetTypes_AddsEveryBuiltInAssetType(Type assetType)
		{
			var gameServices = CreateGameServices(out var assetService);

			AssetTypeMapper.LoadEngineAssetTypes(gameServices);

			Assert.False(assetService.AddAssetType(assetType));
		}
	}
}
