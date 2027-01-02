using Engine.Controls.Enums;
using Engine.Controls.Models;
using Engine.Controls.Services;
using Engine.Core.Files.Services.Contracts;
using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Models.BuiltIn;
using Engine.Core.Initialization.Services;
using Engine.DiskModels.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Input;
using Moq;
using static EngineTests.Core.Initialization.LoadingInstructionsTestHelpers;
using static EngineTests.Debugging.LoggingTestHelpers;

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
				Linkages = [],
			};
			var result = new ActionControlService(jsonService ?? new Mock<IJsonService>().Object, new LoadingInstructionsService(resolvedLoadingInstructions), CreateLoggingService().Object);

			return result;
		}

		[Fact]
		public void GetActionControlFromModel_BuildsTheActionTypeAndCopiesKeysAndMouseButtons()
		{
			var model = new ActionControlModel
			{
				ActionName = "Fire",
				ControlKeys = [Keys.Space, Keys.Enter],
				ControlMouseButtons = [MouseButton.RightButton],
			};

			var expectedActionType = new ActionType
			{
				Name = "Fire",
			};

			var result = CreateService().GetActionControlFromModel(model);

			Assert.Equal(expectedActionType, result.ActionType);
			Assert.Equal([Keys.Space, Keys.Enter], result.ControlKeys);
			Assert.Equal([MouseButton.RightButton], result.ControlMouseButtons);
		}

		[Fact]
		public void GetActionControlFromModel_LeavesTheListsNull_WhenTheModelHasNone()
		{
			var model = new ActionControlModel
			{
				ActionName = "Idle",
				ControlKeys = null,
				ControlMouseButtons = [],
			};

			var result = CreateService().GetActionControlFromModel(model);

			Assert.Null(result.ControlKeys);
			Assert.Null(result.ControlMouseButtons);
		}

		[Theory]
		[InlineData(999, 0)]
		[InlineData(32, 9)]
		public void GetActionControlFromModel_ThrowsNamingTheAction_WhenAValueIsNotAKeyOrMouseButton(int key, int mouseButton)
		{
			var model = new ActionControlModel
			{
				ActionName = "Fire",
				ControlKeys = [(Keys)key],
				ControlMouseButtons = [(MouseButton)mouseButton],
			};

			var exception = Assert.Throws<InvalidOperationException>(() => CreateService().GetActionControlFromModel(model));

			Assert.Contains("'Fire'", exception.Message);
		}

		[Theory]
		[InlineData(null)]
		[InlineData(" ")]
		public void GetActionControlFromModel_Throws_WhenTheModelHasNoActionName(string? actionName)
		{
			var model = new ActionControlModel
			{
				ActionName = actionName!,
				ControlKeys = [Keys.Space],
				ControlMouseButtons = null,
			};

			_ = Assert.Throws<InvalidOperationException>(() => CreateService().GetActionControlFromModel(model));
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
				Linkages = [Link<ControlContentKind>("Content", "Controls")],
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
			var service = this.CreateServiceReading("""[{"actionName":"Jump","controlKeys":["Space"],"controlMouseButtons":[]},{"actionName":"Click","controlKeys":[],"controlMouseButtons":["LeftButton"]}]""");

			var result = service.GetActionControls();

			Assert.Equal(["Jump", "Click"], result.Select(e => e.ActionType.Name));
			Assert.Equal([Keys.Space], result[0].ControlKeys);
			Assert.Equal([MouseButton.LeftButton], result[1].ControlMouseButtons);
		}

		[Theory]
		[InlineData("""[{"actionName":"Jump","controlKeys":[32],"controlMouseButtons":null}]""")]
		[InlineData("""[{"actionName":"Jump","controlKeys":["Spacebar"],"controlMouseButtons":null}]""")]
		[InlineData("""[{"actionName":"Jump","controlKeys":["32"],"controlMouseButtons":null}]""")]
		[InlineData("""[{"actionName":"Jump","controlKeys":null,"controlMouseButtons":["Thumb"]}]""")]
		[InlineData("""[{"actionName":"Jump","controlKeys":["Space, Enter"],"controlMouseButtons":null}]""")]
		[InlineData("""[{"actionName":"Jump","controlKeys":null,"controlMouseButtons":["LeftButton, MiddleButton"]}]""")]
		public void GetActionControls_ThrowsNamingTheFile_WhenAKeyOrMouseButtonIsNotNamed(string fileContents)
		{
			var service = this.CreateServiceReading(fileContents);

			var exception = Assert.Throws<InvalidOperationException>(() => service.GetActionControls());

			Assert.Contains("'Controls'", exception.Message);
		}

		[Fact]
		public void GetActionControls_ReturnsNothing_WhenThereAreNoContentManagers()
		{
			var result = CreateService().GetActionControls();

			Assert.Empty(result);
		}
	}
}
