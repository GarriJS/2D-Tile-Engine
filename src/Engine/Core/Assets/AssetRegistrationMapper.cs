using Engine.Core.Assets.Models;
using Engine.Core.Assets.Models.BuiltIn;
using Engine.Core.Assets.Services;
using Engine.Core.Assets.Services.Contracts;
using Engine.Core.Initialization.Models.BuiltIn;
using Engine.Core.Initialization.Services.Contracts;
using Engine.Monogame;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.Core.Assets
{
	/// <summary>
	/// Applies asset registrations to the asset service at start-up: the engine's own (images, fonts, sound effects and songs)
	/// first, then each module's.
	/// </summary>
	internal static class AssetRegistrationMapper
	{
		/// <summary>
		/// Loads the engine asset registrations.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		internal static void LoadEngineAssetRegistrations(GameServiceContainer gameServices)
		{
			var assetRegistrations = GetAssetRegistrations(gameServices);

			LoadAssetRegistrations(gameServices, assetRegistrations);
		}

		/// <summary>
		/// Loads the asset registrations, so assets of the types can be used. A type that was already added is skipped.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		/// <param name="assetRegistrations">The asset registrations.</param>
		internal static void LoadAssetRegistrations(GameServiceContainer gameServices, AssetRegistration[] assetRegistrations)
		{
			var assetService = gameServices.GetRequiredService<IAssetService>();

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
			var loadingInstructionsService = gameServices.GetRequiredService<ILoadingInstructionsService>();
			var imageProvider = new ContentAssetProvider<TextureAsset, Texture2D, ImageContentKind>(loadingInstructionsService, texture => new TextureAsset { Texture = texture });
			var fontProvider = new ContentAssetProvider<SpriteFontAsset, SpriteFont, FontContentKind>(loadingInstructionsService, spriteFont => new SpriteFontAsset { SpriteFont = spriteFont });
			var soundEffectProvider = new ContentAssetProvider<SoundEffectAsset, SoundEffect, SoundEffectContentKind>(loadingInstructionsService, soundEffect => new SoundEffectAsset { SoundEffect = soundEffect });

			// Songs have no content to load from yet.
			AssetRegistration[] result =
			[
				AssetRegistration.For(imageProvider),
				AssetRegistration.For(fontProvider),
				AssetRegistration.For(soundEffectProvider),
				AssetRegistration.For<SongAsset>(),
			];

			return result;
		}
	}
}
