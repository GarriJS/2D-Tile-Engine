using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Services;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;

namespace EngineTests.Core.Initialization
{
	public class LoadingInstructionsServiceTests
	{
		private static ContentManagerLinkage Link(string contentManagerName, string contentName)
		{
			var result = new ContentManagerLinkage
			{
				ContentManagerName = contentManagerName,
				ContentName = contentName,
			};

			return result;
		}

		private static LoadingInstructions CreateInstructions(Dictionary<string, ContentManager>? contentManagers = null)
		{
			var result = new LoadingInstructions
			{
				ContentManagers = contentManagers ?? [],
				ControlLinkages = [Link("Game", "Controls"), Link("Editor", "EditorControls")],
				FontLinkages = [Link("Game", "Mono"), Link("Game", "Bold"), Link("Editor", "Small")],
				TilesetLinkages = [Link("Editor", "Grass")],
				ImageLinkages = [Link("Game", "Hero"), Link("Editor", "Cursor")],
			};

			return result;
		}

		[Fact]
		public void TryGetContentManager_ReturnsTheRegisteredManager()
		{
			var contentManager = new ContentManager(new GameServiceContainer());
			var service = new LoadingInstructionsService(CreateInstructions(new Dictionary<string, ContentManager> { ["Game"] = contentManager }));

			var found = service.TryGetContentManager("Game", out var result);

			Assert.True(found);
			Assert.Same(contentManager, result);
		}

		[Fact]
		public void TryGetContentManager_ReturnsFalse_ForAnUnknownName()
		{
			var service = new LoadingInstructionsService(CreateInstructions());

			Assert.False(service.TryGetContentManager("Missing", out _));
		}

		[Fact]
		public void GetContentManagerNames_ReturnsEveryRegisteredName()
		{
			var managers = new Dictionary<string, ContentManager>
			{
				["Game"] = new ContentManager(new GameServiceContainer()),
				["Editor"] = new ContentManager(new GameServiceContainer()),
			};
			var service = new LoadingInstructionsService(CreateInstructions(managers));

			var result = service.GetContentManagerNames();

			Assert.Equal(["Game", "Editor"], result.OrderByDescending(e => e));
		}

		[Fact]
		public void GetContentManagerNames_ReturnsNothing_WhenThereAreNoInstructions()
		{
			var service = new LoadingInstructionsService(null!);

			Assert.Empty(service.GetContentManagerNames());
		}

		[Fact]
		public void GetControlNamesForContentManager_ReturnsOnlyThatManagersControls()
		{
			var service = new LoadingInstructionsService(CreateInstructions());

			Assert.Equal(["Controls"], service.GetControlNamesForContentManager("Game"));
			Assert.Equal(["EditorControls"], service.GetControlNamesForContentManager("Editor"));
		}

		[Fact]
		public void GetFontNamesForContentManager_ReturnsOnlyThatManagersFonts()
		{
			var service = new LoadingInstructionsService(CreateInstructions());

			Assert.Equal(["Mono", "Bold"], service.GetFontNamesForContentManager("Game"));
		}

		[Fact]
		public void GetTileSetNamesForContentManager_ReturnsOnlyThatManagersTileSets()
		{
			var service = new LoadingInstructionsService(CreateInstructions());

			Assert.Equal(["Grass"], service.GetTileSetNamesForContentManager("Editor"));
			Assert.Empty(service.GetTileSetNamesForContentManager("Game"));
		}

		[Fact]
		public void GetImageNamesForContentManager_ReturnsOnlyThatManagersImages()
		{
			var service = new LoadingInstructionsService(CreateInstructions());

			Assert.Equal(["Hero"], service.GetImageNamesForContentManager("Game"));
		}

		[Fact]
		public void GetNamesForContentManager_ReturnNothing_ForAnUnknownManager()
		{
			var service = new LoadingInstructionsService(CreateInstructions());

			Assert.Empty(service.GetControlNamesForContentManager("Missing"));
			Assert.Empty(service.GetFontNamesForContentManager("Missing"));
			Assert.Empty(service.GetImageNamesForContentManager("Missing"));
		}

		[Fact]
		public void GetNamesForContentManager_ReturnNothing_WhenThereAreNoInstructions()
		{
			var service = new LoadingInstructionsService(null!);

			Assert.Empty(service.GetControlNamesForContentManager("Game"));
			Assert.Empty(service.GetFontNamesForContentManager("Game"));
			Assert.Empty(service.GetTileSetNamesForContentManager("Game"));
			Assert.Empty(service.GetImageNamesForContentManager("Game"));
		}
	}
}
