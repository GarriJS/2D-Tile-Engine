using System.IO;

namespace Engine.Core.Files.Services.Contracts
{
	/// <summary>
	/// Finds, lists and names the JSON files kept next to the game, each at <c>content manager / folder / name.json</c>. It only
	/// deals with paths and streams; reading and writing the JSON is left to the caller.
	/// </summary>
	public interface IJsonService
	{
		/// <summary>
		/// Gets the JSON file stream.
		/// </summary>
		/// <param name="contentManagerName">The content manager name.</param>
		/// <param name="folderName">The folder name.</param>
		/// <param name="fileName">The file name.</param>
		/// <returns>The JSON file stream, or <see langword="null" /> when the file does not exist.</returns>
		public FileStream? GetJsonFileStream(string contentManagerName, string folderName, string fileName);

		/// <summary>
		/// Gets the JSON file path.
		/// </summary>
		/// <param name="contentManagerName">The content manager name.</param>
		/// <param name="folderName">The folder name.</param>
		/// <param name="fileName">The file name.</param>
		/// <param name="createDirectoryIfDoesNotExist">A value describing whether to create the directory if it does not exist.</param>
		/// <returns>The JSON file path.</returns>
		public string GetJsonFilePath(string contentManagerName, string folderName, string fileName, bool createDirectoryIfDoesNotExist = false);

		/// <summary>
		/// Gets the JSON file names inside the folder.
		/// </summary>
		/// <param name="contentManagerName">The content manager name.</param>
		/// <param name="folderName">The folder name.</param>
		/// <returns>The JSON file names.</returns>
		public string[] GetJsonFileNames(string contentManagerName, string folderName);

		/// <summary>
		/// Determines whether the name can be used as a file name inside a content folder.
		/// </summary>
		/// <param name="fileName">The file name, without extension.</param>
		/// <returns>A value indicating whether the name is usable.</returns>
		public bool IsValidFileName(string fileName);
	}
}
