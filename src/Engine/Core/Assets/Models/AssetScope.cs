using System.Collections.Generic;

namespace Engine.Core.Assets.Models
{
	/// <summary>
	/// Represents a scope that keeps assets loaded, such as a level or the whole life of the game.
	/// </summary>
	/// <remarks>
	/// A scope is created and kept alive by the asset service, and it keeps an asset loaded by being a holder of it,
	/// like any other object. Once it is destroyed it no longer counts as a holder.
	/// </remarks>
	public sealed class AssetScope
	{
		/// <summary>
		/// Gets or sets the scope name.
		/// </summary>
		public required string Name { get; set; }

		/// <summary>
		/// Gets a value indicating whether the scope has been destroyed.
		/// </summary>
		public bool IsDestroyed { get; internal set; }

		/// <summary>
		/// Gets the assets the scope is holding, so each is only held once.
		/// </summary>
		internal HashSet<AssetEntry> PersistedEntries { get; } = [];
	}
}
