using Engine.RunTime.Managers;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;

namespace EngineTests.RunTime
{
	/// <remarks>The drawing code shared with the world draw manager is tested in <see cref="RuntimeDrawManagerTests"/>.</remarks>
	[Collection(GameCollection.Name)]
	public class RuntimeOverlaidDrawManagerTests(GameFixture gameFixture) : GameTestBase(gameFixture)
	{
		private RuntimeOverlaidDrawManager CreateManager(DrawContext? drawContext = null, IPreRenderService? preRenderService = null)
		{
			drawContext ??= new DrawContext(new Mock<IDrawingService>().Object, null!, null!);
			preRenderService ??= new Mock<IPreRenderService>().Object;
			var manager = new RuntimeOverlaidDrawManager(this.Game, preRenderService, drawContext);
			manager.Initialize();

			return manager;
		}

		[Fact]
		public void AddDrawable_AddsTheOverlaidPrerenderToTheGivenPreRenderService()
		{
			var preRenderService = new Mock<IPreRenderService>();
			var manager = this.CreateManager(preRenderService: preRenderService.Object);
			var drawableMock = new Mock<IAmDrawable>();
			var preRenderable = drawableMock.As<IAmPreRenderable>();

			manager.AddDrawable(drawableMock.Object);

			preRenderService.Verify(e => e.AddOverlaidPrerender(preRenderable.Object), Times.Once);
			preRenderService.Verify(e => e.AddPrerender(It.IsAny<IAmPreRenderable>()), Times.Never);
		}

		[Fact]
		public void RemoveDrawable_RemovesTheOverlaidPrerenderFromTheGivenPreRenderService()
		{
			var preRenderService = new Mock<IPreRenderService>();
			var manager = this.CreateManager(preRenderService: preRenderService.Object);
			var drawableMock = new Mock<IAmDrawable>();
			var preRenderable = drawableMock.As<IAmPreRenderable>();
			manager.AddDrawable(drawableMock.Object);

			manager.RemoveDrawable(drawableMock.Object);

			preRenderService.Verify(e => e.RemoveOverlaidPrerender(preRenderable.Object), Times.Once);
		}

		[Fact]
		public void Draw_BeginsWithoutATransform()
		{
			var drawingServiceMock = new Mock<IDrawingService>();
			var manager = this.CreateManager(new DrawContext(drawingServiceMock.Object, null!, null!));

			manager.Draw(new GameTime());

			drawingServiceMock.Verify(d => d.BeginDraw(null, null), Times.Once);
			drawingServiceMock.Verify(d => d.EndDraw(), Times.Once);
		}
	}
}
