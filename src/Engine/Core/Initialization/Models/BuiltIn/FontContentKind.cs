using Engine.Core.Initialization.Models.Contracts;

namespace Engine.Core.Initialization.Models.BuiltIn
{
	/// <summary>
	/// Represents the content kind of sprite fonts, kept in the <c>Fonts</c> folder of each content manager.
	/// </summary>
	public sealed class FontContentKind : IAmAContentKind
	{
		/// <inheritdoc />
		public static string ContentFolder { get; } = "Fonts";
	}
}
