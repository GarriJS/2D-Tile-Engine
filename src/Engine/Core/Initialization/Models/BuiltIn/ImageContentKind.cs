using Engine.Core.Initialization.Models.Contracts;

namespace Engine.Core.Initialization.Models.BuiltIn
{
	/// <summary>
	/// Represents the content kind of textures, kept in the <c>Images</c> folder of each content manager.
	/// </summary>
	public sealed class ImageContentKind : IAmAContentKind
	{
		/// <inheritdoc />
		public static string ContentFolder { get; } = "Images";
	}
}
