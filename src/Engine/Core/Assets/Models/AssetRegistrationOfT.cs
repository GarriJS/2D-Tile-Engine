using Engine.Core.Assets.Services.Contracts;
using System;

namespace Engine.Core.Assets.Models
{
	/// <summary>
	/// Represents an asset type together with the provider of its assets.
	/// </summary>
	/// <typeparam name="TAsset">The asset type.</typeparam>
	public sealed class AssetRegistration<TAsset> : AssetRegistration where TAsset : AssetType
	{
		/// <summary>
		/// Gets or sets the provider of the assets, or null when there are none to provide yet.
		/// </summary>
		public IAssetProvider<TAsset>? Provider { get; set; }

		/// <summary>
		/// Adds the asset type to the asset service, and registers every asset of the provider.
		/// </summary>
		/// <param name="assetService">The asset service.</param>
		public override void Apply(IAssetService assetService)
		{
			ArgumentNullException.ThrowIfNull(assetService);

			_ = assetService.AddAssetType<TAsset>();

			if (this.Provider is not null)
				_ = assetService.AddProvider(this.Provider);
		}
	}
}
