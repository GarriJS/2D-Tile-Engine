namespace Engine.Core.Assets.Models.Contracts
{
	/// <summary>
	/// Represents an asset, holding the raw information of the asset as its own members.
	/// </summary>
	/// <remarks>
	/// Each type of asset is its own class, and that exact class is the key assets are looked up by, so assets are named
	/// within their class and the same name can be used by different classes. Several classes may hold the same raw
	/// information, such as a texture.
	/// </remarks>
	public interface IAmAAsset
	{
		/// <summary>
		/// Gets or sets the name the asset is looked up by.
		/// </summary>
		/// <remarks>The asset service sets it when the asset is loaded, so nothing else should set it.</remarks>
		public string Name { get; set; }
	}
}
