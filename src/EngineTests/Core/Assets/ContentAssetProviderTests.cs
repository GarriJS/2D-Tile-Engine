using Engine.Core.Assets.Models;
using Engine.Core.Assets.Services;
using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Services;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace EngineTests.Core.Assets
{
	public class ContentAssetProviderTests
	{
		private sealed class FakeAsset : AssetType;

		private static ContentManagerLinkage Link(string contentManagerName, string contentName)
		{
			var result = new ContentManagerLinkage
			{
				ContentManagerName = contentManagerName,
				ContentName = contentName,
			};

			return result;
		}

		private static ContentAssetProvider<FakeAsset, object> CreateProvider()
		{
			var instructions = new LoadingInstructions
			{
				ContentManagers = new Dictionary<string, ContentManager>
				{
					["Game"] = new ContentManager(new GameServiceContainer()),
					["Editor"] = new ContentManager(new GameServiceContainer()),
				},
				ControlLinkages = [],
				FontLinkages = [],
				TilesetLinkages = [],
				ImageLinkages = [Link("Game", "Hero"), Link("Editor", "Cursor"), Link("Editor", "Hero")],
			};
			var loadingInstructionsService = new LoadingInstructionsService(instructions);
			var result = new ContentAssetProvider<FakeAsset, object>(loadingInstructionsService, loadingInstructionsService.GetImageNamesForContentManager, "Images", _ => new FakeAsset());

			return result;
		}

		[Fact]
		public void GetAssetNames_ReturnsTheAssetsOfEveryContentManager_WithoutDuplicates()
		{
			var provider = CreateProvider();

			var result = provider.GetAssetNames();

			Assert.Equal(["Hero", "Cursor"], result.OrderByDescending(e => e));
		}

		[Fact]
		public void Load_Throws_ForAnAssetNoContentManagerHas()
		{
			var provider = CreateProvider();

			Assert.Throws<KeyNotFoundException>(() => provider.Load("Missing"));
		}
	}
}
