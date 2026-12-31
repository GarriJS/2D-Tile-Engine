using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Models.Contracts;

namespace EngineTests.Core.Initialization
{
	public static class LoadingInstructionsTestHelpers
	{
		public static ContentManagerLinkage Link<TContentKind>(string contentManagerName, string contentName) where TContentKind : IAmAContentKind
		{
			var result = new ContentManagerLinkage
			{
				ContentManagerName = contentManagerName,
				ContentFolder = TContentKind.ContentFolder,
				ContentName = contentName,
			};

			return result;
		}
	}
}
