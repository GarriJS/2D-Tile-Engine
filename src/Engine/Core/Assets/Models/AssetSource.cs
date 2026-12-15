using Microsoft.Xna.Framework.Content;

namespace Engine.Core.Assets.Models
{
	/// <summary>
	/// Represents where the content pipeline keeps an asset: the content manager that loads it and the path it loads it by.
	/// </summary>
	internal sealed class AssetSource
	{
		/// <summary>
		/// Gets or sets the content manager that loads and unloads the asset.
		/// </summary>
		public required ContentManager ContentManager { get; set; }

		/// <summary>
		/// Gets or sets the path the content manager keeps the asset under.
		/// </summary>
		public required string ContentPath { get; set; }
	}
}
