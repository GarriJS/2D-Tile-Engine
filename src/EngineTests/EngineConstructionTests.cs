using static EngineTests.Core.Settings.EngineSettingsTestHelpers;

namespace EngineTests
{
	public class EngineConstructionTests
	{
		[Theory]
		[InlineData(true, false)]
		[InlineData(false, true)]
		public void Constructor_AppliesTheWindowResizingAndCursorSettings(bool allowWindowResizing, bool showSystemCursor)
		{
			var settings = CreateEngineSettings(allowWindowResizing, showSystemCursor);

			using var engine = new Engine.Engine(settings);

			Assert.Equal(allowWindowResizing, engine.Window.AllowUserResizing);
			Assert.Equal(showSystemCursor, engine.IsMouseVisible);
			Assert.Same(settings, engine.Settings);
		}

		[Fact]
		public void Constructor_Throws_WhenThereAreNoSettings()
		{
			Assert.Throws<ArgumentNullException>(() => new Engine.Engine(null!));
		}
	}
}
