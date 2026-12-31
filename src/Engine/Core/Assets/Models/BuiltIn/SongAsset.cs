using Engine.Core.Assets.Models.Contracts;
using Microsoft.Xna.Framework.Media;

namespace Engine.Core.Assets.Models.BuiltIn
{
	/// <summary>
	/// Represents a song asset.
	/// </summary>
	public sealed class SongAsset : IAmAAsset
	{
		/// <inheritdoc />
		public string Name { get; set; } = string.Empty;

		/// <summary>
		/// Gets or sets the song.
		/// </summary>
		public required Song Song { get; set; }
	}
}
