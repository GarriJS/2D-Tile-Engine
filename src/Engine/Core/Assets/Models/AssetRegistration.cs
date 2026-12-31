using Engine.Core.Assets.Models.Contracts;
using Engine.Core.Assets.Services.Contracts;
using System;

namespace Engine.Core.Assets.Models
{
	/// <summary>
	/// Represents an asset type together with the provider of its assets, which is how a project adds assets to the engine.
	/// </summary>
	public sealed class AssetRegistration
	{
		/// <summary>
		/// The function that adds <see cref="AssetType"/>, and the provider if there is one, to an asset service.
		/// </summary>
		private readonly Action<IAssetService> _apply;

		/// <summary>
		/// Creates the registration, which <see cref="For{TAsset}"/> does with the asset type kept.
		/// </summary>
		/// <param name="assetType">The asset type.</param>
		/// <param name="apply">The function that adds the asset type, and the provider if there is one, to an asset service.</param>
		private AssetRegistration(Type assetType, Action<IAssetService> apply)
		{
			this.AssetType = assetType;
			this._apply = apply;
		}

		/// <summary>
		/// Gets the asset type.
		/// </summary>
		public Type AssetType { get; }

		/// <summary>
		/// Creates a registration of the asset type. The asset type is kept, so the provider can only be registered with the
		/// asset type it provides.
		/// </summary>
		/// <typeparam name="TAsset">The asset type.</typeparam>
		/// <param name="provider">The provider of the assets, or null when there are none to provide yet.</param>
		/// <returns>The registration.</returns>
		public static AssetRegistration For<TAsset>(IAssetProvider<TAsset>? provider = null) where TAsset : class, IAmAAsset
		{
			Action<IAssetService> apply = assetService =>
			{
				_ = assetService.AddAssetType<TAsset>();

				if (provider is not null)
					_ = assetService.AddProvider(provider);
			};
			var assetType = typeof(TAsset);
			var result = new AssetRegistration(assetType, apply);

			return result;
		}

		/// <summary>
		/// Adds the asset type to the asset service, and registers every asset of the provider.
		/// </summary>
		/// <param name="assetService">The asset service.</param>
		public void Apply(IAssetService assetService)
		{
			ArgumentNullException.ThrowIfNull(assetService);

			this._apply(assetService);
		}
	}
}
