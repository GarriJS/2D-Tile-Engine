using Engine.Core.Assets.Services.Contracts;

namespace EngineTests.Core.Assets
{
	/// <summary>
	/// Represents an asset provider for fake assets that records what it loads and unloads.
	/// </summary>
	public sealed class FakeProvider(params string[] assetNames) : IAssetProvider<FakeAsset>
	{
		public List<string> Loaded { get; } = [];

		public List<string> Unloaded { get; } = [];

		public IList<string> Conflicts { get; set; } = [];

		public IList<string> GetAssetNames()
		{
			return assetNames;
		}

		public IList<string> GetConflictingAssetNames()
		{
			return this.Conflicts;
		}

		public FakeAsset Load(string assetName)
		{
			this.Loaded.Add(assetName);

			return new FakeAsset();
		}

		public void Unload(string assetName, FakeAsset asset)
		{
			this.Unloaded.Add(assetName);
		}
	}
}
