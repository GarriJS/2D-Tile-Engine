using Engine.Core.Initialization.Models.Contracts;

namespace Engine.Core.Initialization.Models.BuiltIn
{
	/// <summary>
	/// Represents the content kind of images.
	/// </summary>
	public sealed class ImageContentKind : IAmAContentKind
	{
		/// <inheritdoc />
		public static string ContentFolder { get; } = "Images";
	}
}
