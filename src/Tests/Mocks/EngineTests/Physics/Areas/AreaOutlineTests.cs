using Engine.Physics.Areas.Models;
using Engine.Physics.Positions.Models;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;
using static EngineTests.RunTime.DrawingTestHelpers;

namespace EngineTests.Physics.Areas
{
	public sealed class AreaOutlineTests
	{
		private static SimpleArea CreateArea()
		{
			var result = new SimpleArea
			{
				Width = 30,
				Height = 40,
				Position = new Position { Coordinates = new Vector2(10, 20) },
			};

			return result;
		}

		[Fact]
		public void Draw_OutlinesTheArea_InItsColor()
		{
			var drawingService = new Mock<IDrawingService>();
			var outline = new AreaOutline
			{
				Area = CreateArea(),
				Color = Color.Red,
			};

			outline.Draw(CreateGameTime(16), CreateDrawContext(drawingService));

			VerifyOutlineDrawn(drawingService, new Rectangle(10, 20, 30, 40), Color.Red);
		}

		[Fact]
		public void DrawDebug_OutlinesTheArea_InItsColor()
		{
			var drawingService = new Mock<IDrawingService>();
			var outline = new AreaOutline
			{
				Area = CreateArea(),
				Color = Color.Red,
			};

			outline.DrawDebug(CreateGameTime(16), CreateDrawContext(drawingService));

			VerifyOutlineDrawn(drawingService, new Rectangle(10, 20, 30, 40), Color.Red);
		}

		[Fact]
		public void Draw_DrawsNothing_WhenTheAreaIsOutsideTheVisibleArea()
		{
			var drawingService = new Mock<IDrawingService>();
			var drawContext = CreateDrawContext(drawingService);
			drawContext.VisibleArea = new Rectangle(500, 500, 100, 100);
			var outline = new AreaOutline
			{
				Area = CreateArea(),
				Color = Color.Red,
			};

			outline.Draw(CreateGameTime(16), drawContext);
			outline.DrawDebug(CreateGameTime(16), drawContext);

			drawingService.VerifyNoOtherCalls();
		}

		[Fact]
		public void Draw_FollowsTheArea_WhenItMoves()
		{
			var drawingService = new Mock<IDrawingService>();
			var area = CreateArea();
			var outline = new AreaOutline
			{
				Area = area,
				Color = Color.Red,
			};

			area.Position.Coordinates = new Vector2(50, 60);
			outline.Draw(CreateGameTime(16), CreateDrawContext(drawingService));

			VerifyOutlineDrawn(drawingService, new Rectangle(50, 60, 30, 40), Color.Red);
		}

		[Fact]
		public void Color_IsWhite_ByDefault()
		{
			var outline = new AreaOutline
			{
				Area = CreateArea(),
			};

			Assert.Equal(Color.White, outline.Color);
		}
	}
}
