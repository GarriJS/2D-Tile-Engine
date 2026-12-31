using Engine.Core.Files.Services.Contracts;
using LevelEditor.LevelEditorContent;
using LevelEditor.Scenes.Services;
using Moq;
using static LevelEditorTests.Scenes.SceneTestHelpers;

namespace LevelEditorTests.Scenes
{
	public sealed class TileMapStorageServiceTests : IDisposable
	{
		private readonly string _rootDirectory = Path.Combine(Path.GetTempPath(), $"TileMapStorageServiceTests_{Guid.NewGuid():N}");

		public void Dispose()
		{
			if (true == Directory.Exists(this._rootDirectory))
				Directory.Delete(this._rootDirectory, recursive: true);
		}

		private TileMapStorageService CreateService(IJsonService? jsonService = null)
		{
			var resolvedJsonService = jsonService ?? new TemporaryDirectoryJsonService(this._rootDirectory);
			var result = new TileMapStorageService(resolvedJsonService, CreateDiskModelTypeResolver());

			return result;
		}

		[Fact]
		public void SaveTileMap_ThenLoadTileMapModel_RoundTripsTheModel()
		{
			var service = this.CreateService();
			var model = CreateTileMapModel("Round Trip");

			var saved = service.SaveTileMap(model);
			var loaded = service.LoadTileMapModel("Round Trip");

			Assert.True(saved);
			Assert.Equal("Round Trip", loaded.TileMapName);
			Assert.Empty(loaded.TileMapLayers);
			Assert.Equal(model.Graphics[1], loaded.Graphics[1]);
		}

		[Fact]
		public void SaveTileMap_ReplacesTheFile_WhenNameAlreadySaved()
		{
			var service = this.CreateService();
			var first = CreateTileMapModel("Same Name");
			var second = CreateTileMapModel("Same Name");
			second.Graphics.Clear();

			var firstSaved = service.SaveTileMap(first);
			var secondSaved = service.SaveTileMap(second);
			var loaded = service.LoadTileMapModel("Same Name");

			Assert.True(firstSaved);
			Assert.True(secondSaved);
			Assert.Empty(loaded.Graphics);
			Assert.Single(service.GetSavedTileMapNames());
		}

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		[InlineData("   ")]
		[InlineData("../outside")]
		[InlineData("folder\\name")]
		public void SaveTileMap_ReturnsFalse_WhenNameIsInvalid(string? tileMapName)
		{
			var service = this.CreateService();
			var model = CreateTileMapModel("placeholder");
			model.TileMapName = tileMapName!;

			var saved = service.SaveTileMap(model);

			Assert.False(saved);
			Assert.Empty(service.GetSavedTileMapNames());
			Assert.False(Directory.Exists(this._rootDirectory));
		}

		[Fact]
		public void SaveTileMap_ReturnsFalse_WhenModelIsNull()
		{
			var service = this.CreateService();

			var saved = service.SaveTileMap(null!);

			Assert.False(saved);
		}

		[Fact]
		public void SaveTileMap_ReturnsFalse_WhenWritingFails()
		{
			var jsonService = new Mock<IJsonService>();
			_ = jsonService.Setup(e => e.IsValidFileName(It.IsAny<string>())).Returns(true);
			_ = jsonService.Setup(e => e.GetJsonFilePath(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>()))
						   .Throws(new IOException("disk full"));
			var service = this.CreateService(jsonService.Object);

			var saved = service.SaveTileMap(CreateTileMapModel("Doomed"));

			Assert.False(saved);
		}

		[Fact]
		public void LoadTileMapModel_ReturnsNull_WhenTheFileIsMissing()
		{
			var service = this.CreateService();

			var loaded = service.LoadTileMapModel("Missing");

			Assert.Null(loaded);
		}

		[Fact]
		public void LoadTileMapModel_ReturnsNull_WhenTheFileIsCorrupt()
		{
			var service = this.CreateService();
			var filePath = new TemporaryDirectoryJsonService(this._rootDirectory).GetJsonFilePath(ContentManagerParams.ContentManagerName, "TileMaps", "Corrupt", createDirectoryIfDoesNotExist: true);
			File.WriteAllText(filePath, "{ this is not json");

			var loaded = service.LoadTileMapModel("Corrupt");

			Assert.Null(loaded);
		}

		[Fact]
		public void SavedTileMapExists_ReflectsWhatHasBeenSaved()
		{
			var service = this.CreateService();

			var existsBefore = service.SavedTileMapExists("Maybe");
			_ = service.SaveTileMap(CreateTileMapModel("Maybe"));
			var existsAfter = service.SavedTileMapExists("Maybe");

			Assert.False(existsBefore);
			Assert.True(existsAfter);
		}

		[Fact]
		public void GetSavedTileMapNames_ReturnsEverySavedName()
		{
			var service = this.CreateService();
			_ = service.SaveTileMap(CreateTileMapModel("Beta"));
			_ = service.SaveTileMap(CreateTileMapModel("Alpha"));

			var names = service.GetSavedTileMapNames();

			Assert.Equal(["Alpha", "Beta"], names);
		}

		[Fact]
		public void GetSavedTileMapNames_ReturnsNothing_WhenNothingSaved()
		{
			var service = this.CreateService();

			var names = service.GetSavedTileMapNames();

			Assert.Empty(names);
		}

		[Fact]
		public void SaveTileMap_StoresTheFileInTheContentManagerTileMapsFolder()
		{
			var service = this.CreateService();

			_ = service.SaveTileMap(CreateTileMapModel("Located"));

			var expectedPath = Path.Combine(this._rootDirectory, ContentManagerParams.ContentManagerName, "TileMaps", "Located.json");
			Assert.True(File.Exists(expectedPath));
		}
	}
}
