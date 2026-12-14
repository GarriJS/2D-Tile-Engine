using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Services.Contracts;
using Microsoft.Xna.Framework.Content;
using System.Collections.Generic;
using System.Linq;

namespace Engine.Core.Initialization.Services
{
	/// <summary>
	/// Represents a loading instructions service.
	/// </summary>
	/// <param name="loadingInstructions">The loading instructions.</param>
	public sealed class LoadingInstructionsService(LoadingInstructions loadingInstructions) : ILoadingInstructionsService
	{
		private readonly LoadingInstructions _loadingInstructions = loadingInstructions;

		/// <summary>
		/// Tries to get the content manager.
		/// </summary>
		/// <param name="contentManagerName">The content manager name.</param>
		/// <param name="contentManager">The content manager.</param>
		/// <returns>A value indicating whether the content manager was returned.</returns>
		public bool TryGetContentManager(string contentManagerName, out ContentManager contentManager)
		{ 
			var result = this._loadingInstructions.ContentManagers.TryGetValue(contentManagerName, out contentManager);

			return result;
		}

		/// <summary>
		/// Gets the content manager names.
		/// </summary>
		/// <returns>A list of content manager names.</returns>
		public IList<string> GetContentManagerNames()
		{
			var controlNames = this._loadingInstructions?.ContentManagers?.Keys?.ToList();

			return controlNames ?? [];
		}

		/// <summary>
		/// Gets the control names for the content manager.
		/// </summary>
		/// <param name="contentManagerName">The content manager name.</param>
		/// <returns>A list of control names for the content manager name.</returns>
		public IList<string> GetControlNamesForContentManager(string contentManagerName)
		{
			var controlList = this._loadingInstructions?.ControlLinkages?.Where(e => e.ContentManagerName == contentManagerName)?
																         .Select(e => e.ContentName)?
																         .ToList();

			return controlList ?? [];
		}

		/// <summary>
		/// Gets the font names for the content manager.
		/// </summary>
		/// <param name="contentManagerName">The content manager name.</param>
		/// <returns>A list of font names for the content manager name.</returns>
		public IList<string> GetFontNamesForContentManager(string contentManagerName)
		{
			var fontList = this._loadingInstructions?.FontLinkages?.Where(e => e.ContentManagerName == contentManagerName)?
																   .Select(e => e.ContentName)?
															       .ToList();

			return fontList ?? [];
		}

		/// <summary>
		/// Gets the tile set names for the content manager.
		/// </summary>
		/// <param name="contentManagerName">The content manager name.</param>
		/// <returns>A list of tile set names for the content manager name.</returns>
		public IList<string> GetTileSetNamesForContentManager(string contentManagerName)
		{
			var contentList = this._loadingInstructions?.TilesetLinkages?.Where(e => e.ContentManagerName == contentManagerName)?
																         .Select(e => e.ContentName)?
																	     .ToList();
			
			return contentList ?? [];	
		}

		/// <summary>
		/// Gets the image names for the content manager.
		/// </summary>
		/// <param name="contentManagerName">The content manager name.</param>
		/// <returns>A list of image names for the content manager name.</returns>
		public IList<string> GetImageNamesForContentManager(string contentManagerName)
		{
			var contentList = this._loadingInstructions?.ImageLinkages?.Where(e => e.ContentManagerName == contentManagerName)?
																       .Select(e => e.ContentName)?
																       .ToList();

			return contentList ?? [];
		}
	}
}
