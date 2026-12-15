using Engine.Core.Files.Services.Contracts;

namespace LevelEditorTests.Scenes
{
	/// <summary>
	/// Represents a JSON service that keeps its files inside a directory chosen by the test.
	/// </summary>
	/// <param name="rootDirectory">The directory the content folders are created in.</param>
	public sealed class TemporaryDirectoryJsonService(string rootDirectory) : IJsonService
	{
		private readonly string _rootDirectory = rootDirectory;

		/// <inheritdoc />
		/// <remarks>Returns null when the file does not exist.</remarks>
		public FileStream? GetJsonFileStream(string contentManagerName, string folderName, string fileName)
		{
			var filePath = this.GetJsonFilePath(contentManagerName, folderName, fileName);

			if (false == File.Exists(filePath))
				return null;

			var result = File.OpenRead(filePath);

			return result;
		}

		/// <inheritdoc />
		public string GetJsonFilePath(string contentManagerName, string folderName, string fileName, bool createDirectoryIfDoesNotExist = false)
		{
			var folderPath = Path.Combine(this._rootDirectory, contentManagerName, folderName);

			if ((true == createDirectoryIfDoesNotExist) &&
				(false == Directory.Exists(folderPath)))
				_ = Directory.CreateDirectory(folderPath);

			var result = Path.Combine(folderPath, $"{fileName}.json");

			return result;
		}

		/// <inheritdoc />
		public string[] GetJsonFileNames(string contentManagerName, string folderName)
		{
			var folderPath = Path.Combine(this._rootDirectory, contentManagerName, folderName);

			if (false == Directory.Exists(folderPath))
				return [];

			var files = Directory.GetFiles(folderPath, "*.json");
			var result = files.Select(e => Path.GetFileNameWithoutExtension(e))
							  .OrderBy(e => e)
							  .ToArray();

			return result;
		}

		/// <inheritdoc />
		public bool IsValidFileName(string fileName)
		{
			var result = (false == string.IsNullOrWhiteSpace(fileName)) &&
						 (0 > fileName.IndexOfAny(Path.GetInvalidFileNameChars())) &&
						 (0 > fileName.IndexOfAny(['/', '\\']));

			return result;
		}
	}
}
