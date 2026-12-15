using Microsoft.Xna.Framework;

namespace EngineTests.RunTime
{
	/// <summary>
	/// Holds the one game that the tests needing a game share, and disposes it once they have all run.
	/// </summary>
	/// <remarks>
	/// Creating a MonoGame game opens a native SDL window. Opening and closing dozens of them from the test threads has
	/// crashed the test host, so tests share this one instead of creating their own. Tests must not register services on it,
	/// as the next test would see them.
	/// </remarks>
	public sealed class GameFixture : IDisposable
	{
		public Game Game { get; } = new();

		public void Dispose()
		{
			this.Game.Dispose();
		}
	}
}
