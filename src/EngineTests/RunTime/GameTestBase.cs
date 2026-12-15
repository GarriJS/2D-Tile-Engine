using Microsoft.Xna.Framework;

namespace EngineTests.RunTime
{
	/// <summary>
	/// Gives tests the game shared through <see cref="GameFixture"/>. Derived classes must be in the
	/// <see cref="GameCollection"/> collection, so xunit can pass the fixture in.
	/// </summary>
	/// <param name="gameFixture">The fixture holding the shared game.</param>
	public abstract class GameTestBase(GameFixture gameFixture)
	{
		protected Game Game { get; } = gameFixture.Game;
	}
}
