using Engine.Core.Assets.Models;
using Engine.Core.Assets.Models.Contracts;
using Engine.Core.Assets.Services.Contracts;
using Engine.Debugging.Enums;
using Engine.Debugging.Services.Contracts;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Engine.Core.Assets.Services
{
	/// <summary>
	/// Keeps one collection of assets per asset type, and loads and unloads them as their holders come and go.
	/// </summary>
	/// <param name="loggingService">The logging service.</param>
	/// <param name="assetLoadingService">The asset loading service, which says when a worker thread is loading.</param>
	public sealed class AssetService(ILoggingService loggingService, IAssetLoadingService assetLoadingService) : IAssetService
	{
		private readonly ILoggingService _loggingService = loggingService;
		private readonly IAssetLoadingService _assetLoadingService = assetLoadingService;

		/// <summary>
		/// The assets of each asset type, kept separately so names never collide across types.
		/// </summary>
		private readonly Dictionary<Type, AssetCollection> _collections = [];

		/// <summary>
		/// The scopes that have been created and not destroyed. Holding them here is what keeps them alive.
		/// </summary>
		private readonly HashSet<AssetScope> _scopes = [];
		/// <inheritdoc />
		public IReadOnlyCollection<AssetScope> Scopes { get => this._scopes; }

		/// <inheritdoc />
		public bool AddAssetType<TAsset>() where TAsset : class, IAmAAsset
		{
			var collection = new AssetCollection();
			var result = this._collections.TryAdd(typeof(TAsset), collection);

			return result;
		}

		/// <inheritdoc />
		public bool AddProvider<TAsset>(IAssetProvider<TAsset> provider) where TAsset : class, IAmAAsset
		{
			ArgumentNullException.ThrowIfNull(provider);

			if (false == this._collections.TryGetValue(typeof(TAsset), out var collection))
				return false;

			foreach (var conflictingAssetName in provider.GetConflictingAssetNames())
				this._loggingService.Log(LogLevel.Warn, nameof(AssetService), $"The {typeof(TAsset).Name} '{conflictingAssetName}' is offered more than once by the provider, so the first was kept.");

			foreach (var assetName in provider.GetAssetNames())
			{
				var name = assetName;

				if (false == collection.TryAdd(name, () => provider.Load(name), asset => provider.Unload(name, asset)))
					this._loggingService.Log(LogLevel.Warn, nameof(AssetService), $"The {typeof(TAsset).Name} '{name}' is already registered, so the provider's one was skipped.");
			}

			return true;
		}

		/// <inheritdoc />
		public bool Register<TAsset>(string assetName, Func<TAsset> load, Action<TAsset> unload) where TAsset : class, IAmAAsset
		{
			ArgumentNullException.ThrowIfNull(assetName);
			ArgumentNullException.ThrowIfNull(load);
			ArgumentNullException.ThrowIfNull(unload);

			if (false == this._collections.TryGetValue(typeof(TAsset), out var collection))
				return false;

			var result = collection.TryAdd(assetName, load, unload);

			return result;
		}

		/// <inheritdoc />
		public bool TryCheckout<TAsset>(string assetName, object holder, out TAsset asset) where TAsset : class, IAmAAsset
		{
			ArgumentNullException.ThrowIfNull(holder);

			asset = default!;

			if ((false == this.TryGetEntry<TAsset>(assetName, out var entry)) ||
				(false == this.CanLoadNow<TAsset>(entry)))
				return false;

			asset = (TAsset)entry.CheckOut(holder);

			return true;
		}

		/// <inheritdoc />
		public AssetScope CreateScope(string scopeName)
		{
			ArgumentException.ThrowIfNullOrEmpty(scopeName);

			var scope = new AssetScope
			{
				Name = scopeName,
			};
			_ = this._scopes.Add(scope);

			return scope;
		}

		/// <inheritdoc />
		public void DestroyScope(AssetScope scope)
		{
			ArgumentNullException.ThrowIfNull(scope);

			if (false == this._scopes.Remove(scope))
				return;

			scope.IsDestroyed = true;
			scope.PersistedEntries.Clear();
		}

		/// <inheritdoc />
		public bool Persist<TAsset>(string assetName, AssetScope scope) where TAsset : class, IAmAAsset
		{
			this.ValidateScope(scope);

			if ((false == this.TryGetEntry<TAsset>(assetName, out var entry)) ||
				(false == this.CanLoadNow<TAsset>(entry)))
				return false;

			// Holding is tracked once per holder, so a scope that already holds the asset only makes sure it is loaded.
			_ = scope.PersistedEntries.Add(entry);
			_ = entry.CheckOut(scope);

			return true;
		}

		/// <inheritdoc />
		public bool AddToScope<TAsset>(string assetName, AssetScope scope) where TAsset : class, IAmAAsset
		{
			this.ValidateScope(scope);

			if (false == this.TryGetEntry<TAsset>(assetName, out var entry))
				return false;

			_ = scope.PersistedEntries.Add(entry);
			entry.Hold(scope);

			return true;
		}

		/// <inheritdoc />
		public IReadOnlyCollection<string> GetAssetNames<TAsset>() where TAsset : class, IAmAAsset
		{
			var result = new List<string>();

			if (true == this._collections.TryGetValue(typeof(TAsset), out var collection))
				result.AddRange(collection.Names);

			return result;
		}

		/// <inheritdoc />
		public bool IsLoaded<TAsset>(string assetName) where TAsset : class, IAmAAsset
		{
			var result = (true == this.TryGetEntry<TAsset>(assetName, out var entry)) &&
						 (true == entry.IsLoaded);

			return result;
		}

		/// <inheritdoc />
		public void Sweep()
		{
			if (true == this._assetLoadingService.IsLoadingOnWorkerThread)
			{
				this._loggingService.Log(LogLevel.Warn, nameof(AssetService), "Assets were not swept, because a worker thread is loading. Sweep once the load is done.");

				return;
			}

			foreach (var collection in this._collections.Values)
				foreach (var entry in collection.Entries)
					entry.UnloadIfUnused();
		}

		/// <inheritdoc />
		/// <remarks>This pauses the game, so call it at a transition such as a level unload, not every frame.</remarks>
		public void CollectAndSweep()
		{
			GC.Collect();
			this.Sweep();
		}

		/// <summary>
		/// Determines if the asset can be loaded on the main thread now, which it can't when it isn't loaded while a worker thread
		/// is loading. That case is logged as a warning.
		/// </summary>
		/// <typeparam name="TAsset">The asset type.</typeparam>
		/// <param name="entry">The asset's entry.</param>
		/// <returns>A value indicating whether the asset can be loaded now.</returns>
		private bool CanLoadNow<TAsset>(AssetEntry entry) where TAsset : class, IAmAAsset
		{
			if ((false == this._assetLoadingService.IsLoadingOnWorkerThread) ||
				(true == entry.IsLoaded))
				return true;

			this._loggingService.Log(LogLevel.Warn, nameof(AssetService), $"The {typeof(TAsset).Name} '{entry.Name}' is not loaded and a worker thread is loading, so it was not loaded now. Add it to the scope being loaded, or wait until the load is done.");

			return false;
		}

		/// <summary>
		/// Checks that the scope was created by this service and not destroyed.
		/// </summary>
		/// <param name="scope">The scope.</param>
		/// <exception cref="ArgumentException">Thrown when the scope was not created by this service or has been destroyed.</exception>
		private void ValidateScope(AssetScope scope)
		{
			ArgumentNullException.ThrowIfNull(scope);

			if (false == this._scopes.Contains(scope))
				throw new ArgumentException("The scope was not created by this asset service or has been destroyed.", nameof(scope));
		}

		/// <summary>
		/// Tries to get the entry of the asset.
		/// </summary>
		/// <typeparam name="TAsset">The asset type.</typeparam>
		/// <param name="assetName">The asset name.</param>
		/// <param name="entry">The entry.</param>
		/// <returns>A value indicating whether the asset is registered.</returns>
		private bool TryGetEntry<TAsset>(string assetName, [NotNullWhen(true)] out AssetEntry? entry) where TAsset : class, IAmAAsset
		{
			entry = null;
			var result = (true == this._collections.TryGetValue(typeof(TAsset), out var collection)) &&
						 (true == collection.TryGetEntry(assetName, out entry));

			return result;
		}
	}
}
