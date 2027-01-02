using Engine.RunTime.Managers;
using Engine.RunTime.Models;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;

namespace EngineTests.RunTime
{
	/// <remarks>The drawing code shared with the world draw manager is tested in <see cref="RuntimeDrawManagerTests"/>.</remarks>
	[Collection(GameCollection.Name)]
	public sealed class RuntimeOverlaidDrawManagerTests(GameFixture gameFixture) : GameTestBase(gameFixture)
	{
		private RuntimeOverlaidDrawManager CreateManager(DrawContext? drawContext = null)
		{
			drawContext ??= new DrawContext(new Mock<IDrawingService>().Object, null!, null!);
			var manager = new RuntimeOverlaidDrawManager(this.Game, drawContext);
			manager.Initialize();

			return manager;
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

		[Fact]
		public void Draw_DrawsWithNoVisibleArea_EvenAfterAnotherDrawSetOne()
		{
			var drawContext = new DrawContext(new Mock<IDrawingService>().Object, null!, null!)
			{
				VisibleArea = new Rectangle(0, 0, 10, 10),
			};
			var manager = this.CreateManager(drawContext);
			Rectangle? visibleAreaWhileDrawing = Rectangle.Empty;
			manager.AddDrawable(new TestDrawable("a", 1, [], () => visibleAreaWhileDrawing = drawContext.VisibleArea));

			manager.Draw(new GameTime());

			Assert.Null(visibleAreaWhileDrawing);
		}
	}
}
