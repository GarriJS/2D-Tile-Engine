using Microsoft.Xna.Framework;

namespace EngineTests.RunTime
{
	/// <summary>
	/// Disposes the games a test creates, so their native resources are not left to the finalizer.
	/// </summary>
	public abstract class GameTestBase : IDisposable
	{
		private readonly List<Game> _games = [];

		protected Game CreateGame()
		{
			var game = new Game();
			this._games.Add(game);

			return game;
		}

		public void Dispose()
		{
			foreach (var game in this._games)
				game.Dispose();

			GC.SuppressFinalize(this);
		}
	}
}
