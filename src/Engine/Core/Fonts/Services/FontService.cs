using Engine.Core.Assets.Models.BuiltIn;
using Engine.Core.Assets.Services.Contracts;
using Engine.Core.Fonts.Services.Contracts;
using Engine.Debugging.Enums;
using Engine.Debugging.Services.Contracts;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace Engine.Core.Fonts.Services
{
	/// <summary>
	/// Holds every registered sprite font, checked out of the asset service once when content loads.
	/// </summary>
	/// <param name="assetService">The asset service.</param>
	/// <param name="loggingService">The logging service.</param>
	/// <param name="debugSpriteFontName">The name of the font the debug counters are written in, or null for none.</param>
	public sealed class FontService(IAssetService assetService, ILoggingService loggingService, string? debugSpriteFontName) : IFontService
	{
		private readonly IAssetService _assetService = assetService;
		private readonly ILoggingService _loggingService = loggingService;
		private readonly string? _debugSpriteFontName = debugSpriteFontName;

		/// <summary>
		/// The sprite fonts.
		/// </summary>
		private readonly Dictionary<string, SpriteFont> _spriteFonts = [];

		/// <inheritdoc />
		public SpriteFont? DebugSpriteFont { get; set; }

		/// <inheritdoc />
		/// <remarks>Loads every sprite font, as the service uses all of them for as long as it lives.</remarks>
		public void LoadContent()
		{
			foreach (var fontName in this._assetService.GetAssetNames<SpriteFontAsset>())
			{
				if (false == this._assetService.TryCheckout<SpriteFontAsset>(fontName, this, out var fontAsset))
				{
					// The font is registered by name but could not be checked out
					this._loggingService.Log(LogLevel.Error, nameof(FontService), $"The font '{fontName}' is registered but could not be loaded.");

					continue;
				}

				this._spriteFonts[fontName] = fontAsset.SpriteFont;
			}

			this.SetDebugSpriteFont(this._debugSpriteFontName);
		}

		/// <inheritdoc />
		public SpriteFont? GetSpriteFont(string? spriteFontName)
		{
			if ((spriteFontName is not null) &&
				(true == this._spriteFonts.TryGetValue(spriteFontName, out var font)))
				return font;

			// No name means there is no font to find, such as no debug font, which is not worth a message
			if (spriteFontName is not null)
				this._loggingService.Log(LogLevel.Warn, nameof(FontService), $"No font named '{spriteFontName}' is loaded.");

			return null;
		}

		/// <inheritdoc />
		public void SetDebugSpriteFont(string? spriteFontName)
		{
			this.DebugSpriteFont = this.GetSpriteFont(spriteFontName);
		}
	}
}
