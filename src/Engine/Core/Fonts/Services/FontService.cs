using Engine.Core.Fonts.Services.Contracts;
using Engine.Core.Initialization.Services.Contracts;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace Engine.Core.Fonts.Services
{
	/// <summary>s
	/// Represents a font service.
	/// </summary>
	/// <param name="loadingInstructionsService">The loading instructions service.</param>
	sealed public class FontService(ILoadingInstructionsService loadingInstructionsService) : IFontService
	{
		readonly private ILoadingInstructionsService _loadingInstructionsService = loadingInstructionsService;

		/// <summary>
		/// The sprite fonts.
		/// </summary>
		readonly private Dictionary<string, SpriteFont> _spriteFonts = [];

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
		/// Loads the font content.
		/// </summary>
		public void LoadContent()
		{
			var contentManagerNames = this._loadingInstructionsService.GetContentManagerNames();

			foreach (var contentManagerName in contentManagerNames)
			{
				if (false == this._loadingInstructionsService.TryGetContentManager(contentManagerName, out var contentManager))
					continue;

				var managerFontNames = this._loadingInstructionsService.GetFontNamesForContentManager(contentManagerName);

				foreach (var managerFontName in managerFontNames)
				{
					var font = contentManager.Load<SpriteFont>($@"{contentManagerName}\Fonts\{managerFontName}");
					this._spriteFonts.Add(managerFontName, font);
				}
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
