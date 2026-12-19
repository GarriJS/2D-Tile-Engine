using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;
using static EngineTests.RunTime.DrawingTestHelpers;

namespace EngineTests.Physics.Areas
{
	public class SubAreaTests
	{
		[Fact]
		public void ToRectangle_PlacesTheSizeAtTheLocation()
		{
			var subArea = new SubArea { Width = 10, Height = 20 };

			var result = subArea.ToRectangle(new Vector2(3, 4));

			Assert.Equal(new Rectangle(3, 4, 10, 20), result);
		}

		[Fact]
		public void ToRectangle_PlacesTheSizeAtTheOrigin_WhenThereIsNoLocation()
		{
			var subArea = new SubArea { Width = 10, Height = 20 };

			var result = subArea.ToRectangle(null);

			Assert.Equal(new Rectangle(0, 0, 10, 20), result);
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

		[Fact]
		public void OffsetSubAreaToRectangle_UsesTheOffsetsAlone_WhenThereIsNoLocation()
		{
			var subArea = new OffsetSubArea { Width = 10, Height = 20, HorizontalOffset = 5, VerticalOffset = 7 };

			var result = subArea.ToRectangle(null);

			Assert.Equal(new Rectangle(5, 7, 10, 20), result);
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

			Assert.Equal("{Width:10 Height:20HorizontalOffset:5VerticalOffset:7}", subArea.ToString());
		}
	}
}
