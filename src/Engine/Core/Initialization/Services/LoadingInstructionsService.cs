using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Services.Contracts;
using Microsoft.Xna.Framework.Content;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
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

		/// <inheritdoc />
		public bool TryGetContentManager(string contentManagerName, [NotNullWhen(true)] out ContentManager? contentManager)
		{
			if (true == this._loadingInstructions.ContentManagers.TryGetValue(contentManagerName, out var foundContentManager))
			{
				contentManager = foundContentManager;

				return true;
			}

			contentManager = null;

			return false;
		}

		/// <inheritdoc />
		public IList<string> GetContentManagerNames()
		{
			var controlNames = this._loadingInstructions?.ContentManagers?.Keys?.ToList();

			return controlNames ?? [];
		}

		/// <inheritdoc />
		public IList<string> GetControlNamesForContentManager(string contentManagerName)
		{
			var controlList = this._loadingInstructions?.ControlLinkages?.Where(e => e.ContentManagerName == contentManagerName)?
																   .Select(e => e.ContentName)?
																   .ToList();

			return controlList ?? [];
		}

		/// <inheritdoc />
		public IList<string> GetFontNamesForContentManager(string contentManagerName)
		{
			var fontList = this._loadingInstructions?.FontLinkages?.Where(e => e.ContentManagerName == contentManagerName)?
															 .Select(e => e.ContentName)?
															 .ToList();

			return fontList ?? [];
		}

		/// <inheritdoc />
		public IList<string> GetTileSetNamesForContentManager(string contentManagerName)
		{
			var contentList = this._loadingInstructions?.TilesetLinkages?.Where(e => e.ContentManagerName == contentManagerName)?
																   .Select(e => e.ContentName)?
																   .ToList();

			return contentList ?? [];
		}

		/// <inheritdoc />
		public IList<string> GetImageNamesForContentManager(string contentManagerName)
		{
			var contentList = this._loadingInstructions?.ImageLinkages?.Where(e => e.ContentManagerName == contentManagerName)?
																 .Select(e => e.ContentName)?
																 .ToList();

			return contentList ?? [];
		}
	}
}
