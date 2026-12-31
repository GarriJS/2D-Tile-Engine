using Engine.Core.Assets.Models.Contracts;

namespace EngineTests.Core.Assets
{
	/// <summary>
	/// Represents an asset type with no content, for tests that only track loading and holders.
	/// </summary>
	public class FakeAsset : IAmAAsset
	{
		public string Name { get; set; } = string.Empty;
	}
}
