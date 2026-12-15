using Engine.RunTime.Managers;
using Engine.RunTime.Models.Contracts;
using Moq;

namespace EngineTests.RunTime
{
	public class PreRenderManagerTests : GameTestBase
	{
		[Fact]
		public void AddOverlaidPrerender_AddsToTheOverlaidList_NotTheNormalList()
		{
			var manager = new PreRenderManager(this.CreateGame());
			var prerender = new Mock<IAmPreRenderable>().Object;

			manager.AddOverlaidPrerender(prerender);

			Assert.Equal([prerender], manager.OverlaidPrerenders);
			Assert.Empty(manager.PreRenders);
		}

		[Fact]
		public void RemoveOverlaidPrerender_RemovesFromTheOverlaidListOnly()
		{
			var manager = new PreRenderManager(this.CreateGame());
			var prerender = new Mock<IAmPreRenderable>().Object;
			manager.AddPrerender(prerender);
			manager.AddOverlaidPrerender(prerender);

			manager.RemoveOverlaidPrerender(prerender);

			Assert.Empty(manager.OverlaidPrerenders);
			Assert.Equal([prerender], manager.PreRenders);
		}

		[Fact]
		public void AddPrerender_IgnoresThePrerender_WhenItIsAlreadyAdded()
		{
			var manager = new PreRenderManager(this.CreateGame());
			var prerender = new Mock<IAmPreRenderable>().Object;

			manager.AddPrerender(prerender);
			manager.AddPrerender(prerender);

			Assert.Equal([prerender], manager.PreRenders);
		}

		[Fact]
		public void AddOverlaidPrerender_IgnoresThePrerender_WhenItIsAlreadyAdded()
		{
			var manager = new PreRenderManager(this.CreateGame());
			var prerender = new Mock<IAmPreRenderable>().Object;

			manager.AddOverlaidPrerender(prerender);
			manager.AddOverlaidPrerender(prerender);

			Assert.Equal([prerender], manager.OverlaidPrerenders);
		}
	}
}
