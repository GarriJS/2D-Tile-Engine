using Engine.Physics.Areas.Models;
using Engine.Physics.Positions.Models;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;
using static EngineTests.RunTime.DrawingTestHelpers;

namespace EngineTests.Physics.Areas
{
	public class OffsetAreaTests
	{
		private static OffsetArea CreateArea()
		{
			var result = new OffsetArea
			{
				Width = 30,
				Height = 40,
				Position = new Position { Coordinates = new Vector2(10, 20) },
				HorizontalOffset = 5,
				VerticalOffset = -5,
			};

			return result;
		}

		[Theory]
		[InlineData(30, 35, true)]
		[InlineData(15, 15, true)]
		[InlineData(44.9f, 54.9f, true)]
		[InlineData(45, 35, false)]
		[InlineData(30, 55, false)]
		[InlineData(14.9f, 35, false)]
		[InlineData(45.1f, 35, false)]
		[InlineData(30, 14.9f, false)]
		[InlineData(30, 55.1f, false)]
		public void Contains_IsShiftedByTheOffsets(float x, float y, bool expected)
		{
			var area = CreateArea();

			var result = area.Contains(new Vector2(x, y));

			Assert.Equal(expected, result);
		}

		[Fact]
		public void OffsetPosition_AddsTheOffsetsToThePosition()
		{
			var area = CreateArea();

			Assert.Equal(new Vector2(15, 15), area.OffsetPosition);
		}

		[Fact]
		public void Bounds_IsShiftedByTheOffsets()
		{
			var area = CreateArea();

			Assert.Equal(new Rectangle(15, 15, 30, 40), area.Bounds);
		}

		[Fact]
		public void ToModel_CopiesTheOffsets()
		{
			var area = CreateArea();

			var model = area.ToModel();

			Assert.Equal(5, model.HorizontalOffset);
			Assert.Equal(-5, model.VerticalOffset);
			Assert.Equal(30, model.Width);
			Assert.Equal(40, model.Height);
			Assert.Equal(10, model.Position.X);
		}

		[Fact]
		public void Draw_OutlinesTheShiftedArea()
		{
			var drawingService = new Mock<IDrawingService>();
			var area = CreateArea();
			area.OutlineColor = Color.Blue;

			area.Draw(CreateGameTime(16), CreateDrawContext(drawingService));

			VerifyOutlineDrawn(drawingService, new Rectangle(15, 15, 30, 40), Color.Blue);
		}

		[Fact]
		public void DrawDebug_OutlinesTheShiftedArea()
		{
			var drawingService = new Mock<IDrawingService>();
			var area = CreateArea();
			area.OutlineColor = Color.Blue;

			area.DrawDebug(CreateGameTime(16), CreateDrawContext(drawingService));

			VerifyOutlineDrawn(drawingService, new Rectangle(15, 15, 30, 40), Color.Blue);
		}

		[Fact]
		public void TopLeft_IsTheOffsetPosition()
		{
			var area = CreateArea();

			Assert.Equal(area.OffsetPosition, area.TopLeft);
		}
	}
}
