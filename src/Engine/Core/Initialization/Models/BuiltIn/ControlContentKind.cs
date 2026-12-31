using Engine.Core.Initialization.Models.Contracts;

namespace Engine.Core.Initialization.Models.BuiltIn
{
	/// <summary>
	/// Represents the content kind of controls files, which hold the action controls.
	/// </summary>
	public sealed class ControlContentKind : IAmAContentKind
	{
		/// <inheritdoc />
		public static string ContentFolder { get; } = "Controls";
	}
}
