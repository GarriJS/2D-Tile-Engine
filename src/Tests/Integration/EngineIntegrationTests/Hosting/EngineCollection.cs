namespace EngineIntegrationTests.Hosting
{
	/// <summary>
	/// Groups every integration test around the one <see cref="EngineHost"/>, so xunit starts the engine once and runs the
	/// tests one at a time.
	/// </summary>
	[CollectionDefinition(Name)]
	public sealed class EngineCollection : ICollectionFixture<EngineHost>
	{
		public const string Name = "Engine host";
	}
}
