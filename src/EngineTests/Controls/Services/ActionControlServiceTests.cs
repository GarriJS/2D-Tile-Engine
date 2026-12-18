using Engine.Controls.Enums;
using Engine.Controls.Services;
using Engine.Core.Files.Services.Contracts;
using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Services;
using Engine.DiskModels.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Input;
using Moq;

namespace EngineTests.Controls.Services
{
	public sealed class ActionControlServiceTests : IDisposable
	{
		private readonly string _directory = Path.Combine(Path.GetTempPath(), $"ActionControlServiceTests_{Guid.NewGuid():N}");

		public void Dispose()
		{
			if (true == Directory.Exists(this._directory))
				Directory.Delete(this._directory, recursive: true);
		}

		private static ActionControlService CreateService(IJsonService? jsonService = null, LoadingInstructions? loadingInstructions = null)
		{
			var resolvedLoadingInstructions = loadingInstructions ?? new LoadingInstructions
			{
				ContentManagers = [],
				ControlLinkages = [],
				FontLinkages = [],
				TilesetLinkages = [],
				ImageLinkages = [],
			};
			var result = new ActionControlService(jsonService ?? new Mock<IJsonService>().Object, new LoadingInstructionsService(resolvedLoadingInstructions));

			return result;
		}

		[Fact]
		public void GetActionControlFromModel_ConvertsKeysAndMouseButtons()
		{
			var model = new ActionControlModel
			{
				ActionName = "Fire",
				ControlKeys = [(int)Keys.Space, (int)Keys.Enter],
				ControlMouseButtons = [(int)MouseButtonTypes.RightButton],
			};

			var result = CreateService().GetActionControlFromModel(model);

			Assert.Equal("Fire", result.ActionName);
			Assert.Equal([Keys.Space, Keys.Enter], result.ControlKeys);
			Assert.Equal([MouseButtonTypes.RightButton], result.ControlMouseButtons);
		}

		[Fact]
		public void GetActionControlFromModel_LeavesTheListsNull_WhenTheModelHasNone()
		{
			var model = new ActionControlModel { ActionName = "Idle", ControlKeys = null!, ControlMouseButtons = [] };

			var result = CreateService().GetActionControlFromModel(model);

			Assert.Null(result.ControlKeys);
			Assert.Null(result.ControlMouseButtons);
		}

		[Theory]
		[InlineData(999, 0)]
		[InlineData(32, 9)]
		public void GetActionControlFromModel_ThrowsNamingTheAction_WhenANumberIsNotAKeyOrMouseButton(int key, int mouseButton)
		{
			var model = new ActionControlModel { ActionName = "Fire", ControlKeys = [key], ControlMouseButtons = [mouseButton] };

			var exception = Assert.Throws<InvalidOperationException>(() => CreateService().GetActionControlFromModel(model));

			Assert.Contains("'Fire'", exception.Message);
		}

		private ActionControlService CreateServiceReading(string fileContents)
		{
			_ = Directory.CreateDirectory(this._directory);
			var filePath = Path.Combine(this._directory, "Controls.json");
			File.WriteAllText(filePath, fileContents);
			var jsonService = new Mock<IJsonService>();
			_ = jsonService.Setup(e => e.GetJsonFileStream("Content", "Controls", "Controls"))
						   .Returns(() => File.OpenRead(filePath));
			var loadingInstructions = new LoadingInstructions
			{
				ContentManagers = new Dictionary<string, ContentManager> { ["Content"] = new ContentManager(new GameServiceContainer()) },
				ControlLinkages = [new ContentManagerLinkage { ContentManagerName = "Content", ContentName = "Controls" }],
				FontLinkages = [],
				TilesetLinkages = [],
				ImageLinkages = [],
			};
			var result = CreateService(jsonService.Object, loadingInstructions);

			return result;
		}

		[Fact]
		public void GetActionControls_ThrowsNamingTheFile_WhenAControlsFileIsNotValidJson()
		{
			var service = this.CreateServiceReading("""[{"actionName":""");

			var exception = Assert.Throws<InvalidOperationException>(() => service.GetActionControls());

			Assert.Contains("'Controls'", exception.Message);
			Assert.Contains("'Content'", exception.Message);
		}

		[Fact]
		public void GetActionControls_LoadsEveryControlFileOfEveryContentManager()
		{
			var service = this.CreateServiceReading("""[{"actionName":"Jump","controlKeys":[32],"controlMouseButtons":[]},{"actionName":"Click","controlKeys":[],"controlMouseButtons":[0]}]""");

			var result = service.GetActionControls();

			Assert.Equal(["Jump", "Click"], result.Select(e => e.ActionName));
			Assert.Equal([(Keys)32], result[0].ControlKeys);
			Assert.Equal([MouseButtonTypes.LeftButton], result[1].ControlMouseButtons);
		}

		[Fact]
		public void GetActionControls_ReturnsNothing_WhenThereAreNoContentManagers()
		{
			var result = CreateService().GetActionControls();

			Assert.Empty(result);
		}
	}
}
