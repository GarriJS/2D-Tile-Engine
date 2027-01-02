using Engine.Core.Assets.Models.Contracts;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Engine.Core.Assets.Models
{
	/// <summary>
	/// Represents the assets of one asset type, by name.
	/// </summary>
	internal sealed class AssetCollection
	{
		/// <summary>
		/// The entries by asset name.
		/// </summary>
		private readonly Dictionary<string, AssetEntry> _entries = [];

		/// <summary>
		/// Gets the asset names.
		/// </summary>
		public IReadOnlyCollection<string> Names { get => this._entries.Keys; }

		/// <summary>
		/// Gets the entries of every registered asset, loaded or not.
		/// </summary>
		public IEnumerable<AssetEntry> Entries { get => this._entries.Values; }

		/// <summary>
		/// Tries to register an asset without loading it.
		/// </summary>
		/// <typeparam name="TAsset">The asset type.</typeparam>
		/// <param name="assetName">The asset name.</param>
		/// <param name="load">The function that loads the asset.</param>
		/// <param name="unload">The action that unloads the asset.</param>
		/// <returns>A value indicating whether the asset was registered, which it is not when the name is taken.</returns>
		public bool TryAdd<TAsset>(string assetName, Func<TAsset> load, Action<TAsset> unload) where TAsset : class, IAmAAsset
		{
			var entry = new AssetEntry
			{
				Name = assetName,
				Load = load,
				Unload = asset => unload((TAsset)asset),
			};
			var result = this._entries.TryAdd(assetName, entry);

			return result;
		}

		/// <summary>
		/// Tries to get the entry of the asset.
		/// </summary>
		/// <param name="assetName">The asset name.</param>
		/// <param name="entry">The entry.</param>
		/// <returns>A value indicating whether the asset is registered.</returns>
		public bool TryGetEntry(string assetName, [NotNullWhen(true)] out AssetEntry? entry)
		{
			var result = this._entries.TryGetValue(assetName, out entry);

			return result;
		}
	}
}
