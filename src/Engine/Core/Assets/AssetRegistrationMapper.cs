using Engine.Core.Assets.Models;
using Engine.Core.Assets.Models.BuiltIn;
using Engine.Core.Assets.Services;
using Engine.Core.Assets.Services.Contracts;
using Engine.Core.Initialization.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace Engine.Core.Assets
{
	/// <summary>
	/// Represents the asset registration mappings.
	/// </summary>
	internal static class AssetRegistrationMapper
	{
		/// <summary>
		/// Loads the engine asset registrations.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		internal static void LoadEngineAssetRegistrations(GameServiceContainer gameServices)
		{
			LoadAssetRegistrations(gameServices, GetAssetRegistrations);
		}

		/// <summary>
		/// Loads the asset registrations, so assets of the types can be used. A type that was already added is skipped.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		/// <param name="assetRegistrationProvider">The provider of the asset registrations.</param>
		internal static void LoadAssetRegistrations(GameServiceContainer gameServices, Func<GameServiceContainer, AssetRegistration[]> assetRegistrationProvider)
		{
			var assetRegistrations = assetRegistrationProvider.Invoke(gameServices);
			var assetService = gameServices.GetService<IAssetService>();

			foreach (var assetRegistration in assetRegistrations ?? [])
				assetRegistration.Apply(assetService);
		}

		/// <summary>
		/// Gets the asset registrations of the engine.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		/// <returns>The asset registrations.</returns>
		private static AssetRegistration[] GetAssetRegistrations(GameServiceContainer gameServices)
		{
			var loadingInstructionsService = gameServices.GetService<ILoadingInstructionsService>();
			var imageProvider = new ContentAssetProvider<TextureAsset, Texture2D>(loadingInstructionsService, loadingInstructionsService.GetImageNamesForContentManager, "Images", texture => new TextureAsset { Texture = texture });
			var fontProvider = new ContentAssetProvider<SpriteFontAsset, SpriteFont>(loadingInstructionsService, loadingInstructionsService.GetFontNamesForContentManager, "Fonts", spriteFont => new SpriteFontAsset { SpriteFont = spriteFont });

			// Sound effects, songs and shaders have no content to load from yet.
			AssetRegistration[] result =
			[
				AssetRegistration.For(imageProvider),
				AssetRegistration.For(fontProvider),
				AssetRegistration.For<SoundEffectAsset>(),
				AssetRegistration.For<SongAsset>(),
				AssetRegistration.For<ShaderAsset>(),
			];

			return result;
		}
	}
}
