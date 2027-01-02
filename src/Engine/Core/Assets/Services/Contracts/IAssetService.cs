using Engine.Core.Assets.Models;
using Engine.Core.Assets.Models.Contracts;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Engine.Core.Assets.Services.Contracts
{
	/// <summary>
	/// Represents a service that loads assets when something uses them and unloads them once nothing does.
	/// </summary>
	/// <remarks>
	/// Assets are named within their <see cref="IAmAAsset"/> class, and that exact class is the key they are looked up by.
	/// Asset types are added with <see cref="AddAssetType{TAsset}"/>, which the engine does for its own types and other projects do
	/// through the asset registrations they give the engine.
	/// An asset stays loaded while any holder is alive, where a holder is an object that checked it out or a scope that
	/// persists it. Holders are tracked weakly, so nothing has to give an asset back, and the service keeps its scopes
	/// alive until they are destroyed. Unloading only happens in <see cref="Sweep"/>.
	/// A scope's assets can also be loaded in the background, through <see cref="AddToScope{TAsset}"/> and
	/// <see cref="IAssetLoadingService.LoadScope"/>. While a worker thread is loading
	/// (<see cref="IAssetLoadingService.IsLoadingOnWorkerThread"/>), an asset that isn't loaded yet can't
	/// be checked out, persisted or swept, because loading it on the main thread at the same time could corrupt the content
	/// manager or deadlock: MonoGame hands graphics content to the main thread, which would be waiting for the worker.
	/// </remarks>
	public interface IAssetService
	{
		/// <summary>
		/// Gets the scopes that have been created and not destroyed.
		/// </summary>
		public IReadOnlyCollection<AssetScope> Scopes { get; }

		/// <summary>
		/// Adds an asset type, so assets of it can be registered.
		/// </summary>
		/// <typeparam name="TAsset">The asset type.</typeparam>
		/// <returns>A value indicating whether the asset type was added, which it is not when it already exists.</returns>
		public bool AddAssetType<TAsset>() where TAsset : class, IAmAAsset;

		/// <summary>
		/// Registers every asset the provider has, without loading any. Names already registered are kept.
		/// </summary>
		/// <typeparam name="TAsset">The asset type.</typeparam>
		/// <param name="provider">The provider.</param>
		/// <returns>A value indicating whether the asset type exists.</returns>
		public bool AddProvider<TAsset>(IAssetProvider<TAsset> provider) where TAsset : class, IAmAAsset;

		/// <summary>
		/// Registers a single asset without loading it, for assets no provider covers such as generated ones.
		/// </summary>
		/// <typeparam name="TAsset">The asset type.</typeparam>
		/// <param name="assetName">The asset name.</param>
		/// <param name="load">The function that loads the asset.</param>
		/// <param name="unload">The action that unloads the asset.</param>
		/// <returns>A value indicating whether the asset was registered, which it is not when the asset type does not exist or the name is taken.</returns>
		public bool Register<TAsset>(string assetName, Func<TAsset> load, Action<TAsset> unload) where TAsset : class, IAmAAsset;

		/// <summary>
		/// Checks the asset out for the holder, loading it if needed.
		/// </summary>
		/// <typeparam name="TAsset">The asset type.</typeparam>
		/// <param name="assetName">The asset name.</param>
		/// <param name="holder">The object using the asset. The asset stays loaded while it is alive.</param>
		/// <param name="asset">The asset.</param>
		/// <returns>
		/// A value indicating whether the asset was checked out, which it is not when it isn't registered, or when it isn't
		/// loaded while a worker thread is loading (which is logged as a warning).
		/// </returns>
		public bool TryCheckout<TAsset>(string assetName, object holder, [MaybeNullWhen(false)] out TAsset asset) where TAsset : class, IAmAAsset;

		/// <summary>
		/// Creates a scope, which the service keeps alive until it is destroyed.
		/// </summary>
		/// <param name="scopeName">The scope name.</param>
		/// <returns>The scope.</returns>
		public AssetScope CreateScope(string scopeName);

		/// <summary>
		/// Destroys the scope, so it stops keeping assets loaded. Assets nothing else uses are unloaded on the next sweep.
		/// </summary>
		/// <param name="scope">The scope.</param>
		public void DestroyScope(AssetScope scope);

		/// <summary>
		/// Keeps the asset loaded for the scope, loading it if needed.
		/// </summary>
		/// <typeparam name="TAsset">The asset type.</typeparam>
		/// <param name="assetName">The asset name.</param>
		/// <param name="scope">The scope.</param>
		/// <returns>
		/// A value indicating whether the asset is persisted, which it is not when it isn't registered, or when it isn't loaded
		/// while a worker thread is loading (which is logged as a warning).
		/// </returns>
		/// <exception cref="ArgumentException">Thrown when the scope was not created by this service or has been destroyed.</exception>
		public bool Persist<TAsset>(string assetName, AssetScope scope) where TAsset : class, IAmAAsset;

		/// <summary>
		/// Adds the asset to the scope without loading it, so <see cref="IAssetLoadingService.LoadScope"/> can load it in the
		/// background. From then on the scope keeps it loaded, as <see cref="Persist{TAsset}"/> does.
		/// </summary>
		/// <typeparam name="TAsset">The asset type.</typeparam>
		/// <param name="assetName">The asset name.</param>
		/// <param name="scope">The scope.</param>
		/// <returns>A value indicating whether the asset is registered.</returns>
		/// <exception cref="ArgumentException">Thrown when the scope was not created by this service or has been destroyed.</exception>
		public bool AddToScope<TAsset>(string assetName, AssetScope scope) where TAsset : class, IAmAAsset;

		/// <summary>
		/// Gets the names of the assets registered under the asset type.
		/// </summary>
		/// <typeparam name="TAsset">The asset type.</typeparam>
		/// <returns>The asset names, which are none when the asset type has not been added.</returns>
		public IReadOnlyCollection<string> GetAssetNames<TAsset>() where TAsset : class, IAmAAsset;

		/// <summary>
		/// Determines if the asset is currently loaded.
		/// </summary>
		/// <typeparam name="TAsset">The asset type.</typeparam>
		/// <param name="assetName">The asset name.</param>
		/// <returns>A value indicating whether the asset is loaded.</returns>
		public bool IsLoaded<TAsset>(string assetName) where TAsset : class, IAmAAsset;

		/// <summary>
		/// Forgets holders that have been collected or destroyed and unloads every asset left with no holders. Does nothing,
		/// and logs a warning, while a worker thread is loading, as unloading then could corrupt the content manager it uses.
		/// </summary>
		public void Sweep();

		/// <summary>
		/// Runs a full garbage collection so dropped holders are noticed, then sweeps.
		/// </summary>
		/// <remarks>This pauses the game, so call it at a transition such as a level unload, not every frame.</remarks>
		public void CollectAndSweep();
	}
}
