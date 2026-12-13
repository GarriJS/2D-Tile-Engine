using Engine.Core.Assets.Models.BuiltIn;
using Engine.Core.Assets.Services.Contracts;
using Microsoft.Xna.Framework;
using System;

namespace Engine.Core.Assets
{
	/// <summary>
	/// Represents the asset type mappings.
	/// </summary>
	internal static class AssetTypeMapper
	{
		/// <summary>
		/// Loads the engine asset types.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		internal static void LoadEngineAssetTypes(GameServiceContainer gameServices)
		{
			LoadAssetTypes(gameServices, GetAssetTypes);
		}

		/// <summary>
		/// Loads the asset types, so assets of them can be registered. A type that was already added is skipped.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		/// <param name="assetTypeProvider">The provider of the asset types.</param>
		/// <exception cref="ArgumentException">Thrown when a provided type is not an asset type.</exception>
		internal static void LoadAssetTypes(GameServiceContainer gameServices, Func<GameServiceContainer, Type[]> assetTypeProvider)
		{
			var assetTypes = assetTypeProvider.Invoke(gameServices);
			var assetService = gameServices.GetService<IAssetService>();

			foreach (var assetType in assetTypes ?? [])
				_ = assetService.AddAssetType(assetType);
		}

		/// <summary>
		/// Gets the asset types the engine provides.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		/// <returns>The asset types.</returns>
		private static Type[] GetAssetTypes(GameServiceContainer gameServices)
		{
			Type[] result =
			[
				typeof(TextureAsset),
				typeof(SpriteFontAsset),
				typeof(SoundEffectAsset),
				typeof(SongAsset),
				typeof(ShaderAsset),
			];

			return result;
		}
	}
}
