using LevelEditor.Scenes.Services;

namespace LevelEditorTests.Scenes
{
	public sealed class LevelDirectoryServiceTests : IDisposable
	{
		private readonly string _rootDirectory = Path.Combine(Path.GetTempPath(), $"LevelDirectoryServiceTests_{Guid.NewGuid():N}");

		public void Dispose()
		{
			if (true == Directory.Exists(this._rootDirectory))
				Directory.Delete(this._rootDirectory, recursive: true);
		}

		[Fact]
		public void GetLevelsDirectory_ReturnsLevelsNextToTheSourceFolder_WhenSolutionIsAboveTheStartDirectory()
		{
			var sourceDirectory = Path.Combine(this._rootDirectory, "src");
			var startDirectory = Path.Combine(sourceDirectory, "LevelEditor", "bin", "Debug", "net8.0");
			_ = Directory.CreateDirectory(startDirectory);
			File.WriteAllText(Path.Combine(sourceDirectory, "Game.sln"), string.Empty);
			var service = new LevelDirectoryService(startDirectory, "fallback");

			var result = service.GetLevelsDirectory();

			Assert.Equal(Path.Combine(this._rootDirectory, "Levels"), result);
		}

		[Fact]
		public void GetLevelsDirectory_ReturnsTheFallback_WhenNoSolutionIsFound()
		{
			var startDirectory = Path.Combine(this._rootDirectory, "app");
			_ = Directory.CreateDirectory(startDirectory);
			var service = new LevelDirectoryService(startDirectory, "fallback");

			var result = service.GetLevelsDirectory();

			Assert.Equal("fallback", result);
		}
	}
}
