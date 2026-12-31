using Engine.Core.Assets.Models.Contracts;

namespace EngineTests.Core.Assets
{
	/// <summary>
	/// Represents a third asset type with no content, to test that asset types are kept apart.
	/// </summary>
	public sealed class OtherAsset : IAmAAsset
	{
		public string Name { get; set; } = string.Empty;
	}
}
