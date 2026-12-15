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

		/// <summary>
		/// Gets the JSON file stream, or null when the file does not exist.
		/// </summary>
		/// <param name="contentManagerName">The content manager name.</param>
		/// <param name="folderName">The folder name.</param>
		/// <param name="fileName">The file name.</param>
		/// <returns>The JSON file stream.</returns>
		public FileStream? GetJsonFileStream(string contentManagerName, string folderName, string fileName)
		{
			var filePath = this.GetJsonFilePath(contentManagerName, folderName, fileName);

			if (false == File.Exists(filePath))
				return null;

			var result = File.OpenRead(filePath);

			return result;
		}

		/// <summary>
		/// Gets the JSON file path.
		/// </summary>
		/// <param name="contentManagerName">The content manager name.</param>
		/// <param name="folderName">The folder name.</param>
		/// <param name="fileName">The file name.</param>
		/// <param name="createDirectoryIfDoesNotExist">A value describing whether to create the directory if it does not exist.</param>
		/// <returns>The JSON file path.</returns>
		public string GetJsonFilePath(string contentManagerName, string folderName, string fileName, bool createDirectoryIfDoesNotExist = false)
		{
			var folderPath = Path.Combine(this._rootDirectory, contentManagerName, folderName);

			if ((true == createDirectoryIfDoesNotExist) &&
				(false == Directory.Exists(folderPath)))
				_ = Directory.CreateDirectory(folderPath);

			var result = Path.Combine(folderPath, $"{fileName}.json");

			return result;
		}

		/// <summary>
		/// Gets the JSON file names inside the folder.
		/// </summary>
		/// <param name="contentManagerName">The content manager name.</param>
		/// <param name="folderName">The folder name.</param>
		/// <returns>The JSON file names.</returns>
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

		/// <summary>
		/// Determines whether the name can be used as a file name.
		/// </summary>
		/// <param name="fileName">The file name, without extension.</param>
		/// <returns>A value indicating whether the name is usable.</returns>
		public bool IsValidFileName(string fileName)
		{
			var result = (false == string.IsNullOrWhiteSpace(fileName)) &&
						 (0 > fileName.IndexOfAny(Path.GetInvalidFileNameChars())) &&
						 (0 > fileName.IndexOfAny(['/', '\\']));

			return result;
		}
	}
}
