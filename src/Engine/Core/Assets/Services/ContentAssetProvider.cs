using Engine.Core.Assets.Models;
using Engine.Core.Assets.Services.Contracts;
using Engine.Core.Initialization.Services.Contracts;
using Engine.Debugging.Enums;
using Engine.Debugging.Services.Contracts;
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
	/// <param name="loggingService">The logging service.</param>
	/// <param name="getAssetNamesForContentManager">Gets the names of the assets a content manager has, by content manager name.</param>
	/// <param name="contentFolder">The folder the assets are in, inside each content manager.</param>
	/// <param name="createAsset">Creates the asset from the loaded content.</param>
	public sealed class ContentAssetProvider<TAsset, TContent>(
		ILoadingInstructionsService loadingInstructionsService,
		ILoggingService loggingService,
		Func<string, IList<string>> getAssetNamesForContentManager,
		string contentFolder,
		Func<TContent, TAsset> createAsset) : IAssetProvider<TAsset> where TAsset : AssetType where TContent : class
	{
		private readonly ILoadingInstructionsService _loadingInstructionsService = loadingInstructionsService;
		private readonly ILoggingService _loggingService = loggingService;
		private readonly Func<string, IList<string>> _getAssetNamesForContentManager = getAssetNamesForContentManager;
		private readonly string _contentFolder = contentFolder;
		private readonly Func<TContent, TAsset> _createAsset = createAsset;

		/// <summary>
		/// The source of each asset, built on first use.
		/// </summary>
		private Dictionary<string, AssetSource>? _sources;

		/// <inheritdoc />
		public IList<string> GetAssetNames()
		{
			var result = this.GetSources().Keys.ToList();

			return result;
		}

		/// <inheritdoc />
		public TAsset Load(string assetName)
		{
			var source = this.GetSource(assetName);
			var content = source.ContentManager.Load<TContent>(source.ContentPath);
			var result = this._createAsset(content);

			return result;
		}

		/// <inheritdoc />
		/// <remarks>Unloads the asset from its content manager.</remarks>
		public void Unload(string assetName, TAsset asset)
		{
			var source = this.GetSource(assetName);
			source.ContentManager.UnloadAsset(source.ContentPath);
		}

		/// <summary>
		/// Gets the source of an asset.
		/// </summary>
		/// <param name="assetName">The asset name.</param>
		/// <returns>The source.</returns>
		/// <exception cref="KeyNotFoundException">There is no asset with the name.</exception>
		private AssetSource GetSource(string assetName)
		{
			var sources = this.GetSources();
			var result = sources[assetName];

			return result;
		}

		/// <summary>
		/// Gets the source of each asset. When several content managers have the same name, the first wins.
		/// </summary>
		/// <returns>The sources by asset name.</returns>
		private Dictionary<string, AssetSource> GetSources()
		{
			if (this._sources is not null)
				return this._sources;

			var sources = new Dictionary<string, AssetSource>();

			foreach (var contentManagerName in this._loadingInstructionsService.GetContentManagerNames())
			{
				if (false == this._loadingInstructionsService.TryGetContentManager(contentManagerName, out var contentManager))
					continue;

				foreach (var assetName in this._getAssetNamesForContentManager(contentManagerName))
				{
					// The content manager keeps assets under a forward slash path and unloads by that exact path, so a backslash path would load but never unload.
					var contentPath = $"{contentManagerName}/{this._contentFolder}/{assetName}";

					var source = new AssetSource
					{
						ContentManager = contentManager,
						ContentPath = contentPath,
					};

					if (false == sources.TryAdd(assetName, source))
						this._loggingService.Log(LogLevel.Warn, nameof(ContentAssetProvider<TAsset, TContent>), $"The {this._contentFolder} asset '{assetName}' is in more than one content manager, so the first was kept.");
				}
			}

			this._sources = sources;

			return sources;
		}
	}
}
