using Engine.Debugging.Enums;
using Engine.Debugging.Services;

namespace EngineTests.Debugging
{
	public sealed class LoggingServiceTests : IDisposable
	{
		private readonly string _directory = Path.Combine(Path.GetTempPath(), $"LoggingServiceTests_{Guid.NewGuid():N}");

		public void Dispose()
		{
			if (true == Directory.Exists(this._directory))
				Directory.Delete(this._directory, recursive: true);
		}

		private string[] GetLogFiles()
		{
			var result = Directory.GetFiles(this._directory, "game-*.log");

			return result;
		}

		private string ReadOnlyLogFile()
		{
			var file = Assert.Single(this.GetLogFiles());
			var result = File.ReadAllText(file);

			return result;
		}

		[Fact]
		public void Log_WritesLevelSourceAndMessage_ToTheFileOfTheRun()
		{
			var service = new LoggingService(this._directory, LogLevel.Trace);

			service.Log(LogLevel.Warn, "FontService", "No font named 'Mono' is loaded.");
			service.Dispose();

			Assert.Contains("[Warn] FontService: No font named 'Mono' is loaded.", this.ReadOnlyLogFile());
		}

		[Fact]
		public void LogAsError_ReturnsTheSameException()
		{
			using var service = new LoggingService(this._directory, LogLevel.Trace);
			var exception = new ArgumentException("The model is bad.");

			var result = service.LogAsError("ImageService", exception);

			Assert.Same(exception, result);
		}

		[Fact]
		public void LogAsError_WritesTheMessageAsAnError()
		{
			var service = new LoggingService(this._directory, LogLevel.Trace);

			_ = service.LogAsError("ImageService", new ArgumentException("No texture named 'hero' is registered."));
			service.Dispose();

			Assert.Contains("[Error] ImageService: No texture named 'hero' is registered.", this.ReadOnlyLogFile());
		}

		[Fact]
		public void Log_CreatesTheDirectory()
		{
			var directory = Path.Combine(this._directory, "nested");
			var service = new LoggingService(directory, LogLevel.Trace);

			service.Log(LogLevel.Info, "Test", "Hello");
			service.Dispose();

			Assert.Single(Directory.GetFiles(directory, "game-*.log"));
		}

		[Fact]
		public void Log_WritesEveryMessage_InTheOrderTheyWereLogged()
		{
			var service = new LoggingService(this._directory, LogLevel.Trace);

			for (var i = 0; i < 500; i++)
				service.Log(LogLevel.Info, "Test", $"message {i}");

			service.Dispose();

			var lines = File.ReadAllLines(Assert.Single(this.GetLogFiles()));
			Assert.Equal(500, lines.Length);

			for (var i = 0; i < 500; i++)
				Assert.EndsWith($"message {i}", lines[i]);
		}

		[Fact]
		public void Log_SkipsMessagesBelowTheMinimumLevel()
		{
			var service = new LoggingService(this._directory, LogLevel.Warn);

			service.Log(LogLevel.Info, "Test", "skipped");
			service.Log(LogLevel.Debug, "Test", "skipped too");
			service.Log(LogLevel.Error, "Test", "kept");
			service.Dispose();

			var text = this.ReadOnlyLogFile();
			Assert.DoesNotContain("skipped", text);
			Assert.Contains("kept", text);
		}

		[Fact]
		public void Log_DoesNotCreateAFile_WhenEveryMessageIsBelowTheMinimumLevel()
		{
			var service = new LoggingService(this._directory, LogLevel.Error);

			service.Log(LogLevel.Info, "Test", "skipped");
			service.Dispose();

			Assert.False(Directory.Exists(this._directory));
		}

		[Fact]
		public void Log_WritesEachRunToItsOwnFile()
		{
			var firstRun = new LoggingService(this._directory, LogLevel.Trace);
			firstRun.Log(LogLevel.Info, "Test", "first run");
			firstRun.Dispose();

			var secondRun = new LoggingService(this._directory, LogLevel.Trace);
			secondRun.Log(LogLevel.Info, "Test", "second run");
			secondRun.Dispose();

			var texts = this.GetLogFiles()
							.Select(File.ReadAllText)
							.ToArray();
			Assert.Equal(2, texts.Length);
			Assert.Contains(texts, e => e.Contains("first run"));
			Assert.Contains(texts, e => e.Contains("second run"));
		}

		[Fact]
		public void Log_KeepsOnlyTheNewestFiles_CountingTheOneOfThisRun()
		{
			_ = Directory.CreateDirectory(this._directory);

			for (var day = 1; day <= 6; day++)
				File.WriteAllText(Path.Combine(this._directory, $"game-202001{day:00}-000000-000-1.log"), "old");

			var service = new LoggingService(this._directory, LogLevel.Trace);
			service.Log(LogLevel.Info, "Test", "this run");
			service.Dispose();

			var names = this.GetLogFiles()
							.Select(Path.GetFileName)
							.ToArray();
			Assert.Equal(5, names.Length);
			Assert.DoesNotContain("game-20200101-000000-000-1.log", names);
			Assert.DoesNotContain("game-20200102-000000-000-1.log", names);
			Assert.Contains("game-20200106-000000-000-1.log", names);
		}

		[Fact]
		public void Log_LeavesOtherFilesInTheDirectory()
		{
			_ = Directory.CreateDirectory(this._directory);
			var otherFile = Path.Combine(this._directory, "notes.txt");
			File.WriteAllText(otherFile, "keep me");

			var service = new LoggingService(this._directory, LogLevel.Trace);
			service.Log(LogLevel.Info, "Test", "this run");
			service.Dispose();

			Assert.True(File.Exists(otherFile));
		}

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		public void Log_DoesNotThrow_WithoutADirectory(string? directory)
		{
			var service = new LoggingService(directory!, LogLevel.Trace);

			var exception = Record.Exception(() =>
			{
				service.Log(LogLevel.Info, "Test", "Hello");
				service.Dispose();
			});

			Assert.Null(exception);
		}

		[Fact]
		public void Log_DoesNotThrow_WhenTheFileCannotBeWritten()
		{
			// A file sits where the directory should be, so the directory cannot be created.
			_ = Directory.CreateDirectory(this._directory);
			var blockedDirectory = Path.Combine(this._directory, "blocked");
			File.WriteAllText(blockedDirectory, "not a directory");
			var service = new LoggingService(blockedDirectory, LogLevel.Trace);

			var exception = Record.Exception(() =>
			{
				service.Log(LogLevel.Error, "Test", "first");
				service.Dispose();
			});

			Assert.Null(exception);
		}

		[Fact]
		public void Log_DoesNotThrow_AfterTheServiceIsDisposed()
		{
			var service = new LoggingService(this._directory, LogLevel.Trace);
			service.Log(LogLevel.Info, "Test", "before");
			service.Dispose();

			var exception = Record.Exception(() => service.Log(LogLevel.Info, "Test", "after"));

			Assert.Null(exception);
			Assert.DoesNotContain("after", this.ReadOnlyLogFile());
		}

		[Fact]
		public void Dispose_CanBeCalledTwice()
		{
			var service = new LoggingService(this._directory, LogLevel.Trace);
			service.Log(LogLevel.Info, "Test", "Hello");
			service.Dispose();

			var exception = Record.Exception(service.Dispose);

			Assert.Null(exception);
		}
	}
}
