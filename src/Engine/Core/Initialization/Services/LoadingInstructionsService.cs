using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Models.Contracts;
using Engine.Core.Initialization.Services.Contracts;
using Microsoft.Xna.Framework.Content;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Engine.Core.Initialization.Services
{
	/// <summary>
	/// Reads the loading instructions the game gave the engine before it started.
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
		public IList<string> GetContentNamesForContentManager<TContentKind>(string contentManagerName) where TContentKind : IAmAContentKind
		{
			var contentNames = this._loadingInstructions?.Linkages?.Where(e => (e.ContentManagerName == contentManagerName) &&
																			   (e.ContentFolder == TContentKind.ContentFolder))
																  .Select(e => e.ContentName)
																  .ToList();

			return contentNames ?? [];
		}
	}
}
