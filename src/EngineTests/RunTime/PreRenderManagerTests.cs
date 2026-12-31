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

		[Fact]
		public void PreRenderAll_PreRendersOnlyThePrerendersThatShould()
		{
			var manager = this.CreateManager();
			var ready = new Mock<IAmPreRenderable>();
			ready.Setup(e => e.ShouldPreRender()).Returns(true);
			var notReady = new Mock<IAmPreRenderable>();
			notReady.Setup(e => e.ShouldPreRender()).Returns(false);
			manager.AddPrerender(ready.Object);
			manager.AddOverlaidPrerender(notReady.Object);

			manager.PreRenderAll(new GameTime());

			ready.Verify(e => e.PreRender(It.IsAny<GameTime>(), It.IsAny<DrawContext>()), Times.Once);
			notReady.Verify(e => e.PreRender(It.IsAny<GameTime>(), It.IsAny<DrawContext>()), Times.Never);
		}

		[Fact]
		public void PreRenderAll_LetsAPrerenderChangeTheLists_WhileDrawing()
		{
			var manager = this.CreateManager();
			var added = new Mock<IAmPreRenderable>();
			added.Setup(e => e.ShouldPreRender()).Returns(true);
			var second = new Mock<IAmPreRenderable>();
			second.Setup(e => e.ShouldPreRender()).Returns(true);
			var first = new Mock<IAmPreRenderable>();
			first.Setup(e => e.ShouldPreRender()).Returns(true);
			first.Setup(e => e.PreRender(It.IsAny<GameTime>(), It.IsAny<DrawContext>()))
				 .Callback(() =>
				 {
					 manager.RemovePrerender(first.Object);
					 manager.AddPrerender(added.Object);
					 manager.AddOverlaidPrerender(added.Object);
				 });
			manager.AddPrerender(first.Object);
			manager.AddPrerender(second.Object);

			manager.PreRenderAll(new GameTime());

			// The changes made while drawing take effect for the list being visited the next frame.
			second.Verify(e => e.PreRender(It.IsAny<GameTime>(), It.IsAny<DrawContext>()), Times.Once);
			Assert.Equal([second.Object, added.Object], manager.PreRenders);
			Assert.Equal([added.Object], manager.OverlaidPrerenders);
		}
	}
}
