using Engine.Controls.Managers;
using Engine.Controls.Services.Contracts;
using Engine.Screens.Services.Contracts;
using EngineTests.RunTime;
using Moq;

namespace EngineTests.Controls.Managers
{
	[Collection(GameCollection.Name)]
	public sealed class ControlManagerControlContextTests(GameFixture gameFixture) : GameTestBase(gameFixture)
	{
		private ControlManager CreateManager()
		{
			var result = new ControlManager(this.Game, new Mock<IActionControlService>().Object, new Mock<IScreenService>().Object);

			return result;
		}

		[Fact]
		public void SetControlContext_InitializesTheContext_BeforeItBecomesActive()
		{
			var manager = this.CreateManager();
			var first = new RecordingControlContext(manager);
			var second = new RecordingControlContext(manager);
			manager.SetControlContext(first);

			manager.SetControlContext(second);

			Assert.Same(second, manager.ControlContext);
			Assert.Equal(1, second.InitializeCount);
			Assert.Same(first, second.ActiveContextWhenInitialized);
		}

		[Fact]
		public void SetControlContext_InitializesTheContextOnce_WhenItIsMadeActiveAgain()
		{
			var manager = this.CreateManager();
			var first = new RecordingControlContext(manager);
			var second = new RecordingControlContext(manager);

			manager.SetControlContext(first);
			manager.SetControlContext(second);
			manager.SetControlContext(first);

			Assert.Equal(1, first.InitializeCount);
		}

		[Fact]
		public void Constructor_DoesNotInitializeTheContext()
		{
			var context = new RecordingControlContext(this.CreateManager());

			Assert.Equal(0, context.InitializeCount);
		}
	}
}
