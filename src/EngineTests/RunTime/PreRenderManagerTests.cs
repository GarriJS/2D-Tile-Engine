using Engine.RunTime.Managers;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;

namespace EngineTests.RunTime
{
	[Collection(GameCollection.Name)]
	public class PreRenderManagerTests(GameFixture gameFixture) : GameTestBase(gameFixture)
	{
		private PreRenderManager CreateManager()
		{
			var drawContext = new DrawContext(new Mock<IDrawingService>().Object, null!, null!);
			var manager = new PreRenderManager(this.Game, drawContext, Color.CornflowerBlue);

			return manager;
		}

		[Fact]
		public void AddOverlaidPrerender_AddsToTheOverlaidList_NotTheNormalList()
		{
			var manager = this.CreateManager();
			var prerender = new Mock<IAmPreRenderable>().Object;

			manager.AddOverlaidPrerender(prerender);

			Assert.Equal([prerender], manager.OverlaidPrerenders);
			Assert.Empty(manager.PreRenders);
		}

		[Fact]
		public void RemoveOverlaidPrerender_RemovesFromTheOverlaidListOnly()
		{
			var manager = this.CreateManager();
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
			var manager = this.CreateManager();
			var prerender = new Mock<IAmPreRenderable>().Object;

			manager.AddPrerender(prerender);
			manager.AddPrerender(prerender);

			Assert.Equal([prerender], manager.PreRenders);
		}

		[Fact]
		public void AddOverlaidPrerender_IgnoresThePrerender_WhenItIsAlreadyAdded()
		{
			var manager = this.CreateManager();
			var prerender = new Mock<IAmPreRenderable>().Object;

			manager.AddOverlaidPrerender(prerender);
			manager.AddOverlaidPrerender(prerender);

			Assert.Equal([prerender], manager.OverlaidPrerenders);
		}
	}
}
