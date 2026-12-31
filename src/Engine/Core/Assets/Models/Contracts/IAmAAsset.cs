namespace Engine.Core.Assets.Models.Contracts
{
	/// <summary>
	/// Represents an asset, holding the raw information of the asset as its own members.
	/// </summary>
	/// <remarks>
	/// Each type of asset is its own class, and that exact class is the key assets are looked up by, so assets are named
	/// within their class and the same name can be used by different classes. Several classes may hold the same raw
	/// information, such as a texture. An asset doesn't carry its name: whoever checks it out already looked it up by that
	/// name, so there is nothing on the asset to rename.
	/// </remarks>
	public interface IAmAAsset
	{
	}
}
