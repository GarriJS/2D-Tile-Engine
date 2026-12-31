using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Models.BuiltIn;
using Engine.Core.Initialization.Services;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using static EngineTests.Core.Initialization.LoadingInstructionsTestHelpers;

namespace EngineTests.Core.Initialization
{
	public class LoadingInstructionsServiceTests
	{
		private static LoadingInstructions CreateInstructions(Dictionary<string, ContentManager>? contentManagers = null)
		{
			var result = new LoadingInstructions
			{
				ContentManagers = contentManagers ?? [],
				Linkages =
				[
					Link<ControlContentKind>("Game", "Controls"),
					Link<ControlContentKind>("Editor", "EditorControls"),
					Link<FontContentKind>("Game", "Mono"),
					Link<FontContentKind>("Game", "Bold"),
					Link<FontContentKind>("Editor", "Small"),
					Link<ImageContentKind>("Game", "Hero"),
					Link<ImageContentKind>("Editor", "Cursor"),
					Link<GameDefinedContentKind>("Editor", "Grass"),
				],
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
		public void GetContentNamesForContentManager_ReturnsOnlyThatKindAndManagersContent()
		{
			var service = new LoadingInstructionsService(CreateInstructions());

			Assert.Equal(["Controls"], service.GetContentNamesForContentManager<ControlContentKind>("Game"));
			Assert.Equal(["EditorControls"], service.GetContentNamesForContentManager<ControlContentKind>("Editor"));
			Assert.Equal(["Mono", "Bold"], service.GetContentNamesForContentManager<FontContentKind>("Game"));
			Assert.Equal(["Hero"], service.GetContentNamesForContentManager<ImageContentKind>("Game"));
		}

		[Fact]
		public void GetContentNamesForContentManager_ReturnsAGameDefinedKind()
		{
			var service = new LoadingInstructionsService(CreateInstructions());

			Assert.Equal(["Grass"], service.GetContentNamesForContentManager<GameDefinedContentKind>("Editor"));
			Assert.Empty(service.GetContentNamesForContentManager<GameDefinedContentKind>("Game"));
		}

		[Fact]
		public void GetContentNamesForContentManager_KeepsKinds_ThatShareAContentName()
		{
			var instructions = new LoadingInstructions
			{
				ContentManagers = [],
				Linkages = [Link<FontContentKind>("Game", "Hero"), Link<ImageContentKind>("Game", "Hero"), Link<ImageContentKind>("Game", "Villain")],
			};
			var service = new LoadingInstructionsService(instructions);

			var result = service.GetContentNamesForContentManager<ImageContentKind>("Game");

			Assert.Equal(["Hero", "Villain"], result);
			Assert.Equal(["Hero"], service.GetContentNamesForContentManager<FontContentKind>("Game"));
		}

		[Fact]
		public void GetContentNamesForContentManager_ReturnsNothing_ForAnUnknownManager()
		{
			var service = new LoadingInstructionsService(CreateInstructions());

			Assert.Empty(service.GetContentNamesForContentManager<FontContentKind>("Missing"));
		}

		[Fact]
		public void GetContentNamesForContentManager_ReturnsNothing_ForAKindWithNoLinkages()
		{
			var instructions = new LoadingInstructions
			{
				ContentManagers = [],
				Linkages = [Link<FontContentKind>("Game", "Mono")],
			};
			var service = new LoadingInstructionsService(instructions);

			Assert.Empty(service.GetContentNamesForContentManager<GameDefinedContentKind>("Game"));
		}

		[Fact]
		public void GetContentNamesForContentManager_ReturnsNothing_WhenThereAreNoInstructions()
		{
			var service = new LoadingInstructionsService(null!);

			Assert.Empty(service.GetContentNamesForContentManager<FontContentKind>("Game"));
		}
	}
}
