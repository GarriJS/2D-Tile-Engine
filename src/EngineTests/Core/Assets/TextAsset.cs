using Engine.Core.Assets.Models;

namespace EngineTests.Core.Assets
{
	/// <summary>
	/// Represents an asset that holds the text of a content file.
	/// </summary>
	public sealed class TextAsset : AssetType
	{
		public required string Text { get; set; }
	}
}
