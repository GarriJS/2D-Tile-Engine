namespace EngineTests.RunTime
{
	/// <summary>
	/// Groups the tests that share the <see cref="GameFixture"/> game, so xunit creates the game once for all of them.
	/// </summary>
	[CollectionDefinition(Name)]
	public sealed class GameCollection : ICollectionFixture<GameFixture>
	{
		public const string Name = "Shared game";
	}
}
