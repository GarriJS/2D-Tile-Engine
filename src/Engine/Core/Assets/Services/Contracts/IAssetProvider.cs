using Engine.Core.Assets.Models;
using System.Collections.Generic;

namespace Engine.Core.Assets.Services.Contracts
{
	/// <summary>
	/// Represents something that knows how to find, load and unload assets of one asset type.
	/// </summary>
	/// <typeparam name="TAsset">The asset type.</typeparam>
	public interface IAssetProvider<TAsset> where TAsset : AssetType
	{
		/// <summary>
		/// Gets the names of the assets the provider can load.
		/// </summary>
		/// <returns>The asset names.</returns>
		public IList<string> GetAssetNames();

		/// <summary>
		/// Loads the asset.
		/// </summary>
		/// <param name="assetName">The asset name.</param>
		/// <returns>The asset. Its name is set by the asset service.</returns>
		public TAsset Load(string assetName);

		/// <summary>
		/// Unloads the asset.
		/// </summary>
		/// <param name="assetName">The asset name.</param>
		/// <param name="asset">The asset.</param>
		public void Unload(string assetName, TAsset asset);
	}
}
