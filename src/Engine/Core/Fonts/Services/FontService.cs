using Engine.Core.Assets.Models.BuiltIn;
using Engine.Core.Assets.Services.Contracts;
using Engine.Core.Fonts.Services.Contracts;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace Engine.Core.Fonts.Services
{
	/// <summary>
	/// Represents a font service.
	/// </summary>
	/// <param name="assetService">The asset service.</param>
	public sealed class FontService(IAssetService assetService) : IFontService
	{
		private readonly IAssetService _assetService = assetService;

		/// <summary>
		/// The sprite fonts.
		/// </summary>
		private readonly Dictionary<string, SpriteFont> _spriteFonts = [];

		/// <summary>
		/// Gets or sets the debug sprite font name.
		/// </summary>
		private string DebugSpriteFontName { get; set; }

		/// <summary>
		/// Gets or sets the debug sprite font.
		/// </summary>
		public SpriteFont DebugSpriteFont { get; set; }

		/// <summary>
		/// Configures the service.
		/// </summary>
		public void ConfigureService()
		{
			//TODO make configurable
			this.DebugSpriteFontName = "Monolight";
		}

		/// <summary>
		/// Loads every sprite font, as the service uses all of them for as long as it lives.
		/// </summary>
		public void LoadContent()
		{
			foreach (var fontName in this._assetService.GetAssetNames<SpriteFontAsset>())
			{
				if (false == this._assetService.TryCheckout<SpriteFontAsset>(fontName, this, out var fontAsset))
					//LOGGING font is registered by name but could not be checked out
					continue;

				this._spriteFonts[fontName] = fontAsset.SpriteFont;
			}

			this.SetDebugSpriteFont(this.DebugSpriteFontName);
		}

		/// <summary>
		/// Gets the sprite font.
		/// </summary>
		/// <param name="spriteFontName">The sprite font name.</param>
		/// <returns>The sprite font.</returns>
		public SpriteFont GetSpriteFont(string spriteFontName)
		{
			if (true == this._spriteFonts.TryGetValue(spriteFontName, out var font))
				return font;

			//LOGGING
			return null;
		}

		/// <summary>
		/// Sets the debug sprite front.
		/// </summary>
		/// <param name="spriteFontName">The sprite font name.</param>
		public void SetDebugSpriteFont(string spriteFontName)
		{
			this.DebugSpriteFont = this.GetSpriteFont(spriteFontName);
		}
	}
}
