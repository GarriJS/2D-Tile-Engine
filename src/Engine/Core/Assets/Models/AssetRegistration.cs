using Engine.Core.Assets.Services.Contracts;

namespace Engine.Core.Assets.Models
{
	/// <summary>
	/// Represents an asset type together with the provider of its assets, which is how a project adds assets to the engine.
	/// </summary>
	public abstract class AssetRegistration
	{
		/// <summary>
		/// Creates a registration of the asset type.
		/// </summary>
		/// <typeparam name="TAsset">The asset type.</typeparam>
		/// <param name="provider">The provider of the assets, or null when there are none to provide yet.</param>
		/// <returns>The registration.</returns>
		public static AssetRegistration For<TAsset>(IAssetProvider<TAsset>? provider = null) where TAsset : AssetType
		{
			var result = new AssetRegistration<TAsset>
			{
				Provider = provider,
			};

			return result;
		}

		/// <summary>
		/// Adds the asset type to the asset service, and registers every asset of the provider.
		/// </summary>
		/// <param name="assetService">The asset service.</param>
		public abstract void Apply(IAssetService assetService);
	}
}
