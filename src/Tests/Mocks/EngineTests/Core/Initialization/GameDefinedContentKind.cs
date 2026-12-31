using Engine.Core.Initialization.Models.Contracts;

namespace EngineTests.Core.Initialization
{
	public sealed class GameDefinedContentKind : IAmAContentKind
	{
		public static string ContentFolder { get; } = "GameDefined";
	}
}
