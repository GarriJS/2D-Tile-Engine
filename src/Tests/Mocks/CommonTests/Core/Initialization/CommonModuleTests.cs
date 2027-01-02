using Common.Controls.Cursors.Services.Contracts;
using Common.Core.Initialization;
using Common.Tiling.Models;
using Common.Tiling.Services.Contracts;
using Common.UserInterface.Services.Contracts;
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

namespace CommonTests.Core.Initialization
{
	public class CommonModuleTests
	{
		private static GameServiceContainer CreateGameServices()
		{
			var instructions = new LoadingInstructions
			{
				ContentManagers = new Dictionary<string, ContentManager> { ["Game"] = new ContentManager(new GameServiceContainer()) },
				Linkages = [new ContentManagerLinkage { ContentManagerName = "Game", ContentFolder = TileSetContentKind.ContentFolder, ContentName = "Grass" }],
			};
			var gameServices = new GameServiceContainer();
			gameServices.AddService(typeof(ILoadingInstructionsService), new LoadingInstructionsService(instructions));
			gameServices.AddService(typeof(ILoggingService), new Mock<ILoggingService>().Object);
			gameServices.AddService(typeof(ITileService), new Mock<ITileService>().Object);
			gameServices.AddService(typeof(IUiService), new Mock<IUiService>().Object);
			gameServices.AddService(typeof(ICursorService), new Mock<ICursorService>().Object);

			return gameServices;
		}

		[Fact]
		public void GetRegistrations_RegistersTheTilesetsOfTheContentAsTextures_WithoutLoadingThem()
		{
			var assetService = new AssetService(new Mock<ILoggingService>().Object, new Mock<IAssetLoadingService>().Object);
			var module = new CommonModule();

			foreach (var registration in module.GetRegistrations(CreateGameServices()).AssetRegistrations)
				registration.Apply(assetService);

			Assert.Equal(["Grass"], assetService.GetAssetNames<TextureAsset>());
			Assert.False(assetService.IsLoaded<TextureAsset>("Grass"));
		}
	}
}
