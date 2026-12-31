using Engine.Core.Assets.Models.Contracts;

namespace EngineTests.Core.Assets
{
	/// <summary>
	/// Represents an asset that holds the text of a content file.
	/// </summary>
	public sealed class TextAsset : IAmAAsset
	{
		public string Name { get; set; } = string.Empty;

		public required string Text { get; set; }
	}
}
