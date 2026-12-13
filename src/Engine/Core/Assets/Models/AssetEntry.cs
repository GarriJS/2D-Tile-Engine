using System;
using System.Collections.Generic;

namespace Engine.Core.Assets.Models
{
	/// <summary>
	/// Represents a registered asset, whether or not it is currently loaded, and everything keeping it loaded.
	/// </summary>
	internal sealed class AssetEntry
	{
		/// <summary>
		/// The objects and scopes using the asset. They are weak, so an object that is collected stops counting.
		/// </summary>
		private readonly List<WeakReference<object>> _holders = [];

		/// <summary>
		/// Gets or sets the asset name.
		/// </summary>
		public required string Name { get; set; }

		/// <summary>
		/// Gets or sets the function that loads the asset.
		/// </summary>
		public required Func<AssetType> Load { get; set; }

		/// <summary>
		/// Gets or sets the action that unloads the asset.
		/// </summary>
		public required Action<AssetType> Unload { get; set; }

		/// <summary>
		/// Gets the loaded asset, or null when it is not loaded.
		/// </summary>
		public AssetType Asset { get; private set; }

		/// <summary>
		/// Gets a value indicating whether the asset is loaded.
		/// </summary>
		public bool IsLoaded { get => this.Asset is not null; }

		/// <summary>
		/// Checks the asset out for the holder, loading it if needed.
		/// </summary>
		/// <param name="holder">The object or scope using the asset.</param>
		/// <returns>The asset.</returns>
		public AssetType CheckOut(object holder)
		{
			var holderReference = new WeakReference<object>(holder);
			this._holders.Add(holderReference);
			var result = this.EnsureLoaded();

			return result;
		}

		/// <summary>
		/// Forgets holders that have been collected or destroyed, then unloads the asset if none are left.
		/// </summary>
		public void UnloadIfUnused()
		{
			if (false == this.IsLoaded)
				return;

			_ = this._holders.RemoveAll(IsGone);

			if (0 < this._holders.Count)
				return;

			this.Unload(this.Asset);
			this.Asset = null;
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
		/// Loads the asset and gives it its name if it is not loaded.
		/// </summary>
		/// <returns>The loaded asset.</returns>
		/// <exception cref="InvalidOperationException">Thrown when loading produces no asset.</exception>
		private AssetType EnsureLoaded()
		{
			if (this.Asset is null)
			{
				var loadedAsset = this.Load() ?? throw new InvalidOperationException($"Loading the asset {this.Name} produced nothing.");
				loadedAsset.Name = this.Name;
				this.Asset = loadedAsset;
			}

			var result = this.Asset;

			return result;
		}
	}
}
