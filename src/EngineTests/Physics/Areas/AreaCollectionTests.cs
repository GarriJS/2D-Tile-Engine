using Engine.Physics.Areas.Models;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.Physics.Positions.Models;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;
using static EngineTests.RunTime.DrawingTestHelpers;

namespace EngineTests.Physics.Areas
{
	public class AreaCollectionTests
	{
		private static AreaCollection CreateCollection(params OffsetSubArea[] subAreas)
		{
			var result = new AreaCollection
			{
				Position = new Position { Coordinates = new Vector2(100, 100) },
				SubAreas = subAreas,
			};

			return result;
		}

		private static OffsetSubArea CreateSubArea(float horizontalOffset, float verticalOffset, float width, float height)
		{
			var result = new OffsetSubArea
			{
				HorizontalOffset = horizontalOffset,
				VerticalOffset = verticalOffset,
				Width = width,
				Height = height,
			};

			return result;
		}

		[Theory]
		[InlineData(105, 105, true)]
		[InlineData(160, 160, true)]
		[InlineData(130, 130, false)]
		[InlineData(99, 105, false)]
		public void Contains_ChecksEverySubArea(float x, float y, bool expected)
		{
			var collection = CreateCollection(CreateSubArea(0, 0, 10, 10), CreateSubArea(50, 50, 20, 20));

			var result = collection.Contains(new Vector2(x, y));

			Assert.Equal(expected, result);
		}

		[Fact]
		public void Contains_ReturnsFalse_WhenThereAreNoSubAreas()
		{
			var collection = CreateCollection();

			Assert.False(collection.Contains(new Vector2(100, 100)));
		}

		[Fact]
		public void Contains_FollowsThePosition_WhenItMoves()
		{
			var collection = CreateCollection(CreateSubArea(0, 0, 10, 10));

			collection.Position.Coordinates = new Vector2(0, 0);

			Assert.True(collection.Contains(new Vector2(5, 5)));
			Assert.False(collection.Contains(new Vector2(105, 105)));
		}

		[Fact]
		public void Size_FollowsTheSubAreas_WhenTheyChange()
		{
			var subArea = CreateSubArea(5, 10, 20, 30);
			var collection = CreateCollection(subArea, CreateSubArea(0, 0, 10, 10));

			subArea.Width = 40;
			subArea.VerticalOffset = 0;

			Assert.Equal((45f, 30f), (collection.Width, collection.Height));
		}

		[Fact]
		public void ToModel_CopiesTheSubAreas()
		{
			var collection = CreateCollection(CreateSubArea(1, 2, 3, 4), CreateSubArea(5, 6, 7, 8));

			var model = collection.ToModel();

			Assert.Equal(2, model.SubAreas!.Length);
			Assert.Equal((1, 2, 3, 4), (model.SubAreas[0].HorizontalOffset, model.SubAreas[0].VerticalOffset, model.SubAreas[0].Width, model.SubAreas[0].Height));
			Assert.Equal((5, 6, 7, 8), (model.SubAreas[1].HorizontalOffset, model.SubAreas[1].VerticalOffset, model.SubAreas[1].Width, model.SubAreas[1].Height));
			Assert.Equal(100, model.Position.X);
		}

		[Fact]
		public void Draw_OutlinesEachSubArea()
		{
			var drawingService = new Mock<IDrawingService>();
			var collection = CreateCollection(CreateSubArea(0, 0, 10, 10), CreateSubArea(50, 50, 20, 20));
			collection.OutlineColor = Color.Green;

			collection.Draw(CreateGameTime(16), CreateDrawContext(drawingService));

			drawingService.Verify(e => e.DrawRectangle(It.IsAny<Rectangle>(), Color.Green), Times.Exactly(8));
		}

		[Fact]
		public void Draw_OutlinesEachSubAreaAtItsOffset()
		{
			var drawingService = new Mock<IDrawingService>();
			var collection = CreateCollection(CreateSubArea(0, 0, 10, 10), CreateSubArea(50, 50, 20, 20));
			collection.OutlineColor = Color.Green;

			collection.Draw(CreateGameTime(16), CreateDrawContext(drawingService));

			drawingService.Verify(e => e.DrawRectangle(new Rectangle(100, 100, 10, 1), Color.Green), Times.Once);
			drawingService.Verify(e => e.DrawRectangle(new Rectangle(150, 150, 20, 1), Color.Green), Times.Once);
		}

		[Fact]
		public void DrawDebug_OutlinesEachSubAreaAtItsOffset()
		{
			var drawingService = new Mock<IDrawingService>();
			var collection = CreateCollection(CreateSubArea(0, 0, 10, 10), CreateSubArea(50, 50, 20, 20));
			collection.OutlineColor = Color.Green;

			collection.DrawDebug(CreateGameTime(16), CreateDrawContext(drawingService));

			drawingService.Verify(e => e.DrawRectangle(new Rectangle(100, 100, 10, 1), Color.Green), Times.Once);
			drawingService.Verify(e => e.DrawRectangle(new Rectangle(150, 150, 20, 1), Color.Green), Times.Once);
		}
	}
}
