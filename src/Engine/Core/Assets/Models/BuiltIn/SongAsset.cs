using Engine.Core.Assets.Models.Contracts;
using Microsoft.Xna.Framework.Media;

namespace Engine.Core.Assets.Models.BuiltIn
{
	/// <summary>
	/// Represents a loaded song, as kept by the asset service. The type is registered, but no content provides songs yet, so
	/// assets of it can only be registered by hand.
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
