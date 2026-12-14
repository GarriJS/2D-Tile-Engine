namespace LevelEditor.Scenes.Services.Contracts
{
	/// <summary>
	/// Represents a service that decides where saved levels are stored.
	/// </summary>
	public interface ILevelDirectoryService
	{
		/// <summary>
		/// Gets the directory the levels are stored in.
		/// </summary>
		/// <returns>The levels directory.</returns>
		public string GetLevelsDirectory();
	}
}
