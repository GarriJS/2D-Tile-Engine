using Engine.Core.Assets.Models;

namespace Engine.Core.Assets.Services.Contracts
{
	/// <summary>
	/// Loads a scope's assets in the background, so a large load, such as a level's, doesn't stall a frame, and reports how far
	/// it has got, for a loading screen.
	/// </summary>
	/// <remarks>
	/// Add the assets to a scope with <see cref="IAssetService.AddToScope{TAsset}"/>, then call <see cref="LoadScope"/> and read
	/// the returned <see cref="AssetScopeLoad"/> each frame until it is done. Where the loads run is set by
	/// <see cref="Settings.Models.EngineSettings.AssetLoadingMode"/>. Loaded assets become usable on the main thread, at the
	/// start of a frame, and nothing on the main thread ever waits for the loads.
	/// </remarks>
	public interface IAssetLoadingService
	{
		/// <summary>
		/// Gets a value indicating whether a worker thread is loading. While it is, an asset that isn't loaded yet can't be
		/// checked out, persisted or swept, so build new objects that need such assets once the load is done.
		/// </summary>
		public bool IsLoadingOnWorkerThread { get; }

		/// <summary>
		/// Starts loading every asset in the scope that isn't loaded yet.
		/// </summary>
		/// <param name="scope">The scope.</param>
		/// <returns>The load, which is already done when every asset in the scope is loaded.</returns>
		/// <exception cref="System.ArgumentException">Thrown when the scope has been destroyed.</exception>
		public AssetScopeLoad LoadScope(AssetScope scope);
	}
}
