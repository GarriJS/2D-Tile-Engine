using Engine.Core.Files.Services;

namespace EngineTests.Core
{
	public sealed class JsonServiceTests : IDisposable
	{
		private readonly string _contentManagerName = $"JsonServiceTests_{Guid.NewGuid():N}";

		public void Dispose()
		{
			var directory = Path.Combine(AppContext.BaseDirectory, this._contentManagerName);

			if (true == Directory.Exists(directory))
				Directory.Delete(directory, recursive: true);
		}

		[Theory]
		[InlineData("TestMap")]
		[InlineData("Test Map 2")]
		[InlineData("level-1_final")]
		public void IsValidFileName_ShouldAccept_OrdinaryNames(string fileName)
		{
			Assert.True(new JsonService().IsValidFileName(fileName));
		}

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		[InlineData("   ")]
		[InlineData("..\\outside")]
		[InlineData("../outside")]
		[InlineData("folder/name")]
		[InlineData("bad\0name")]
		public void IsValidFileName_ShouldReject_UnusableNames(string? fileName)
		{
			Assert.False(new JsonService().IsValidFileName(fileName!));
		}

		[Theory]
		[InlineData("")]
		[InlineData(@"..\outside")]
		[InlineData("../outside")]
		public void GetJsonFilePath_Throws_WhenTheFileNameIsNotValid(string fileName)
		{
			var exception = Assert.Throws<ArgumentException>(() => new JsonService().GetJsonFilePath(this._contentManagerName, "Maps", fileName));

			Assert.Equal("fileName", exception.ParamName);
		}

		[Fact]
		public void GetJsonFileStream_Throws_WhenTheFileNameIsNotValid()
		{
			_ = Assert.Throws<ArgumentException>(() => new JsonService().GetJsonFileStream(this._contentManagerName, "Maps", "../outside"));
		}

		[Fact]
		public void GetJsonFilePath_PointsAtTheJsonFileInsideTheContentFolder()
		{
			var result = new JsonService().GetJsonFilePath(this._contentManagerName, "Maps", "Level 1");

			var expected = Path.Combine(AppContext.BaseDirectory, this._contentManagerName, "Maps", "Level 1.json");
			Assert.Equal(expected, result);
		}

		[Fact]
		public void GetJsonFilePath_UsesTheApplicationDirectory_WhenTheWorkingDirectoryIsElsewhere()
		{
			var workingDirectory = Directory.GetCurrentDirectory();
			var otherDirectory = Path.GetTempPath();
			Directory.SetCurrentDirectory(otherDirectory);

			try
			{
				var result = new JsonService().GetJsonFilePath(this._contentManagerName, "Maps", "Level 1");

				var expected = Path.Combine(AppContext.BaseDirectory, this._contentManagerName, "Maps", "Level 1.json");
				Assert.Equal(expected, result);
			}
			finally
			{
				Directory.SetCurrentDirectory(workingDirectory);
			}
		}

		[Fact]
		public void GetJsonFilePath_DoesNotCreateTheDirectory_ByDefault()
		{
			_ = new JsonService().GetJsonFilePath(this._contentManagerName, "Maps", "Level 1");

			Assert.False(Directory.Exists(Path.Combine(AppContext.BaseDirectory, this._contentManagerName)));
		}

		[Fact]
		public void GetJsonFilePath_CreatesTheDirectory_WhenAsked()
		{
			var result = new JsonService().GetJsonFilePath(this._contentManagerName, "Maps", "Level 1", createDirectoryIfDoesNotExist: true);

			Assert.True(Directory.Exists(Path.GetDirectoryName(result)));
		}

		[Fact]
		public void GetJsonFileStream_ReturnsNull_WhenTheFileDoesNotExist()
		{
			var result = new JsonService().GetJsonFileStream(this._contentManagerName, "Maps", "Missing");

			Assert.Null(result);
		}

		[Fact]
		public void GetJsonFileStream_OpensTheFile_WhenItExists()
		{
			var service = new JsonService();
			var path = service.GetJsonFilePath(this._contentManagerName, "Maps", "Level 1", createDirectoryIfDoesNotExist: true);
			File.WriteAllText(path, "{}");

			using var stream = service.GetJsonFileStream(this._contentManagerName, "Maps", "Level 1");

			Assert.NotNull(stream);
			Assert.Equal(2, stream!.Length);
		}

		[Fact]
		public void GetJsonFilePath_UsesTheRootDirectory_WhenOneIsGiven()
		{
			var rootDirectory = Path.Combine(Path.GetTempPath(), $"JsonServiceRoot_{Guid.NewGuid():N}");

			var result = new JsonService(rootDirectory).GetJsonFilePath(this._contentManagerName, "Maps", "Level 1");

			Assert.Equal(Path.Combine(rootDirectory, this._contentManagerName, "Maps", "Level 1.json"), result);
		}

		[Fact]
		public void GetJsonFileNames_ReturnsEmpty_WhenTheFolderDoesNotExist()
		{
			var result = new JsonService().GetJsonFileNames(this._contentManagerName, "Maps");

			Assert.Empty(result);
		}

		[Fact]
		public void GetJsonFileNames_ReturnsTheJsonFileNamesWithoutExtensions()
		{
			var service = new JsonService();
			var folder = Path.GetDirectoryName(service.GetJsonFilePath(this._contentManagerName, "Maps", "x", createDirectoryIfDoesNotExist: true))!;
			File.WriteAllText(Path.Combine(folder, "Alpha.json"), "{}");
			File.WriteAllText(Path.Combine(folder, "Beta.json"), "{}");
			File.WriteAllText(Path.Combine(folder, "Notes.txt"), "ignored");

			var result = service.GetJsonFileNames(this._contentManagerName, "Maps");

			Assert.Equal(["Alpha", "Beta"], result.OrderBy(e => e));
		}
	}
}
