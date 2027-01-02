using Engine.Core.Initialization;
using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Models.BuiltIn;
using Engine.Debugging.Enums;
using Moq;
using static EngineTests.Core.Initialization.LoadingInstructionsTestHelpers;
using static EngineTests.Debugging.LoggingTestHelpers;

namespace EngineTests.Core.Initialization
{
	public sealed class ContentLinkageCheckerTests
	{
		[Fact]
		public void GetEngineContentKinds_ReadsTheEnginesFourFolders()
		{
			var result = ContentLinkageChecker.GetEngineContentKinds();

			Assert.Equal(["Controls", "Fonts", "Images", "SoundEffects"], result.Select(e => e.ContentFolder));
		}

		[Fact]
		public void WarnAboutUnreadLinkages_WarnsNothing_WhenEveryFolderIsRead()
		{
			var loggingService = CreateLoggingService();
			ContentManagerLinkage[] linkages = [Link<FontContentKind>("Game", "Mono"), Link<GameDefinedContentKind>("Game", "Level")];
			ContentKindRegistration[] contentKinds = [ContentKindRegistration.For<FontContentKind>(), ContentKindRegistration.For<GameDefinedContentKind>()];

			ContentLinkageChecker.WarnAboutUnreadLinkages(linkages, contentKinds, loggingService.Object);

			loggingService.VerifyNoOtherCalls();
		}

		[Fact]
		public void WarnAboutUnreadLinkages_WarnsNamingTheLinkage_WhenNoContentKindReadsItsFolder()
		{
			var loggingService = CreateLoggingService();
			var misspelled = new ContentManagerLinkage
			{
				ContentManagerName = "Game",
				ContentFolder = "fonts",
				ContentName = "Mono",
			};
			ContentKindRegistration[] contentKinds = [ContentKindRegistration.For<FontContentKind>()];

			ContentLinkageChecker.WarnAboutUnreadLinkages([misspelled], contentKinds, loggingService.Object);

			loggingService.Verify(e => e.Log(LogLevel.Warn, nameof(ContentLinkageChecker), It.Is<string>(m => m.Contains("'Mono'") && m.Contains("'Game'") && m.Contains("'fonts'"))), Times.Once);
			loggingService.VerifyNoOtherCalls();
		}

		[Fact]
		public void WarnAboutUnreadLinkages_Warns_ForAGameDefinedKindNoModuleRegistered()
		{
			var loggingService = CreateLoggingService();
			ContentManagerLinkage[] linkages = [Link<GameDefinedContentKind>("Game", "Level")];
			var engineContentKinds = ContentLinkageChecker.GetEngineContentKinds();

			ContentLinkageChecker.WarnAboutUnreadLinkages(linkages, engineContentKinds, loggingService.Object);

			loggingService.Verify(e => e.Log(LogLevel.Warn, nameof(ContentLinkageChecker), It.IsAny<string>()), Times.Once);
		}
	}
}
