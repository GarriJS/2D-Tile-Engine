using Engine.Physics.Models;
using Microsoft.Xna.Framework;
using Moq;
using Engine.RunTime.Services.Contracts;
using static EngineTests.RunTime.DrawingTestHelpers;

namespace EngineTests.Physics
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
		[InlineData(40, 60, true)]
		[InlineData(9.9f, 40, false)]
		[InlineData(40.1f, 40, false)]
		[InlineData(25, 19.9f, false)]
		[InlineData(25, 60.1f, false)]
		public void Contains_IncludesTheEdges_AndExcludesOutsidePoints(float x, float y, bool expected)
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
		public void ToRectangle_UsesThePositionAndSize()
		{
			var area = CreateArea();

			Assert.Equal(new Rectangle(10, 20, 30, 40), area.ToRectangle);
		}

		[Fact]
		public void ToVectorDimensions_ReturnsTheSize()
		{
			var area = CreateArea();

			Assert.Equal(new Vector2(30, 40), area.ToVectorDimensions);
		}

		[Fact]
		public void ToSubArea_ReturnsTheSize()
		{
			var area = CreateArea();

			var subArea = area.ToSubArea;

			Assert.Equal(30, subArea.Width);
			Assert.Equal(40, subArea.Height);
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
		public void Draw_OutlinesTheAreaAtTheOffset()
		{
			var drawingService = new Mock<IDrawingService>();
			var area = CreateArea();

			area.Draw(CreateGameTime(16), CreateDrawContext(drawingService), Color.Red, new Vector2(5, 5));

			VerifyOutlineDrawn(drawingService, new Rectangle(15, 25, 30, 40), Color.Red);
		}
	}
}
