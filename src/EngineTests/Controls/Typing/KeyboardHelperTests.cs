using Engine.Controls.Typing;
using Microsoft.Xna.Framework.Input;
using static EngineTests.Controls.Typing.TypingTestHelpers;

namespace EngineTests.Controls.Typing
{
	public class KeyboardHelperTests
	{
		[Theory]
		[InlineData(Keys.A, false, 'a')]
		[InlineData(Keys.A, true, 'A')]
		[InlineData(Keys.Z, false, 'z')]
		[InlineData(Keys.Z, true, 'Z')]
		[InlineData(Keys.D0, false, '0')]
		[InlineData(Keys.D5, false, '5')]
		[InlineData(Keys.NumPad7, false, '7')]
		[InlineData(Keys.NumPad7, true, '7')]
		[InlineData(Keys.D1, true, '!')]
		[InlineData(Keys.D2, true, '@')]
		[InlineData(Keys.D8, true, '*')]
		[InlineData(Keys.D9, true, '(')]
		[InlineData(Keys.D0, true, ')')]
		[InlineData(Keys.Space, false, ' ')]
		[InlineData(Keys.Tab, false, '\t')]
		[InlineData(Keys.OemComma, false, ',')]
		[InlineData(Keys.OemComma, true, '<')]
		[InlineData(Keys.OemPeriod, false, '.')]
		[InlineData(Keys.OemPeriod, true, '>')]
		[InlineData(Keys.OemMinus, false, '-')]
		[InlineData(Keys.OemMinus, true, '_')]
		[InlineData(Keys.OemPlus, false, '=')]
		[InlineData(Keys.OemPlus, true, '+')]
		[InlineData(Keys.OemQuestion, false, '/')]
		[InlineData(Keys.OemQuestion, true, '?')]
		[InlineData(Keys.OemQuotes, false, '\'')]
		[InlineData(Keys.OemQuotes, true, '"')]
		[InlineData(Keys.OemSemicolon, false, ';')]
		[InlineData(Keys.OemSemicolon, true, ':')]
		[InlineData(Keys.OemTilde, false, '`')]
		[InlineData(Keys.OemTilde, true, '~')]
		[InlineData(Keys.OemOpenBrackets, false, '[')]
		[InlineData(Keys.OemOpenBrackets, true, '{')]
		[InlineData(Keys.OemCloseBrackets, false, ']')]
		[InlineData(Keys.OemCloseBrackets, true, '}')]
		[InlineData(Keys.OemPipe, true, '|')]
		[InlineData(Keys.OemBackslash, false, '\\')]
		[InlineData(Keys.OemBackslash, true, '|')]
		[InlineData(Keys.Add, false, '+')]
		[InlineData(Keys.Subtract, false, '-')]
		[InlineData(Keys.Multiply, false, '*')]
		[InlineData(Keys.Divide, false, '/')]
		[InlineData(Keys.Decimal, false, '.')]
		public void ToChar_ReturnsTheTypedCharacter_ForTextKeys(Keys key, bool isShiftPressed, char expected)
		{
			var result = KeyboardHelper.ToChar(key, isShiftPressed);

			Assert.Equal(expected, result);
		}

		[Theory]
		[InlineData(Keys.Enter)]
		[InlineData(Keys.Back)]
		[InlineData(Keys.Delete)]
		[InlineData(Keys.Left)]
		[InlineData(Keys.LeftShift)]
		[InlineData(Keys.F1)]
		[InlineData(Keys.Escape)]
		public void ToChar_ReturnsNull_ForKeysThatTypeNothing(Keys key)
		{
			var result = KeyboardHelper.ToChar(key, isShiftPressed: false);

			Assert.Null(result);
		}

		[Fact]
		public void FormatForDrawString_ReplacesTabsWithFourSpaces()
		{
			var result = KeyboardHelper.FormatForDrawString("a\tb");

			Assert.Equal("a    b", result);
		}

		[Fact]
		public void ToString_SkipsKeysThatTypeNothing()
		{
			var result = KeyboardHelper.ToString([Keys.H, Keys.Enter, Keys.I, Keys.LeftShift], isShiftPressed: false);

			Assert.Equal("hi", result);
		}

		[Fact]
		public void GetAnchors_ReturnsTheCursorTwice_WhenThereIsNoAnchor()
		{
			var cursor = At(2, 3);

			var (start, end) = KeyboardHelper.GetAnchors(cursor, null);

			Assert.Equal((2, 3), (start.Line, start.Index));
			Assert.Equal((2, 3), (end.Line, end.Index));
		}

		[Theory]
		[InlineData(0, 4, 2, 3)]
		[InlineData(2, 1, 2, 3)]
		public void GetAnchors_PutsTheEarlierPositionFirst_WhenAnchorIsBeforeTheCursor(int anchorLine, int anchorIndex, int cursorLine, int cursorIndex)
		{
			var (start, end) = KeyboardHelper.GetAnchors(At(cursorLine, cursorIndex), At(anchorLine, anchorIndex));

			Assert.Equal((anchorLine, anchorIndex), (start.Line, start.Index));
			Assert.Equal((cursorLine, cursorIndex), (end.Line, end.Index));
		}

		[Theory]
		[InlineData(4, 0, 2, 3)]
		[InlineData(2, 9, 2, 3)]
		public void GetAnchors_PutsTheCursorFirst_WhenAnchorIsAfterTheCursor(int anchorLine, int anchorIndex, int cursorLine, int cursorIndex)
		{
			var (start, end) = KeyboardHelper.GetAnchors(At(cursorLine, cursorIndex), At(anchorLine, anchorIndex));

			Assert.Equal((cursorLine, cursorIndex), (start.Line, start.Index));
			Assert.Equal((anchorLine, anchorIndex), (end.Line, end.Index));
		}

		[Fact]
		public void KeyIsActive_ReturnsTrue_WhenTheKeyIsFresh()
		{
			var (fresh, pressed) = Tap(Keys.A);

			var result = KeyboardHelper.KeyIsActive(Keys.A, fresh, pressed);

			Assert.True(result);
		}

		[Fact]
		public void KeyIsActive_ReturnsFalse_WhenTheKeyWasJustHeldDown()
		{
			var (fresh, pressed) = Hold(KeyboardHelper.LongPressTime, Keys.A);

			var result = KeyboardHelper.KeyIsActive(Keys.A, fresh, pressed);

			Assert.False(result);
		}

		[Fact]
		public void KeyIsActive_ReturnsTrue_WhenTheKeyHasBeenHeldPastTheLongPressTime()
		{
			var (fresh, pressed) = Hold(KeyboardHelper.LongPressTime + 1, Keys.A);

			var result = KeyboardHelper.KeyIsActive(Keys.A, fresh, pressed);

			Assert.True(result);
		}

		[Fact]
		public void KeyIsActive_ReturnsFalse_BetweenRepeats()
		{
			var priorElapsed = KeyboardHelper.LongPressTime + KeyboardHelper.RepeatInterval + 10;
			var (fresh, pressed) = HoldBetween(priorElapsed, priorElapsed + 10, Keys.A);

			var result = KeyboardHelper.KeyIsActive(Keys.A, fresh, pressed);

			Assert.False(result);
		}

		[Fact]
		public void KeyIsActive_ReturnsTrue_OnTheFrameARepeatFallsDue()
		{
			var repeatTime = KeyboardHelper.LongPressTime + (2 * KeyboardHelper.RepeatInterval) + 1;
			var (fresh, pressed) = HoldBetween(repeatTime - 5, repeatTime, Keys.A);

			var result = KeyboardHelper.KeyIsActive(Keys.A, fresh, pressed);

			Assert.True(result);
		}

		[Theory]
		[InlineData(4)]
		[InlineData(16)]
		[InlineData(33)]
		public void KeyIsActive_RepeatsAtTheSameRate_AtAnyFrameRate(double frameMilliseconds)
		{
			var heldTime = 0d;
			var repeatCount = 0;

			while (heldTime + frameMilliseconds <= 1000)
			{
				var (fresh, pressed) = HoldBetween(heldTime, heldTime + frameMilliseconds, Keys.A);
				heldTime += frameMilliseconds;

				if (true == KeyboardHelper.KeyIsActive(Keys.A, fresh, pressed))
					repeatCount++;
			}

			var expected = 1 + (int)((heldTime - KeyboardHelper.LongPressTime) / KeyboardHelper.RepeatInterval);
			Assert.Equal(expected, repeatCount);
		}

		[Fact]
		public void KeyIsActive_ReturnsTrue_ForAShortHold_WhenTimeIsIgnored()
		{
			var (fresh, pressed) = Hold(10, Keys.A);

			var result = KeyboardHelper.KeyIsActive(Keys.A, fresh, pressed, ignoreTime: true);

			Assert.True(result);
		}

		[Fact]
		public void KeyIsActive_ReturnsFalse_ForADifferentKey()
		{
			var (fresh, pressed) = Tap(Keys.B);

			var result = KeyboardHelper.KeyIsActive(Keys.A, fresh, pressed, ignoreTime: true);

			Assert.False(result);
		}

		[Fact]
		public void KeyIsActive_ReturnsFalse_WhenThereAreNoKeyLists()
		{
			var result = KeyboardHelper.KeyIsActive(Keys.A, null!, null!);

			Assert.False(result);
		}

		[Fact]
		public void AnyKeyIsActive_ReturnsTrue_WhenOneOfTheKeysIsActive()
		{
			var (fresh, pressed) = Tap(Keys.RightShift);

			var result = KeyboardHelper.AnyKeyIsActive(KeyboardHelper.ShiftKeys, fresh, pressed);

			Assert.True(result);
		}

		[Fact]
		public void AnyKeyIsActive_ReturnsFalse_WhenNoneOfTheKeysIsActive()
		{
			var (fresh, pressed) = Tap(Keys.A);

			var result = KeyboardHelper.AnyKeyIsActive(KeyboardHelper.ShiftKeys, fresh, pressed);

			Assert.False(result);
		}

		[Theory]
		[InlineData(Keys.LeftShift, true)]
		[InlineData(Keys.RightShift, true)]
		[InlineData(Keys.A, false)]
		public void IsShiftPressed_ReflectsTheHeldKeys(Keys heldKey, bool expected)
		{
			var (_, pressed) = Hold(0, heldKey);

			var result = KeyboardHelper.IsShiftPressed(pressed);

			Assert.Equal(expected, result);
		}

		[Fact]
		public void GetTextFromKeys_ReturnsTheFreshlyPressedText()
		{
			var (fresh, pressed) = Tap(Keys.H, Keys.I);

			var result = KeyboardHelper.GetTextFromKeys(fresh, pressed);

			Assert.Equal("hi", result);
		}

		[Fact]
		public void GetTextFromKeys_Capitalizes_WhenShiftIsHeld()
		{
			var (fresh, pressed) = Tap(Keys.LeftShift, Keys.H);

			var result = KeyboardHelper.GetTextFromKeys(fresh, pressed);

			Assert.Equal("H", result);
		}

		[Fact]
		public void GetTextFromKeys_RepeatsAKey_HeldPastTheLongPressTime()
		{
			var (fresh, pressed) = Hold(KeyboardHelper.LongPressTime + 1, Keys.A);

			var result = KeyboardHelper.GetTextFromKeys(fresh, pressed);

			Assert.Equal("a", result);
		}

		[Fact]
		public void GetTextFromKeys_IgnoresAKeyThatWasJustHeldDown()
		{
			var (fresh, pressed) = Hold(10, Keys.A);

			var result = KeyboardHelper.GetTextFromKeys(fresh, pressed);

			Assert.Equal(string.Empty, result);
		}

		[Fact]
		public void GetTextFromKeys_ExpandsTabs()
		{
			var (fresh, pressed) = Tap(Keys.Tab);

			var result = KeyboardHelper.GetTextFromKeys(fresh, pressed);

			Assert.Equal("    ", result);
		}
	}
}
