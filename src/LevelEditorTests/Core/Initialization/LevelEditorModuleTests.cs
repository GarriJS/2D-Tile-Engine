using Common.UserInterface.Nodes;
using Engine.Core.Initialization.Services;
using LevelEditor.Core.Constants;
using LevelEditor.Core.Initialization;

namespace LevelEditorTests.Core.Initialization
{
	public class LevelEditorModuleTests
	{
		[Fact]
		public void VerifyClickHandlers_NamesEveryMissingHandler()
		{
			var functionService = new FunctionService();

			var exception = Assert.Throws<InvalidOperationException>(() => LevelEditorModule.VerifyClickHandlers(functionService));

			Assert.Contains(UiEventName.SaveSceneClick, exception.Message);
			Assert.Contains(UiEventName.LoadSceneClick, exception.Message);
		}

		[Fact]
		public void VerifyClickHandlers_Passes_WhenEveryNameHasAHandler()
		{
			var functionService = new FunctionService();
			Action<UiNode> handler = _ => { };

			foreach (var property in typeof(UiEventName).GetProperties())
				_ = functionService.TryAddFunction((string)property.GetValue(null)!, handler);

			var exception = Record.Exception(() => LevelEditorModule.VerifyClickHandlers(functionService));

			Assert.Null(exception);
		}

		[Fact]
		public void VerifyClickHandlers_NamesEveryHandlerOfTheWrongType_SeparatelyFromMissingOnes()
		{
			var functionService = new FunctionService();
			Action<UiNode> handler = _ => { };
			Action wrongHandler = () => { };

			// Save gets a handler of the wrong type and load gets none, while every other name is correct.
			foreach (var property in typeof(UiEventName).GetProperties())
			{
				var name = (string)property.GetValue(null)!;

				if (name == UiEventName.SaveSceneClick)
					_ = functionService.TryAddFunction(name, wrongHandler);
				else if (name != UiEventName.LoadSceneClick)
					_ = functionService.TryAddFunction(name, handler);
			}

			var exception = Assert.Throws<InvalidOperationException>(() => LevelEditorModule.VerifyClickHandlers(functionService));

			Assert.Contains($"No click handler is registered for: {UiEventName.LoadSceneClick}.", exception.Message);
			Assert.Contains($"{UiEventName.SaveSceneClick} (Action)", exception.Message);
			Assert.Contains("Action<UiNode>", exception.Message);
		}
	}
}
