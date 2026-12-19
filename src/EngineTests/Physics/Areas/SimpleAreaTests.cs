using Engine.Physics.Areas.Models;
using Engine.Physics.Positions.Models;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;
using static EngineTests.RunTime.DrawingTestHelpers;

namespace EngineTests.Physics.Areas
{
	public class SimpleAreaTests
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

		[Theory]
		[InlineData(25, 40, true)]
		[InlineData(10, 20, true)]
		[InlineData(39.9f, 59.9f, true)]
		[InlineData(40, 40, false)]
		[InlineData(25, 60, false)]
		[InlineData(9.9f, 40, false)]
		[InlineData(40.1f, 40, false)]
		[InlineData(25, 19.9f, false)]
		[InlineData(25, 60.1f, false)]
		public void Contains_IncludesTheLeftAndTopEdges_AndExcludesTheRightAndBottomEdges(float x, float y, bool expected)
		{
			var area = CreateArea();

			var result = area.Contains(new Vector2(x, y));

			Assert.Equal(expected, result);
		}

		[Fact]
		public void Contains_FollowsThePosition_WhenItMoves()
		{
			var area = CreateArea();

			area.Position.X = 100;

			Assert.False(area.Contains(new Vector2(25, 40)));
			Assert.True(area.Contains(new Vector2(105, 40)));
		}

		[Fact]
		public void Bounds_UsesThePositionAndSize()
		{
			var area = CreateArea();

			Assert.Equal(new Rectangle(10, 20, 30, 40), area.Bounds);
		}

		[Fact]
		public void Size_ReturnsTheSize()
		{
			var area = CreateArea();

			Assert.Equal(new Vector2(30, 40), area.Size);
		}

		[Fact]
		public void ToModel_CopiesTheSizeAndPosition()
		{
			var area = CreateArea();

			var model = area.ToModel();

			Assert.Equal(30, model.Width);
			Assert.Equal(40, model.Height);
			Assert.Equal(10, model.Position.X);
			Assert.Equal(20, model.Position.Y);
		}

		[Fact]
		public void Draw_OutlinesTheArea_InItsOutlineColor()
		{
			var drawingService = new Mock<IDrawingService>();
			var area = CreateArea();
			area.OutlineColor = Color.Red;

			area.Draw(CreateGameTime(16), CreateDrawContext(drawingService));

			VerifyOutlineDrawn(drawingService, new Rectangle(10, 20, 30, 40), Color.Red);
		}

		[Fact]
		public void DrawDebug_OutlinesTheArea_InItsOutlineColor()
		{
			var drawingService = new Mock<IDrawingService>();
			var area = CreateArea();
			area.OutlineColor = Color.Red;

			area.DrawDebug(CreateGameTime(16), CreateDrawContext(drawingService));

			VerifyOutlineDrawn(drawingService, new Rectangle(10, 20, 30, 40), Color.Red);
		}

		[Fact]
		public void OutlineColor_IsWhite_ByDefault()
		{
			var area = CreateArea();

			Assert.Equal(Color.White, area.OutlineColor);
		}

		[Fact]
		public void TopLeft_IsThePosition_WithoutCuttingToWholePixels()
		{
			var area = new SimpleArea { Width = 1, Height = 1, Position = new Position { Coordinates = new Vector2(1.5f, 2.5f) } };

			Assert.Equal(new Vector2(1.5f, 2.5f), area.TopLeft);
		}
	}
}
