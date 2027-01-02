using System.Collections.Generic;

namespace Engine.Core.Assets.Models
{
	/// <summary>
	/// Represents a background load of a scope's assets, and how far it has got. A loading screen reads it each frame.
	/// </summary>
	/// <remarks>
	/// Only the engine creates one, and it only changes on the main thread, between updates, so game code can read it at any
	/// time on the main thread.
	/// </remarks>
	public sealed class AssetScopeLoad
	{
		/// <summary>
		/// The names of the assets that failed to load.
		/// </summary>
		private readonly List<string> _failedAssetNames = [];

		/// <summary>
		/// Creates the load.
		/// </summary>
		/// <param name="scope">The scope whose assets are loaded.</param>
		/// <param name="totalCount">The number of assets to load.</param>
		internal AssetScopeLoad(AssetScope scope, int totalCount)
		{
			this.Scope = scope;
			this.TotalCount = totalCount;
		}

		/// <summary>
		/// Gets the scope whose assets are loaded.
		/// </summary>
		public AssetScope Scope { get; }

		/// <summary>
		/// Gets the number of assets the load started with.
		/// </summary>
		public int TotalCount { get; }

		/// <summary>
		/// Gets the number of assets loaded so far.
		/// </summary>
		public int LoadedCount { get; private set; }

		/// <summary>
		/// Gets the names of the assets that failed to load. The reasons are logged.
		/// </summary>
		public IReadOnlyList<string> FailedAssetNames { get => this._failedAssetNames; }

		/// <summary>
		/// Gets the share of assets finished, loaded or failed, from 0 to 1. It is 1 when there was nothing to load.
		/// </summary>
		public float Progress
		{
			get => (0 == this.TotalCount) ? 1 : (this.LoadedCount + this._failedAssetNames.Count) / (float)this.TotalCount;
		}

		/// <summary>
		/// Gets a value indicating whether every asset has loaded or failed.
		/// </summary>
		public bool IsDone { get => this.TotalCount <= this.LoadedCount + this._failedAssetNames.Count; }

		/// <summary>
		/// Counts an asset as loaded.
		/// </summary>
		internal void AddLoaded()
		{
			this.LoadedCount++;
		}

		/// <summary>
		/// Counts an asset as failed.
		/// </summary>
		/// <param name="assetName">The asset name.</param>
		internal void AddFailed(string assetName)
		{
			this._failedAssetNames.Add(assetName);
		}
	}
}
