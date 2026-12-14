using Common.Core.Initialization;
using Engine.Core.Assets.Models.BuiltIn;
using Engine.Core.Assets.Services;
using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Services;
using Engine.Core.Initialization.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace CommonTests.Core.Initialization
{
	public class CommonInitializerTests
	{
		private static GameServiceContainer CreateGameServices()
		{
			var instructions = new LoadingInstructions
			{
				ContentManagers = new Dictionary<string, ContentManager> { ["Game"] = new ContentManager(new GameServiceContainer()) },
				ControlLinkages = [],
				FontLinkages = [],
				TilesetLinkages = [new ContentManagerLinkage { ContentManagerName = "Game", ContentName = "Grass" }],
				ImageLinkages = [],
			};
			var gameServices = new GameServiceContainer();
			gameServices.AddService(typeof(ILoadingInstructionsService), new LoadingInstructionsService(instructions));

			return gameServices;
		}

		[Fact]
		public void GetAssetRegistrations_RegistersTheTilesetsOfTheContentAsTextures_WithoutLoadingThem()
		{
			var assetService = new AssetService();

			foreach (var registration in CommonInitializer.GetAssetRegistrations(CreateGameServices()))
				registration.Apply(assetService);

			Assert.Equal(["Grass"], assetService.GetAssetNames<TextureAsset>());
			Assert.False(assetService.IsLoaded<TextureAsset>("Grass"));
		}
	}
}
