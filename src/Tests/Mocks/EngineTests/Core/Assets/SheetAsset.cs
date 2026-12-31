using Engine.Core.Assets.Models.Contracts;

namespace EngineTests.Core.Assets
{
	/// <summary>
	/// Represents a second asset type with no content, to test that asset types are kept apart.
	/// </summary>
	public sealed class SheetAsset : IAmAAsset
	{
		public string Name { get; set; } = string.Empty;
	}
}
