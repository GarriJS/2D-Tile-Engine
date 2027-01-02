using Engine.Controls.Typing;
using EngineTests.Graphics;
using Microsoft.Xna.Framework.Input;
using static EngineTests.Controls.Typing.TypingTestHelpers;

namespace EngineTests.Controls.Typing
{
	public sealed class KeyboardHelperTests
	{
		[Fact]
		public void FormatForDrawString_ReplacesTabsWithFourSpaces()
		{
			var result = KeyboardHelper.FormatForDrawString("a\tb");

			Assert.Equal("a    b", result);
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
			var (fresh, pressed) = Hold(KeyboardHelper.LONG_PRESS_TIME, Keys.A);

			var result = KeyboardHelper.KeyIsActive(Keys.A, fresh, pressed);

			Assert.False(result);
		}

		[Fact]
		public void KeyIsActive_ReturnsTrue_WhenTheKeyHasBeenHeldPastTheLongPressTime()
		{
			var (fresh, pressed) = Hold(KeyboardHelper.LONG_PRESS_TIME + 1, Keys.A);

			var result = KeyboardHelper.KeyIsActive(Keys.A, fresh, pressed);

			Assert.True(result);
		}

		[Fact]
		public void KeyIsActive_ReturnsFalse_BetweenRepeats()
		{
			var priorElapsed = KeyboardHelper.LONG_PRESS_TIME + KeyboardHelper.REPEAT_INTERVAL + 10;
			var (fresh, pressed) = HoldBetween(priorElapsed, priorElapsed + 10, Keys.A);

			var result = KeyboardHelper.KeyIsActive(Keys.A, fresh, pressed);

			Assert.False(result);
		}

		[Fact]
		public void KeyIsActive_ReturnsTrue_OnTheFrameARepeatFallsDue()
		{
			var repeatTime = KeyboardHelper.LONG_PRESS_TIME + (2 * KeyboardHelper.REPEAT_INTERVAL) + 1;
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

			var expected = 1 + (int)((heldTime - KeyboardHelper.LONG_PRESS_TIME) / KeyboardHelper.REPEAT_INTERVAL);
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

			var result = KeyboardHelper.AnyKeyIsActive(KeyboardHelper.SHIFT_KEYS, fresh, pressed);

			Assert.True(result);
		}

		[Fact]
		public void KeyLists_CannotBeChanged_FromOutside()
		{
			var shiftKeys = KeyboardHelper.SHIFT_KEYS;
			var newLineKeys = KeyboardHelper.NEW_LINE_KEYS;

			Assert.IsNotType<Keys[]>(shiftKeys);
			Assert.IsNotType<Keys[]>(newLineKeys);
			Assert.False(shiftKeys is ICollection<Keys> { IsReadOnly: false });
			Assert.False(newLineKeys is ICollection<Keys> { IsReadOnly: false });
		}

		[Fact]
		public void AnyKeyIsActive_ReturnsFalse_WhenNoneOfTheKeysIsActive()
		{
			var (fresh, pressed) = Tap(Keys.A);

			var result = KeyboardHelper.AnyKeyIsActive(KeyboardHelper.SHIFT_KEYS, fresh, pressed);

			Assert.False(result);
		}

		[Theory]
		[InlineData('a', true)]
		[InlineData('A', true)]
		[InlineData(' ', true)]
		[InlineData('\u00e9', true)]
		[InlineData('\t', true)]
		[InlineData('\b', false)]
		[InlineData('\r', false)]
		[InlineData('\n', false)]
		[InlineData('\u001b', false)]
		[InlineData('\u007f', false)]
		public void IsTextCharacter_KeepsTextAndTabs_AndDropsOtherControlCharacters(char character, bool expected)
		{
			var result = KeyboardHelper.IsTextCharacter(character);

			Assert.Equal(expected, result);
		}

		[Fact]
		public void GetSupportedText_KeepsEverything_WhenTheFontHasEveryCharacter()
		{
			var font = TextTestHelpers.CreateFont();

			var result = KeyboardHelper.GetSupportedText("abc", font);

			Assert.Equal("abc", result);
		}

		[Fact]
		public void GetSupportedText_DropsTheCharactersTheFontLacks()
		{
			var font = TextTestHelpers.CreateFont();

			var result = KeyboardHelper.GetSupportedText("a\u00e9b\u20acC!c", font);

			Assert.Equal("abc", result);
		}

		[Fact]
		public void GetSupportedText_KeepsEverything_WhenThereIsNoFont()
		{
			var result = KeyboardHelper.GetSupportedText("a\u00e9", null);

			Assert.Equal("a\u00e9", result);
		}

		[Fact]
		public void GetSupportedText_ReturnsEmpty_ForNoText()
		{
			var font = TextTestHelpers.CreateFont();

			var result = KeyboardHelper.GetSupportedText(string.Empty, font);

			Assert.Equal(string.Empty, result);
		}
	}
}
