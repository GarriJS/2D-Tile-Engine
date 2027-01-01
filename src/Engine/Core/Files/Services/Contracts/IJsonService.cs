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
		/// Opens the JSON file for reading. The caller owns the stream and must dispose it.
		/// </summary>
		/// <param name="contentManagerName">The content manager name.</param>
		/// <param name="folderName">The folder inside the content manager's folder.</param>
		/// <param name="fileName">The file name, without the <c>.json</c> extension.</param>
		/// <returns>The open stream, or <see langword="null" /> when the file does not exist.</returns>
		/// <exception cref="System.ArgumentException">Thrown when <see cref="IsValidFileName"/> refuses the file name.</exception>
		public FileStream? GetJsonFileStream(string contentManagerName, string folderName, string fileName);

		/// <summary>
		/// Gets the full path the JSON file has or would have. The file itself is never created or checked.
		/// </summary>
		/// <param name="contentManagerName">The content manager name.</param>
		/// <param name="folderName">The folder inside the content manager's folder.</param>
		/// <param name="fileName">The file name, without the <c>.json</c> extension.</param>
		/// <param name="createDirectoryIfDoesNotExist">
		/// A value indicating whether to create the folder when it does not exist, such as before saving into it.
		/// </param>
		/// <returns>The full path, ending in <c>.json</c>, whether or not the file exists.</returns>
		/// <exception cref="System.ArgumentException">
		/// Thrown when <see cref="IsValidFileName"/> refuses the file name, so the path always stays inside the folder.
		/// </exception>
		public string GetJsonFilePath(string contentManagerName, string folderName, string fileName, bool createDirectoryIfDoesNotExist = false);

		/// <summary>
		/// Gets the names of the JSON files in the folder. Subfolders are not searched.
		/// </summary>
		/// <param name="contentManagerName">The content manager name.</param>
		/// <param name="folderName">The folder inside the content manager's folder.</param>
		/// <returns>The file names without the <c>.json</c> extension, which are none when the folder does not exist.</returns>
		public string[] GetJsonFileNames(string contentManagerName, string folderName);

		/// <summary>
		/// Determines whether the name can be used as a file name inside a content folder.
		/// </summary>
		/// <param name="fileName">The file name, without extension.</param>
		/// <returns>
		/// A value indicating whether the name is usable. It is <see langword="false" /> when the name is empty or only
		/// whitespace, or holds a character the file system doesn't allow or a path separator.
		/// </returns>
		public bool IsValidFileName(string fileName);
	}
}
