using Engine.Core.Assets.Models;
using Engine.Core.Assets.Services.Contracts;
using Engine.Core.Initialization.Services.Contracts;
using Microsoft.Xna.Framework.Content;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Engine.Core.Assets.Services
{
	/// <summary>
	/// Represents an asset provider that loads content of the content pipeline through the content managers in the loading instructions.
	/// </summary>
	/// <typeparam name="TAsset">The asset type.</typeparam>
	/// <typeparam name="TContent">The class the content pipeline loads, such as a texture.</typeparam>
	/// <param name="loadingInstructionsService">The loading instructions service.</param>
	/// <param name="getAssetNamesForContentManager">Gets the names of the assets a content manager has, by content manager name.</param>
	/// <param name="contentFolder">The folder the assets are in, inside each content manager.</param>
	/// <param name="createAsset">Creates the asset from the loaded content.</param>
	public sealed class ContentAssetProvider<TAsset, TContent>(
		ILoadingInstructionsService loadingInstructionsService, 
		Func<string, IList<string>> getAssetNamesForContentManager, 
		string contentFolder, 
		Func<TContent, TAsset> createAsset) : IAssetProvider<TAsset> where TAsset : AssetType where TContent : class
	{
		private readonly ILoadingInstructionsService _loadingInstructionsService = loadingInstructionsService;
		private readonly Func<string, IList<string>> _getAssetNamesForContentManager = getAssetNamesForContentManager;
		private readonly string _contentFolder = contentFolder;
		private readonly Func<TContent, TAsset> _createAsset = createAsset;

		/// <summary>
		/// The content manager and content path of each asset, built on first use.
		/// </summary>
		private Dictionary<string, (ContentManager contentManager, string contentPath)> _sources;

		/// <summary>
		/// Gets the names of the assets the provider can load.
		/// </summary>
		/// <returns>The asset names.</returns>
		public IList<string> GetAssetNames()
		{
			var result = this.GetSources().Keys.ToList();

			return result;
		}

		/// <summary>
		/// Loads the asset.
		/// </summary>
		/// <param name="assetName">The asset name.</param>
		/// <returns>The asset.</returns>
		public TAsset Load(string assetName)
		{
			var source = this.GetSources()[assetName];
			var content = source.contentManager.Load<TContent>(source.contentPath);
			var result = this._createAsset(content);

			return result;
		}

		/// <summary>
		/// Unloads the asset from its content manager.
		/// </summary>
		/// <param name="assetName">The asset name.</param>
		/// <param name="asset">The asset.</param>
		public void Unload(string assetName, TAsset asset)
		{
			var source = this.GetSources()[assetName];
			source.contentManager.UnloadAsset(source.contentPath);
		}

		/// <summary>
		/// Gets the content manager and content path of each asset. When several content managers have the same name, the first wins.
		/// </summary>
		/// <returns>The sources by asset name.</returns>
		private Dictionary<string, (ContentManager contentManager, string contentPath)> GetSources()
		{
			if (this._sources is not null)
				return this._sources;

			var sources = new Dictionary<string, (ContentManager contentManager, string contentPath)>();

			foreach (var contentManagerName in this._loadingInstructionsService.GetContentManagerNames())
			{
				if (false == this._loadingInstructionsService.TryGetContentManager(contentManagerName, out var contentManager))
					continue;

				foreach (var assetName in this._getAssetNamesForContentManager(contentManagerName))
				{
					// The content manager keeps assets under a forward slash path and unloads by that exact path, so a backslash path would load but never unload.
					var contentPath = $"{contentManagerName}/{this._contentFolder}/{assetName}";

					if (false == sources.TryAdd(assetName, (contentManager, contentPath)))
					{
						// LOGGING
					}
				}
			}

			this._sources = sources;

			return sources;
		}
	}
}
