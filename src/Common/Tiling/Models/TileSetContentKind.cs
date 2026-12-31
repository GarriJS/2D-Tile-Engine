using Engine.Core.Initialization.Models.Contracts;

namespace Common.Tiling.Models
{
	/// <summary>
	/// Represents the content kind of tile sets.
	/// </summary>
	public sealed class TileSetContentKind : IAmAContentKind
	{
		/// <inheritdoc />
		public static string ContentFolder { get; } = "Tilesets";
	}
}
