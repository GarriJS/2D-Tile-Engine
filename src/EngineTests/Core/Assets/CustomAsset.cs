using Engine.Core.Assets.Models.Contracts;

namespace EngineTests.Core.Assets
{
	/// <summary>
	/// Represents an asset type a module adds, with no content.
	/// </summary>
	public sealed class CustomAsset : IAmAAsset
	{
		public string Name { get; set; } = string.Empty;
	}
}
