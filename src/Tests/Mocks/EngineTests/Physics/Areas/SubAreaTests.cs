using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;
using static EngineTests.RunTime.DrawingTestHelpers;

namespace EngineTests.Physics.Areas
{
	public sealed class SubAreaTests
	{
		[Fact]
		public void ToRectangle_PlacesTheSizeAtTheLocation()
		{
			var subArea = new SubArea { Width = 10, Height = 20 };

			var result = subArea.ToRectangle(new Vector2(3, 4));

			Assert.Equal(new Rectangle(3, 4, 10, 20), result);
		}

		[Theory]
		[InlineData(3, 4, true)]
		[InlineData(12, 23, true)]
		[InlineData(13, 4, false)]
		[InlineData(3, 24, false)]
		public void Contains_TestsTheCoordinate_AgainstTheSubAreaAtTheLocation(float x, float y, bool expected)
		{
			var subArea = new SubArea { Width = 10, Height = 20 };

			var result = subArea.Contains(new Vector2(3, 4), new Vector2(x, y));

			Assert.Equal(expected, result);
		}

		[Fact]
		public void Size_ReturnsTheSize()
		{
			var subArea = new SubArea { Width = 10, Height = 20 };

			Assert.Equal(new Vector2(10, 20), subArea.Size);
		}

		[Fact]
		public void ToModel_CopiesTheSize()
		{
			var subArea = new SubArea { Width = 10, Height = 20 };

			var model = subArea.ToModel();

			Assert.Equal((10f, 20f), (model.Width, model.Height));
		}

		[Fact]
		public void ToString_DescribesTheSize()
		{
			var subArea = new SubArea { Width = 10, Height = 20 };

			Assert.Equal("{Width:10 Height:20}", subArea.ToString());
		}

		[Fact]
		public void Draw_OutlinesTheSubAreaAtTheCoordinatesAndOffset()
		{
			var drawingService = new Mock<IDrawingService>();
			var subArea = new SubArea { Width = 10, Height = 20 };

			subArea.Draw(CreateGameTime(16), CreateDrawContext(drawingService), new Vector2(100, 200), Color.White, new Vector2(1, 2));

			VerifyOutlineDrawn(drawingService, new Rectangle(101, 202, 10, 20), Color.White);
		}

		[Fact]
		public void OffsetSubAreaToRectangle_ShiftsTheLocationByTheOffsets()
		{
			var subArea = new OffsetSubArea { Width = 10, Height = 20, HorizontalOffset = 5, VerticalOffset = -2 };

			var result = subArea.ToRectangle(new Vector2(3, 4));

			Assert.Equal(new Rectangle(8, 2, 10, 20), result);
		}

		[Theory]
		[InlineData(8, 2, true)]
		[InlineData(3, 4, false)]
		[InlineData(18, 2, false)]
		public void OffsetSubAreaContains_TestsTheCoordinate_AgainstTheShiftedSubArea(float x, float y, bool expected)
		{
			var subArea = new OffsetSubArea { Width = 10, Height = 20, HorizontalOffset = 5, VerticalOffset = -2 };

			var result = subArea.Contains(new Vector2(3, 4), new Vector2(x, y));

			Assert.Equal(expected, result);
		}

		[Fact]
		public void DrawDebug_OutlinesTheSubAreaAtTheCoordinatesAndOffset()
		{
			var drawingService = new Mock<IDrawingService>();
			var subArea = new SubArea { Width = 10, Height = 20 };

			subArea.DrawDebug(CreateGameTime(16), CreateDrawContext(drawingService), new Vector2(100, 200), Color.White, new Vector2(1, 2));

			VerifyOutlineDrawn(drawingService, new Rectangle(101, 202, 10, 20), Color.White);
		}

		[Fact]
		public void OffsetSubAreaDraw_OutlinesTheShiftedSubArea()
		{
			var drawingService = new Mock<IDrawingService>();
			var subArea = new OffsetSubArea { Width = 10, Height = 20, HorizontalOffset = 5, VerticalOffset = 7 };

			subArea.Draw(CreateGameTime(16), CreateDrawContext(drawingService), new Vector2(100, 200), Color.White, new Vector2(1, 2));

			VerifyOutlineDrawn(drawingService, new Rectangle(106, 209, 10, 20), Color.White);
		}

		[Fact]
		public void OffsetSubAreaToModel_CopiesTheOffsetsAndSize()
		{
			var subArea = new OffsetSubArea { Width = 10, Height = 20, HorizontalOffset = 5, VerticalOffset = 7 };

			var model = subArea.ToModel();

			Assert.Equal((10f, 20f, 5f, 7f), (model.Width, model.Height, model.HorizontalOffset, model.VerticalOffset));
		}

		[Fact]
		public void OffsetSubAreaToString_DescribesTheSizeAndOffsets()
		{
			var subArea = new OffsetSubArea { Width = 10, Height = 20, HorizontalOffset = 5, VerticalOffset = 7 };

			Assert.Equal("{Width:10 Height:20 HorizontalOffset:5 VerticalOffset:7}", subArea.ToString());
		}
	}
}
