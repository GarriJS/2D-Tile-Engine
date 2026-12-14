using Common.Controls.Cursors.Constants;
using Common.Controls.Cursors.Models;
using Common.Tiling.Services.Contracts;
using Engine.Core.Assets.Models;
using Engine.Core.Assets.Models.BuiltIn;
using Engine.Core.Assets.Services;
using Engine.Core.Initialization.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace Common.Core.Initialization
{
	/// <summary>
	/// Represents a level editor initializer.
	/// </summary>
	public static class CommonInitializer
	{
		/// <summary>
		/// Gets the asset registrations.
		/// </summary>
		/// <param name="gameServices">The game services.</param>
		/// <returns>The asset registrations.</returns>
		public static AssetRegistration[] GetAssetRegistrations(GameServiceContainer gameServices)
		{
			var loadingInstructionsService = gameServices.GetService<ILoadingInstructionsService>();

			// Tile sets are textures too, so a texture name can refer to either.
			var tilesetProvider = new ContentAssetProvider<TextureAsset, Texture2D>(loadingInstructionsService, loadingInstructionsService.GetTileSetNamesForContentManager, "TileSets", texture => new TextureAsset { Texture = texture });
			AssetRegistration[] result =
			[
				AssetRegistration.For(tilesetProvider),
			];

			return result;
		}

		/// <summary>
		/// Gets the function providers. 
		/// </summary>
		/// <param name="gameServices">The game service.</param>
		/// <returns>The function providers.</returns>
		public static Dictionary<string, Delegate> GetFunctionProviders(GameServiceContainer gameServices)
		{
			var result = new Dictionary<string, Delegate>();

			foreach (var kv in GetCursorUpdaters(gameServices))
				result[kv.Key] = kv.Value;

			return result;
		}

		/// <summary>
		/// Gets the cursor updaters.
		/// </summary>
		/// <param name="gameService">The game service.</param>
		/// <returns>A dictionary of the cursor updaters.</returns>
		public static Dictionary<string, Action<Cursor, GameTime>> GetCursorUpdaters(GameServiceContainer gameService)
		{
			var tileService = gameService.GetService<ITileService>();
			var result = new Dictionary<string, Action<Cursor, GameTime>>
			{
				[CommonCursorUpdatersNames.TileGridCursorUpdater] = tileService.TileGridCursorUpdater
			};

			return result;
		}
	}
}
