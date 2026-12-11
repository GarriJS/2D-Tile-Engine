using Common.UserInterface.Nodes;
using Engine.Core.Initialization.Services;
using LevelEditor.Core.Constants;
using LevelEditor.Core.Initialization;

namespace LevelEditorTests.Core.Initialization
{
	public class LevelEditorInitializerTests
	{
		[Fact]
		public void VerifyClickHandlers_NamesEveryMissingHandler()
		{
			var functionService = new FunctionService();

			var exception = Assert.Throws<InvalidOperationException>(() => LevelEditorInitializer.VerifyClickHandlers(functionService));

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

			var exception = Record.Exception(() => LevelEditorInitializer.VerifyClickHandlers(functionService));

			Assert.Null(exception);
		}
	}
}
