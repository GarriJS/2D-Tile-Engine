using Engine.Core.Types.Models;

namespace EngineTests.Core.Types
{
	/// <summary>
	/// Represents a second kind of named type, to check that kinds sharing a name stay apart.
	/// </summary>
	public sealed record TestNamedType : NamedType;
}
