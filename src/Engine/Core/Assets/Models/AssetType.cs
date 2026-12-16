namespace Engine.Core.Assets.Models
{
	/// <summary>
	/// Represents a type of asset, holding the raw information of the asset as its own members.
	/// </summary>
	/// <remarks>
	/// Each type of asset is its own class, and that exact class is the key assets are looked up by, so assets are named
	/// within their class and the same name can be used by different classes. Several classes may hold the same raw
	/// information, such as images and tile sets that both hold a texture.
	/// </remarks>
	public abstract class AssetType
	{
		/// <summary>
		/// Gets the name the asset is looked up by, which the asset service sets when the asset is loaded.
		/// </summary>
		public string Name { get; internal set; } = string.Empty;
	}
}
