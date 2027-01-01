using Engine.Core.Initialization.Models.Contracts;

namespace Engine.Core.Initialization.Models.BuiltIn
{
	/// <summary>
	/// Represents the content kind of sound effects, kept in the <c>SoundEffects</c> folder of each content manager.
	/// </summary>
	public sealed class SoundEffectContentKind : IAmAContentKind
	{
		/// <inheritdoc />
		public static string ContentFolder { get; } = "SoundEffects";
	}
}
