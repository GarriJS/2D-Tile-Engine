using Engine.Core.Files.Services;

namespace EngineTests.Core
{
	public class JsonServiceTests
	{
		[Theory]
		[InlineData("TestMap")]
		[InlineData("Test Map 2")]
		[InlineData("level-1_final")]
		public void IsValidFileName_ShouldAccept_OrdinaryNames(string fileName)
		{
			Assert.True(new JsonService().IsValidFileName(fileName));
		}

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		[InlineData("   ")]
		[InlineData("..\\outside")]
		[InlineData("../outside")]
		[InlineData("folder/name")]
		[InlineData("bad\0name")]
		public void IsValidFileName_ShouldReject_UnusableNames(string? fileName)
		{
			Assert.False(new JsonService().IsValidFileName(fileName!));
		}
	}
}
