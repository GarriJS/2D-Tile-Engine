using LevelEditor.Scenes.Services.Contracts;
using System.IO;

namespace LevelEditor.Scenes.Services
{
	/// <summary>
	/// Represents a service that stores levels in the repository's Levels folder when running from a source checkout, and in a user folder otherwise.
	/// </summary>
	/// <param name="startDirectory">The directory to start searching for the solution file from, normally the application directory.</param>
	/// <param name="fallbackDirectory">The directory to use when no solution file is found above the start directory.</param>
	public sealed class LevelDirectoryService(string startDirectory, string fallbackDirectory) : ILevelDirectoryService
	{
		private readonly string _startDirectory = startDirectory;
		private readonly string _fallbackDirectory = fallbackDirectory;

		/// <summary>
		/// The solution file that marks a source checkout.
		/// </summary>
		private const string SolutionFileName = "Game.sln";

		/// <summary>
		/// The name of the folder next to the source folder that holds the levels.
		/// </summary>
		private const string LevelsFolderName = "Levels";

		/// <summary>
		/// Gets the directory the levels are stored in.
		/// </summary>
		/// <returns>The levels directory.</returns>
		public string GetLevelsDirectory()
		{
			var directory = new DirectoryInfo(this._startDirectory);

			while (directory is not null)
			{
				var solutionPath = Path.Combine(directory.FullName, SolutionFileName);

				if ((true == File.Exists(solutionPath)) &&
					(directory.Parent is not null))
				{
					var repositoryLevelsDirectory = Path.Combine(directory.Parent.FullName, LevelsFolderName);

					return repositoryLevelsDirectory;
				}

				directory = directory.Parent;
			}

			return this._fallbackDirectory;
		}
	}
}
