using Engine.Controls.Typing.Models;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Moq;
using static EngineTests.Controls.Typing.TypingTestHelpers;
using static EngineTests.RunTime.DrawingTestHelpers;

namespace EngineTests.Controls.Typing
{
	public sealed class TextCursorTests
	{
		private readonly Mock<IDrawingService> _drawingService = new();

		private static TextCursor CreateCursor(bool blink, bool isVisible, double elapsed = 0)
		{
			var result = new TextCursor
			{
				Blink = blink,
				IsVisible = isVisible,
				ElapsedFrameDuration = elapsed,
				Color = Color.White,
				Position = At(0, 0),
				SubArea = new SubArea { Width = 2, Height = 12 },
			};

			return result;
		}

		private void Draw(TextCursor cursor, double elapsedMilliseconds, double totalMilliseconds = 0)
		{
			cursor.Draw(CreateGameTime(elapsedMilliseconds, totalMilliseconds), CreateDrawContext(this._drawingService), new Vector2(10, 20), Color.Red, new Vector2(1, 1));
		}

		private void VerifyDrawn(Times times)
		{
			this._drawingService.Verify(e => e.DrawRectangle(new Rectangle(11, 21, 2, 12), Color.Red), times);
		}

		[Fact]
		public void Draw_DrawsTheCursorAtTheCoordinatesAndOffset_WhenItDoesNotBlink()
		{
			var cursor = CreateCursor(blink: false, isVisible: true);

			this.Draw(cursor, 16);

			this.VerifyDrawn(Times.Once());
		}

		[Fact]
		public void Draw_ShowsAHiddenCursor_WhenItDoesNotBlink()
		{
			var cursor = CreateCursor(blink: false, isVisible: false);

			this.Draw(cursor, 16);

			Assert.True(cursor.IsVisible);
			this.VerifyDrawn(Times.Once());
		}

		[Fact]
		public void Draw_KeepsTheCursorVisible_UntilHalfASecondHasPassed()
		{
			var cursor = CreateCursor(blink: true, isVisible: true);

			this.Draw(cursor, 499);

			Assert.True(cursor.IsVisible);
			this.VerifyDrawn(Times.Once());
		}

		[Fact]
		public void Draw_HidesTheCursor_AfterHalfASecond_AndRestartsTheTimer()
		{
			var cursor = CreateCursor(blink: true, isVisible: true);

			this.Draw(cursor, 500);

			Assert.False(cursor.IsVisible);
			Assert.Equal(0, cursor.ElapsedFrameDuration);
			this.VerifyDrawn(Times.Never());
		}

		[Fact]
		public void Draw_ShowsTheCursorAgain_AfterAnotherHalfSecond()
		{
			var cursor = CreateCursor(blink: true, isVisible: false);

			this.Draw(cursor, 500);

			Assert.True(cursor.IsVisible);
			this.VerifyDrawn(Times.Once());
		}

		[Fact]
		public void Draw_AccumulatesTheElapsedTime_AcrossFrames()
		{
			var cursor = CreateCursor(blink: true, isVisible: true);

			this.Draw(cursor, 300, 300);
			this.Draw(cursor, 300, 600);

			Assert.False(cursor.IsVisible);
		}

		[Fact]
		public void Draw_CountsAFrameOnce_WhenTheCursorIsDrawnTwiceInIt()
		{
			var cursor = CreateCursor(blink: true, isVisible: true);

			this.Draw(cursor, 300, 300);
			this.Draw(cursor, 300, 300);

			Assert.True(cursor.IsVisible);
			Assert.Equal(300, cursor.ElapsedFrameDuration);
		}

		[Fact]
		public void Draw_CatchesUpTheTimeItWasNotDrawn()
		{
			var cursor = CreateCursor(blink: true, isVisible: true);

			this.Draw(cursor, 16, 100);
			this.Draw(cursor, 16, 700);

			Assert.False(cursor.IsVisible);
		}
	}
}
