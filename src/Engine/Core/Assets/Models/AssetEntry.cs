using Engine.Core.Assets.Models.Contracts;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Engine.Core.Assets.Models
{
	/// <summary>
	/// Represents a registered asset, whether or not it is currently loaded, and everything keeping it loaded.
	/// </summary>
	internal sealed class AssetEntry
	{
		/// <summary>
		/// The fewest holders at which checking out forgets the holders that are gone.
		/// </summary>
		private const int MinimumPruneThreshold = 64;

		/// <summary>
		/// The number of holders at which the next new holder first forgets the holders that are gone. It is set to twice the
		/// holders left after each pass, so passes get rarer as more holders stay alive and the cost per checkout stays small.
		/// </summary>
		private int _pruneThreshold = MinimumPruneThreshold;

		/// <summary>
		/// The objects and scopes using the asset. They are weak, so an object that is collected stops counting.
		/// </summary>
		private readonly List<WeakReference<object>> _holders = [];

		/// <summary>
		/// The holders already in <see cref="_holders"/>, so checking out again does not track the same holder twice.
		/// It looks holders up by reference without keeping them alive, so it stays fast with many holders.
		/// </summary>
		private readonly ConditionalWeakTable<object, object?> _trackedHolders = new();

		/// <summary>
		/// Gets or sets the asset name.
		/// </summary>
		public required string Name { get; set; }

		/// <summary>
		/// Gets or sets the function that loads the asset.
		/// </summary>
		public required Func<IAmAAsset> Load { get; set; }

		/// <summary>
		/// Gets or sets the action that unloads the asset.
		/// </summary>
		public required Action<IAmAAsset> Unload { get; set; }

		/// <summary>
		/// Gets the loaded asset, or null when it is not loaded.
		/// </summary>
		public IAmAAsset? Asset { get; private set; }

		/// <summary>
		/// Gets a value indicating whether the asset is loaded.
		/// </summary>
		[MemberNotNullWhen(true, nameof(Asset))]
		public bool IsLoaded { get => this.Asset is not null; }

		/// <summary>
		/// Gets the number of holders being tracked, including any that are gone but not yet swept.
		/// </summary>
		public int HolderCount { get => this._holders.Count; }

		/// <summary>
		/// Checks the asset out for the holder, loading it if needed. A holder that already has the asset is only tracked once.
		/// </summary>
		/// <remarks>
		/// Holders that are gone are also forgotten here from time to time, not only on a sweep, so the holder list cannot grow
		/// without limit when many short-lived objects use the asset between sweeps.
		/// </remarks>
		/// <param name="holder">The object or scope using the asset.</param>
		/// <returns>The asset.</returns>
		public IAmAAsset CheckOut(object holder)
		{
			this.Hold(holder);
			var result = this.EnsureLoaded();

			return result;
		}

		/// <summary>
		/// Tracks the holder without loading the asset, so a background load can load it later. A holder that already has the
		/// asset is only tracked once.
		/// </summary>
		/// <param name="holder">The object or scope using the asset.</param>
		public void Hold(object holder)
		{
			if (false == this._trackedHolders.TryAdd(holder, null))
				return;

			if (this._pruneThreshold <= this._holders.Count)
				this.ForgetGoneHolders();

			var holderReference = new WeakReference<object>(holder);
			this._holders.Add(holderReference);
		}

		/// <summary>
		/// Keeps the asset a background load produced, unless it was loaded some other way first.
		/// </summary>
		/// <remarks>Call it on the main thread, as nothing else in the entry is safe to change from another thread.</remarks>
		/// <param name="asset">The asset.</param>
		public void SetLoadedAsset(IAmAAsset asset)
		{
			if (true == this.IsLoaded)
				return;

			this.Asset = asset;
		}

		/// <summary>
		/// Forgets holders that have been collected or destroyed, then unloads the asset if none are left.
		/// </summary>
		public void UnloadIfUnused()
		{
			if (false == this.IsLoaded)
				return;

			this.ForgetGoneHolders();

			if (0 < this._holders.Count)
				return;

			this.Unload(this.Asset);
			this.Asset = null;
		}

		/// <summary>
		/// Forgets holders that have been collected or destroyed, and sets when checking out should next do so.
		/// </summary>
		private void ForgetGoneHolders()
		{
			_ = this._holders.RemoveAll(IsGone);
			this._pruneThreshold = Math.Max(MinimumPruneThreshold, this._holders.Count * 2);
		}

		/// <summary>
		/// Determines if the holder no longer counts, because it was collected or is a destroyed scope.
		/// </summary>
		/// <param name="holderReference">The reference to the holder.</param>
		/// <returns>A value indicating whether the holder is gone.</returns>
		private static bool IsGone(WeakReference<object> holderReference)
		{
			var result = (false == holderReference.TryGetTarget(out var holder)) ||
						 (holder is AssetScope { IsDestroyed: true });

			return result;
		}

		/// <summary>
		/// Loads the asset if it is not loaded.
		/// </summary>
		/// <returns>The loaded asset.</returns>
		/// <exception cref="InvalidOperationException">Thrown when loading produces no asset.</exception>
		public IAmAAsset EnsureLoaded()
		{
			var result = this.Asset;

			if (result is null)
			{
				var loadedAsset = this.Load() ?? throw new InvalidOperationException($"Loading the asset {this.Name} produced nothing.");
				this.Asset = loadedAsset;
				result = loadedAsset;
			}

			return result;
		}
	}
}
