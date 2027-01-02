using Engine.Core.Assets.Models.Contracts;
using System.Collections.Generic;

namespace Engine.Core.Assets.Services.Contracts
{
	/// <summary>
	/// Represents something that knows how to find, load and unload assets of one asset type.
	/// </summary>
	/// <typeparam name="TAsset">The asset type.</typeparam>
	public interface IAssetProvider<TAsset> where TAsset : class, IAmAAsset
	{
		/// <summary>
		/// Gets the names of the assets the provider can load.
		/// </summary>
		/// <returns>The asset names.</returns>
		public IList<string> GetAssetNames();

		/// <summary>
		/// Gets the names of the assets the provider found more than once, of which it offers only the first.
		/// </summary>
		/// <returns>The conflicting asset names, or none when nothing conflicts.</returns>
		public IList<string> GetConflictingAssetNames()
		{
			IList<string> noConflictingAssetNames = [];

			return noConflictingAssetNames;
		}

		/// <summary>
		/// Loads the asset. The asset service calls it when the asset is first checked out or persisted, and again after it has
		/// been unloaded.
		/// </summary>
		/// <param name="assetName">The asset name.</param>
		/// <returns>The asset.</returns>
		public TAsset Load(string assetName);

		/// <summary>
		/// Frees the asset. The asset service calls it during a sweep, once nothing holds the asset.
		/// </summary>
		/// <param name="assetName">The asset name.</param>
		/// <param name="asset">The asset.</param>
		public void Unload(string assetName, TAsset asset);
	}
}
