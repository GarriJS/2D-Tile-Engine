using Engine.Core.Assets.Models;
using Engine.Core.Assets.Services.Contracts;
using System;
using System.Collections.Generic;

namespace Engine.Core.Assets.Services
{
	/// <summary>
	/// Represents an asset service.
	/// </summary>
	public sealed class AssetService : IAssetService
	{
		/// <summary>
		/// The assets of each asset type, kept separately so names never collide across types.
		/// </summary>
		private readonly Dictionary<Type, AssetCollection> _collections = [];

		/// <summary>
		/// The scopes that have been created and not destroyed. Holding them here is what keeps them alive.
		/// </summary>
		private readonly HashSet<AssetScope> _scopes = [];


		/// <summary>
		/// Gets the scopes that have been created and not destroyed.
		/// </summary>
		public IReadOnlyCollection<AssetScope> Scopes { get => this._scopes; }

		/// <summary>
		/// Adds an asset type, so assets of it can be registered.
		/// </summary>
		/// <typeparam name="TAsset">The asset type.</typeparam>
		/// <returns>A value indicating whether the asset type was added, which it is not when it already exists.</returns>
		public bool AddAssetType<TAsset>() where TAsset : AssetType
		{
			var result = this.AddAssetType(typeof(TAsset));

			return result;
		}

		/// <summary>
		/// Adds an asset type, so assets of it can be registered.
		/// </summary>
		/// <param name="assetType">The asset type, which is a class deriving from <see cref="AssetType"/>.</param>
		/// <returns>A value indicating whether the asset type was added, which it is not when it already exists.</returns>
		/// <exception cref="ArgumentException">Thrown when the type is not an asset type.</exception>
		public bool AddAssetType(Type assetType)
		{
			ArgumentNullException.ThrowIfNull(assetType);

			if (false == typeof(AssetType).IsAssignableFrom(assetType))
				throw new ArgumentException($"{assetType.Name} is not an asset type, as it does not derive from {nameof(AssetType)}.", nameof(assetType));

			var collection = new AssetCollection();
			var result = this._collections.TryAdd(assetType, collection);

			return result;
		}

		/// <summary>
		/// Registers every asset the provider has, without loading any. Names already registered are kept.
		/// </summary>
		/// <typeparam name="TAsset">The asset type.</typeparam>
		/// <param name="provider">The provider.</param>
		/// <returns>A value indicating whether the asset type exists.</returns>
		public bool AddProvider<TAsset>(IAssetProvider<TAsset> provider) where TAsset : AssetType
		{
			ArgumentNullException.ThrowIfNull(provider);

			if (false == this._collections.TryGetValue(typeof(TAsset), out var collection))
				return false;

			foreach (var assetName in provider.GetAssetNames())
			{
				var name = assetName;
				_ = collection.TryAdd(name, () => provider.Load(name), asset => provider.Unload(name, asset));
			}

			return true;
		}

		/// <summary>
		/// Registers a single asset without loading it, for assets no provider covers such as generated ones.
		/// </summary>
		/// <typeparam name="TAsset">The asset type.</typeparam>
		/// <param name="assetName">The asset name.</param>
		/// <param name="load">The function that loads the asset.</param>
		/// <param name="unload">The action that unloads the asset.</param>
		/// <returns>A value indicating whether the asset was registered, which it is not when the asset type does not exist or the name is taken.</returns>
		public bool Register<TAsset>(string assetName, Func<TAsset> load, Action<TAsset> unload) where TAsset : AssetType
		{
			ArgumentNullException.ThrowIfNull(assetName);
			ArgumentNullException.ThrowIfNull(load);
			ArgumentNullException.ThrowIfNull(unload);

			if (false == this._collections.TryGetValue(typeof(TAsset), out var collection))
				return false;

			var result = collection.TryAdd(assetName, load, unload);

			return result;
		}

		/// <summary>
		/// Checks the asset out for the holder, loading it if needed.
		/// </summary>
		/// <typeparam name="TAsset">The asset type.</typeparam>
		/// <param name="assetName">The asset name.</param>
		/// <param name="holder">The object using the asset. The asset stays loaded while it is alive.</param>
		/// <param name="asset">The asset.</param>
		/// <returns>A value indicating whether the asset is registered.</returns>
		public bool TryCheckout<TAsset>(string assetName, object holder, out TAsset asset) where TAsset : AssetType
		{
			ArgumentNullException.ThrowIfNull(holder);

			asset = null;

			if (false == this.TryGetEntry<TAsset>(assetName, out var entry))
				return false;

			asset = (TAsset)entry.CheckOut(holder);

			return true;
		}

		/// <summary>
		/// Creates a scope, which the service keeps alive until it is destroyed.
		/// </summary>
		/// <param name="scopeName">The scope name.</param>
		/// <returns>The scope.</returns>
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

		/// <summary>
		/// Destroys the scope, so it stops keeping assets loaded. Assets nothing else uses are unloaded on the next sweep.
		/// </summary>
		/// <param name="scope">The scope.</param>
		public void DestroyScope(AssetScope scope)
		{
			ArgumentNullException.ThrowIfNull(scope);

			if (false == this._scopes.Remove(scope))
				return;

			scope.IsDestroyed = true;
			scope.PersistedEntries.Clear();
		}

		/// <summary>
		/// Keeps the asset loaded for the scope, loading it if needed.
		/// </summary>
		/// <typeparam name="TAsset">The asset type.</typeparam>
		/// <param name="assetName">The asset name.</param>
		/// <param name="scope">The scope.</param>
		/// <returns>A value indicating whether the asset is registered.</returns>
		/// <exception cref="ArgumentException">Thrown when the scope was not created by this service or has been destroyed.</exception>
		public bool Persist<TAsset>(string assetName, AssetScope scope) where TAsset : AssetType
		{
			ArgumentNullException.ThrowIfNull(scope);

			if (false == this._scopes.Contains(scope))
				throw new ArgumentException("The scope was not created by this asset service or has been destroyed.", nameof(scope));

			if (false == this.TryGetEntry<TAsset>(assetName, out var entry))
				return false;

			// A scope already holding the asset keeps it loaded, so it only needs to hold it once.
			if (true == scope.PersistedEntries.Add(entry))
				_ = entry.CheckOut(scope);

			return true;
		}

		/// <summary>
		/// Determines if the asset is currently loaded.
		/// </summary>
		/// <typeparam name="TAsset">The asset type.</typeparam>
		/// <param name="assetName">The asset name.</param>
		/// <returns>A value indicating whether the asset is loaded.</returns>
		public bool IsLoaded<TAsset>(string assetName) where TAsset : AssetType
		{
			var result = (true == this.TryGetEntry<TAsset>(assetName, out var entry)) &&
						 (true == entry.IsLoaded);

			return result;
		}

		/// <summary>
		/// Forgets holders that have been collected or destroyed and unloads every asset left with no holders.
		/// </summary>
		public void Sweep()
		{
			foreach (var collection in this._collections.Values)
				foreach (var entry in collection.Entries)
					entry.UnloadIfUnused();
		}

		/// <summary>
		/// Runs a full garbage collection so dropped holders are noticed, then sweeps.
		/// </summary>
		/// <remarks>This pauses the game, so call it at a transition such as a level unload, not every frame.</remarks>
		public void CollectAndSweep()
		{
			GC.Collect();
			this.Sweep();
		}

		/// <summary>
		/// Tries to get the entry of the asset.
		/// </summary>
		/// <typeparam name="TAsset">The asset type.</typeparam>
		/// <param name="assetName">The asset name.</param>
		/// <param name="entry">The entry.</param>
		/// <returns>A value indicating whether the asset is registered.</returns>
		private bool TryGetEntry<TAsset>(string assetName, out AssetEntry entry) where TAsset : AssetType
		{
			entry = null;
			var result = (true == this._collections.TryGetValue(typeof(TAsset), out var collection)) &&
						 (true == collection.TryGetEntry(assetName, out entry));

			return result;
		}
	}
}
