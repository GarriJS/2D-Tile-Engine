using Engine.Controls.Typing;
using Engine.Controls.Typing.Models;
using Microsoft.Xna.Framework.Input;
using static EngineTests.Controls.Typing.TypingTestHelpers;

namespace EngineTests.Controls.Typing
{
	public sealed class TextEditorTests
	{
		[Fact]
		public void ModifyTextLines_TypesIntoAFirstLine_WhenThereAreNoLines()
		{
			var editor = CreateEditor();

			var result = editor.ModifyTextLines(CreateConstraints(), At(-1, 0), [], [], "ab");

			Assert.Equal(["ab"], GetTexts(editor));
			Assert.Equal((0, 2), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_KeepsTheHighlighting_WhenThereAreNoLines()
		{
			var editor = CreateEditor();
			var constraints = CreateConstraints();

			var result = editor.ModifyTextLines(constraints, At(0, 0), [], []);

			Assert.Equal(constraints.TextHighlightingState, result.TextHighlightingState);
		}

		[Fact]
		public void ModifyTextLines_LeavesTextAndCursorAlone_WhenNoKeysArePressed()
		{
			var editor = CreateEditor("abc");

			var result = editor.ModifyTextLines(CreateConstraints(), At(0, 2), [], []);

			Assert.Equal(["abc"], GetTexts(editor));
			Assert.Equal((0, 2), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_CarriesTheConstraintsIntoTheResult()
		{
			var editor = CreateEditor("abc");

			var result = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 10, maxLinesCount: 3), At(0, 0), [], []);

			Assert.Equal(10, result.MaxLineCharacterCount);
			Assert.Equal(3, result.MaxLinesCount);
		}

		[Fact]
		public void ModifyTextLines_InsertsTypedTextAtTheCursor()
		{
			var editor = CreateEditor("ac");

			var result = editor.ModifyTextLines(CreateConstraints(), At(0, 1), [], [], "b");

			Assert.Equal(["abc"], GetTexts(editor));
			Assert.Equal((0, 2), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_InsertsTheTypedTextAsGiven_WhateverTheKeyboardLayoutMadeOfIt()
		{
			var editor = CreateEditor(string.Empty);

			_ = editor.ModifyTextLines(CreateConstraints(), At(0, 0), [], [], "Q\u00e9!");

			Assert.Equal(["Q\u00e9!"], GetTexts(editor));
		}

		[Fact]
		public void ModifyTextLines_TypesATabAsSpaces()
		{
			var editor = CreateEditor("ab");

			_ = editor.ModifyTextLines(CreateConstraints(), At(0, 1), [], [], "\t");

			Assert.Equal(["a    b"], GetTexts(editor));
		}

		[Fact]
		public void ModifyTextLines_IgnoresHeldKeys_ThatTypeNothingOfTheirOwn()
		{
			var editor = CreateEditor("ab");
			var (fresh, pressed) = Tap(Keys.A);

			_ = editor.ModifyTextLines(CreateConstraints(), At(0, 1), fresh, pressed);

			Assert.Equal(["ab"], GetTexts(editor));
		}

		[Fact]
		public void ModifyTextLines_RemovesTheCharacterBeforeTheCursor_OnBackspace()
		{
			var editor = CreateEditor("abc");
			var (fresh, pressed) = Tap(Keys.Back);

			var result = editor.ModifyTextLines(CreateConstraints(), At(0, 2), fresh, pressed);

			Assert.Equal(["ac"], GetTexts(editor));
			Assert.Equal((0, 1), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_DoesNothing_OnBackspaceAtTheStartOfTheText()
		{
			var editor = CreateEditor("abc");
			var (fresh, pressed) = Tap(Keys.Back);

			var result = editor.ModifyTextLines(CreateConstraints(), At(0, 0), fresh, pressed);

			Assert.Equal(["abc"], GetTexts(editor));
			Assert.Equal((0, 0), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_JoinsWithThePreviousLine_OnBackspaceAtTheStartOfALine()
		{
			var editor = CreateEditor("ab", "cd");
			var (fresh, pressed) = Tap(Keys.Back);

			var result = editor.ModifyTextLines(CreateConstraints(), At(1, 0), fresh, pressed);

			Assert.Equal(["abcd"], GetTexts(editor));
			Assert.Equal((0, 2), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_RemovesAnEmptyLine_OnBackspaceAtItsStart()
		{
			var editor = CreateEditor("ab", string.Empty);
			var (fresh, pressed) = Tap(Keys.Back);

			var result = editor.ModifyTextLines(CreateConstraints(), At(1, 0), fresh, pressed);

			Assert.Equal(["ab"], GetTexts(editor));
			Assert.Equal((0, 2), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_RemovesTheCharacterAtTheCursor_OnDelete()
		{
			var editor = CreateEditor("abc");
			var (fresh, pressed) = Tap(Keys.Delete);

			var result = editor.ModifyTextLines(CreateConstraints(), At(0, 1), fresh, pressed);

			Assert.Equal(["ac"], GetTexts(editor));
			Assert.Equal((0, 1), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_JoinsTheNextLine_OnDeleteAtTheEndOfALine()
		{
			var editor = CreateEditor("ab", "cd");
			var (fresh, pressed) = Tap(Keys.Delete);

			var result = editor.ModifyTextLines(CreateConstraints(), At(0, 2), fresh, pressed);

			Assert.Equal(["abcd"], GetTexts(editor));
			Assert.Equal((0, 2), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_DoesNothing_OnDeleteAtTheEndOfTheText()
		{
			var editor = CreateEditor("ab");
			var (fresh, pressed) = Tap(Keys.Delete);

			_ = editor.ModifyTextLines(CreateConstraints(), At(0, 2), fresh, pressed);

			Assert.Equal(["ab"], GetTexts(editor));
		}

		[Fact]
		public void ModifyTextLines_KeepsTheSoftWrapOfTheNextLine_OnDeleteAtTheEndOfALine()
		{
			var editor = CreateEditor("ab", "cdef", "gh");
			editor.TextLines[1].IsManualBreak = false;
			var (fresh, pressed) = Tap(Keys.Delete);

			_ = editor.ModifyTextLines(CreateConstraints(), At(0, 2), fresh, pressed);

			Assert.Equal(["abcdef", "gh"], GetTexts(editor));
			Assert.Equal([false, true], GetBreaks(editor));
		}

		[Fact]
		public void ModifyTextLines_DeletesTheFirstCharacterOfTheNextLine_OnDeleteAtTheEndOfASoftWrappedLine()
		{
			var editor = CreateEditor("abcd", "ef", "gh");
			editor.TextLines[0].IsManualBreak = false;
			var (fresh, pressed) = Tap(Keys.Delete);

			var result = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 4), At(0, 4), fresh, pressed);

			Assert.Equal(["abcd", "f", "gh"], GetTexts(editor));
			Assert.Equal([false, true, true], GetBreaks(editor));
			Assert.Equal((0, 4), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_WrapsTheJoinedLine_OnDeleteThatJoinsLinesPastTheLineLimit()
		{
			var editor = CreateEditor("ab", "cdef");
			var (fresh, pressed) = Tap(Keys.Delete);

			_ = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 4), At(0, 2), fresh, pressed);

			Assert.Equal(["abcd", "ef"], GetTexts(editor));
			Assert.Equal([false, true], GetBreaks(editor));
		}

		[Fact]
		public void ModifyTextLines_KeepsTheBreakOfTheLastLine_OnDeletingASelectionAcrossLines()
		{
			var editor = CreateEditor("abcd", "ef", "gh");
			editor.TextLines[0].IsManualBreak = false;
			var (fresh, pressed) = Tap(Keys.Delete);

			var result = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 4, anchor: At(0, 2)), At(1, 1), fresh, pressed);

			Assert.Equal(["abf", "gh"], GetTexts(editor));
			Assert.Equal([true, true], GetBreaks(editor));
			Assert.Equal((0, 2), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_RepeatsBackspace_WhenHeldPastTheLongPressTime()
		{
			var editor = CreateEditor("abc");
			var (fresh, pressed) = Hold(KeyboardHelper.LONG_PRESS_TIME + 1, Keys.Back);

			_ = editor.ModifyTextLines(CreateConstraints(), At(0, 3), fresh, pressed);

			Assert.Equal(["ab"], GetTexts(editor));
		}

		[Fact]
		public void ModifyTextLines_SplitsTheLineAtTheCursor_OnEnter()
		{
			var editor = CreateEditor("abcd");
			var (fresh, pressed) = Tap(Keys.Enter);

			var result = editor.ModifyTextLines(CreateConstraints(), At(0, 2), fresh, pressed);

			Assert.Equal(["ab", "cd"], GetTexts(editor));
			Assert.Equal((1, 0), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
			Assert.All(editor.TextLines, e => Assert.True(e.IsManualBreak));
		}

		[Fact]
		public void ModifyTextLines_AddsAnEmptyLine_OnEnterAtTheEndOfALine()
		{
			var editor = CreateEditor("ab");
			var (fresh, pressed) = Tap(Keys.Enter);

			var result = editor.ModifyTextLines(CreateConstraints(), At(0, 2), fresh, pressed);

			Assert.Equal(["ab", string.Empty], GetTexts(editor));
			Assert.Equal((1, 0), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_IgnoresEnter_WhenTheMaximumLinesAreUsed()
		{
			var editor = CreateEditor("abcd");
			var (fresh, pressed) = Tap(Keys.Enter);

			var result = editor.ModifyTextLines(CreateConstraints(maxLinesCount: 1), At(0, 2), fresh, pressed);

			Assert.Equal(["abcd"], GetTexts(editor));
			Assert.Equal((0, 2), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_MovesLeftWithinALine()
		{
			var editor = CreateEditor("abc");
			var (fresh, pressed) = Tap(Keys.Left);

			var result = editor.ModifyTextLines(CreateConstraints(), At(0, 2), fresh, pressed);

			Assert.Equal((0, 1), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_MovesLeftToTheEndOfThePreviousLine_FromTheStartOfALine()
		{
			var editor = CreateEditor("abc", "de");
			var (fresh, pressed) = Tap(Keys.Left);

			var result = editor.ModifyTextLines(CreateConstraints(), At(1, 0), fresh, pressed);

			Assert.Equal((0, 3), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_StaysPut_WhenMovingLeftFromTheStartOfTheText()
		{
			var editor = CreateEditor("abc");
			var (fresh, pressed) = Tap(Keys.Left);

			var result = editor.ModifyTextLines(CreateConstraints(), At(0, 0), fresh, pressed);

			Assert.Equal((0, 0), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_MovesRightWithinALine()
		{
			var editor = CreateEditor("abc");
			var (fresh, pressed) = Tap(Keys.Right);

			var result = editor.ModifyTextLines(CreateConstraints(), At(0, 1), fresh, pressed);

			Assert.Equal((0, 2), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_MovesRightToTheStartOfTheNextLine_FromTheEndOfALine()
		{
			var editor = CreateEditor("abc", "de");
			var (fresh, pressed) = Tap(Keys.Right);

			var result = editor.ModifyTextLines(CreateConstraints(), At(0, 3), fresh, pressed);

			Assert.Equal((1, 0), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_StaysPut_WhenMovingRightFromTheEndOfTheText()
		{
			var editor = CreateEditor("abc");
			var (fresh, pressed) = Tap(Keys.Right);

			var result = editor.ModifyTextLines(CreateConstraints(), At(0, 3), fresh, pressed);

			Assert.Equal((0, 3), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_MovesUp_ClampingToTheShorterLine()
		{
			var editor = CreateEditor("ab", "cdefg");
			var (fresh, pressed) = Tap(Keys.Up);

			var result = editor.ModifyTextLines(CreateConstraints(), At(1, 4), fresh, pressed);

			Assert.Equal((0, 2), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_MovesDown_ClampingToTheShorterLine()
		{
			var editor = CreateEditor("abcde", "fg");
			var (fresh, pressed) = Tap(Keys.Down);

			var result = editor.ModifyTextLines(CreateConstraints(), At(0, 4), fresh, pressed);

			Assert.Equal((1, 2), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_StaysOnTheFirstLine_WhenMovingUpFromIt()
		{
			var editor = CreateEditor("abc", "de");
			var (fresh, pressed) = Tap(Keys.Up);

			var result = editor.ModifyTextLines(CreateConstraints(), At(0, 1), fresh, pressed);

			Assert.Equal((0, 1), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_StaysOnTheLastLine_WhenMovingDownFromIt()
		{
			var editor = CreateEditor("abc", "de");
			var (fresh, pressed) = Tap(Keys.Down);

			var result = editor.ModifyTextLines(CreateConstraints(), At(1, 1), fresh, pressed);

			Assert.Equal((1, 1), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_DoesNotMove_WhenOpposingArrowsAreBothPressed()
		{
			var editor = CreateEditor("abc");
			var (fresh, pressed) = Tap(Keys.Left, Keys.Right);

			var result = editor.ModifyTextLines(CreateConstraints(), At(0, 1), fresh, pressed);

			Assert.Equal((0, 1), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_StartsHighlighting_WhenMovingWithShiftHeld()
		{
			var editor = CreateEditor("abc");
			var (fresh, pressed) = Tap(Keys.LeftShift, Keys.Right);

			var result = editor.ModifyTextLines(CreateConstraints(), At(0, 1), fresh, pressed);

			Assert.True(result.TextHighlightingState.IsHighlighting);
			Assert.Equal((0, 1), (result.TextHighlightingState.TextAnchor!.Value.Line, result.TextHighlightingState.TextAnchor!.Value.Index));
			Assert.Equal((0, 2), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_KeepsTheExistingAnchor_WhenMovingWithShiftHeld()
		{
			var editor = CreateEditor("abcdef");
			var (fresh, pressed) = Tap(Keys.LeftShift, Keys.Right);

			var result = editor.ModifyTextLines(CreateConstraints(anchor: At(0, 0)), At(0, 3), fresh, pressed);

			Assert.Equal((0, 0), (result.TextHighlightingState.TextAnchor!.Value.Line, result.TextHighlightingState.TextAnchor!.Value.Index));
			Assert.Equal((0, 4), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_StopsHighlighting_WhenMovingWithoutShift()
		{
			var editor = CreateEditor("abcdef");
			var (fresh, pressed) = Tap(Keys.Right);

			var result = editor.ModifyTextLines(CreateConstraints(anchor: At(0, 0)), At(0, 3), fresh, pressed);

			Assert.False(result.TextHighlightingState.IsHighlighting);
		}

		[Fact]
		public void ModifyTextLines_ReportsOrderedAnchors_WhenHighlightingWithoutMoving()
		{
			var editor = CreateEditor("abcdef");

			var result = editor.ModifyTextLines(CreateConstraints(anchor: At(0, 5)), At(0, 2), [], []);

			Assert.Equal((0, 2), (result.StartAnchor.Line, result.StartAnchor.Index));
			Assert.Equal((0, 5), (result.EndAnchor.Line, result.EndAnchor.Index));
		}

		[Fact]
		public void ModifyTextLines_RemovesTheHighlightedText_OnBackspace()
		{
			var editor = CreateEditor("hello world");
			var (fresh, pressed) = Tap(Keys.Back);

			var result = editor.ModifyTextLines(CreateConstraints(anchor: At(0, 0)), At(0, 6), fresh, pressed);

			Assert.Equal(["world"], GetTexts(editor));
			Assert.Equal((0, 0), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
			Assert.False(result.TextHighlightingState.IsHighlighting);
		}

		[Fact]
		public void ModifyTextLines_RemovesTheHighlightedText_WhenTheAnchorIsAfterTheCursor()
		{
			var editor = CreateEditor("hello world");
			var (fresh, pressed) = Tap(Keys.Delete);

			var result = editor.ModifyTextLines(CreateConstraints(anchor: At(0, 6)), At(0, 0), fresh, pressed);

			Assert.Equal(["world"], GetTexts(editor));
			Assert.Equal((0, 0), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_RemovesHighlightedTextAcrossLines()
		{
			var editor = CreateEditor("abc", "def", "ghi");
			var (fresh, pressed) = Tap(Keys.Back);

			var result = editor.ModifyTextLines(CreateConstraints(anchor: At(0, 1)), At(2, 2), fresh, pressed);

			Assert.Equal(["ai"], GetTexts(editor));
			Assert.Equal((0, 1), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_ReplacesTheHighlightedText_WhenTyping()
		{
			var editor = CreateEditor("hello world");

			var result = editor.ModifyTextLines(CreateConstraints(anchor: At(0, 0)), At(0, 5), [], [], "x");

			Assert.Equal(["x world"], GetTexts(editor));
			Assert.Equal((0, 1), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
			Assert.False(result.TextHighlightingState.IsHighlighting);
		}

		[Fact]
		public void ModifyTextLines_RemovesTheHighlightedTextBeforeSplitting_OnEnter()
		{
			var editor = CreateEditor("abcdef");
			var (fresh, pressed) = Tap(Keys.Enter);

			var result = editor.ModifyTextLines(CreateConstraints(anchor: At(0, 1)), At(0, 3), fresh, pressed);

			Assert.Equal(["a", "def"], GetTexts(editor));
			Assert.Equal((1, 0), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_WrapsOverflowingTextOntoANewLine_WhenTheLineIsFull()
		{
			var editor = CreateEditor("abc");

			var result = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 3), At(0, 3), [], [], "d");

			Assert.Equal(["abc", "d"], GetTexts(editor));
			Assert.Equal((1, 1), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_PushesTheEndOfALineOntoTheNextLine_WhenTypingInAFullLine()
		{
			var editor = new TextEditor
			{
				TextLines =
				[
					new TextLine { IsManualBreak = false, Text = "abc" },
					new TextLine { IsManualBreak = true, Text = "de" },
				],
			};

			var result = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 3), At(0, 1), [], [], "x");

			Assert.Equal(["axb", "cde"], GetTexts(editor));
			Assert.Equal((0, 2), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_RejectsTypedText_WhenEveryAllowedLineIsFull()
		{
			var editor = CreateEditor("abc");

			var result = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 3, maxLinesCount: 1), At(0, 3), [], [], "d");

			Assert.Equal(["abc"], GetTexts(editor));
			Assert.Equal((0, 3), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_TypesOverTrailingWhitespace_WhenTheLineIsFull()
		{
			var editor = CreateEditor("ab ");

			var result = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 3), At(0, 2), [], [], "c");

			Assert.Equal(["abc"], GetTexts(editor));
			Assert.Equal((0, 3), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_TypesOverOnlyTheTrailingWhitespaceAfterTheCursor_WhenTheLineIsFull()
		{
			var editor = CreateEditor("ab  ");

			var result = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 4), At(0, 3), [], [], "c");

			Assert.Equal(["ab c"], GetTexts(editor));
			Assert.Equal((0, 4), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_WrapsOntoANewLine_WhenTypingAtTheEndOfAFullLineEndingInSpaces()
		{
			var editor = CreateEditor("ab  ");

			var result = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 4), At(0, 4), [], [], "c");

			Assert.Equal(["ab  ", "c"], GetTexts(editor));
			Assert.Equal((1, 1), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_KeepsTyping_AfterTypingAtTheEndOfAFullLineEndingInSpaces()
		{
			var editor = CreateEditor("ab  ");
			var constraints = CreateConstraints(maxLineCharacterCount: 4);
			var firstResult = editor.ModifyTextLines(constraints, At(0, 4), [], [], "c");

			var result = editor.ModifyTextLines(constraints, firstResult.TextCursorPosition, [], [], "d");

			Assert.Equal(["ab  ", "cd"], GetTexts(editor));
			Assert.Equal((1, 2), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_RejectsTypedText_AtTheEndOfAFullLineEndingInSpaces_WhenNoMoreLinesAreAllowed()
		{
			var editor = CreateEditor("ab  ");

			var result = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 4, maxLinesCount: 1), At(0, 4), [], [], "c");

			Assert.Equal(["ab  "], GetTexts(editor));
			Assert.Equal((0, 4), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_WrapsAnOverLongSoftBrokenLine_InsteadOfThrowing()
		{
			var editor = new TextEditor
			{
				TextLines =
				[
					new TextLine { IsManualBreak = false, Text = "abcdefg" },
					new TextLine { IsManualBreak = true, Text = "h" },
				],
			};

			_ = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 3), At(0, 0), [], []);

			Assert.Equal(["abc", "def", "gh"], GetTexts(editor));
			Assert.Equal([false, false, true], editor.TextLines.Select(e => e.IsManualBreak));
		}

		[Fact]
		public void ModifyTextLines_WrapsAnOverLongSoftBrokenLastLine()
		{
			var editor = new TextEditor
			{
				TextLines =
				[
					new TextLine { IsManualBreak = false, Text = "abcd" },
				],
			};

			_ = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 3), At(0, 0), [], []);

			Assert.Equal(["abc", "d"], GetTexts(editor));
		}

		[Fact]
		public void ModifyTextLines_MergesASoftBrokenLineWithTheNextOne_WhenTheyFit()
		{
			var editor = new TextEditor
			{
				TextLines =
				[
					new TextLine { IsManualBreak = false, Text = "ab" },
					new TextLine { IsManualBreak = true, Text = "c" },
				],
			};

			_ = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 5), At(0, 0), [], []);

			Assert.Equal(["abc"], GetTexts(editor));
			Assert.True(editor.TextLines[0].IsManualBreak);
		}

		[Fact]
		public void ModifyTextLines_PullsTextUpFromTheNextLine_WhenTheyDoNotFit()
		{
			var editor = new TextEditor
			{
				TextLines =
				[
					new TextLine { IsManualBreak = false, Text = "abcd" },
					new TextLine { IsManualBreak = true, Text = "ef" },
				],
			};

			_ = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 5), At(0, 0), [], []);

			Assert.Equal(["abcde", "f"], GetTexts(editor));
			Assert.False(editor.TextLines[0].IsManualBreak);
		}

		[Fact]
		public void ModifyTextLines_InsertsTypedText_WhenTheLineHasALimitButStillHasRoom()
		{
			var editor = CreateEditor("ab");

			var result = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 5), At(0, 1), [], [], "x");

			Assert.Equal(["axb"], GetTexts(editor));
			Assert.Equal((0, 2), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_WrapsOntoANewLine_WhenTheLineIsFullButMoreLinesAreAllowed()
		{
			var editor = CreateEditor("abc");

			var result = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 3, maxLinesCount: 2), At(0, 3), [], [], "d");

			Assert.Equal(["abc", "d"], GetTexts(editor));
			Assert.Equal((1, 1), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_PushesTextOntoALaterLineWithRoom_WhenEveryAllowedLineIsUsed()
		{
			var editor = new TextEditor
			{
				TextLines =
				[
					new TextLine { IsManualBreak = false, Text = "abc" },
					new TextLine { IsManualBreak = true, Text = "d" },
				],
			};

			var result = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 3, maxLinesCount: 2), At(0, 1), [], [], "x");

			Assert.Equal(["axb", "cd"], GetTexts(editor));
			Assert.Equal((0, 2), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_CarriesPushedTextOnAgain_WhenTheNextLineIsFullToo()
		{
			var editor = new TextEditor
			{
				TextLines =
				[
					new TextLine { IsManualBreak = false, Text = "abc" },
					new TextLine { IsManualBreak = false, Text = "def" },
					new TextLine { IsManualBreak = true, Text = "g" },
				],
			};

			var result = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 3), At(0, 1), [], [], "x");

			Assert.Equal(["axb", "cde", "fg"], GetTexts(editor));
			Assert.Equal((0, 2), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_RemovesTheManualBreakOnly_OnBackspace_WrappingWhatNoLongerFits()
		{
			var editor = CreateEditor("abc", "de");
			var (fresh, pressed) = Tap(Keys.Back);

			var result = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 3), At(1, 0), fresh, pressed);

			// The two paragraphs are now one, wrapped over two lines.
			Assert.Equal(["abc", "de"], GetTexts(editor));
			Assert.Equal([false, true], editor.TextLines.Select(e => e.IsManualBreak));
			Assert.Equal((0, 3), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_DeletesTheLastCharacterOfASoftWrappedLineAbove_OnBackspace()
		{
			var editor = new TextEditor
			{
				TextLines =
				[
					new TextLine { IsManualBreak = false, Text = "abc" },
					new TextLine { IsManualBreak = true, Text = "de" },
				],
			};
			var (fresh, pressed) = Tap(Keys.Back);

			var result = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 3), At(1, 0), fresh, pressed);

			Assert.Equal(["abd", "e"], GetTexts(editor));
			Assert.Equal([false, true], editor.TextLines.Select(e => e.IsManualBreak));
			Assert.Equal((0, 2), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_KeepsOverflowInItsParagraph_WhenTypingInAFullLineEndedByEnter()
		{
			var editor = CreateEditor("abc", "xy");

			var result = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 3), At(0, 1), [], [], "d");

			Assert.Equal(["adb", "c", "xy"], GetTexts(editor));
			Assert.Equal([false, true, true], editor.TextLines.Select(e => e.IsManualBreak));
			Assert.Equal((0, 2), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_SplitsTheLineOnEnter_AtTheLineLimit_UsingUpALaterEmptyLine()
		{
			var editor = CreateEditor("ab", "");
			var (fresh, pressed) = Tap(Keys.Enter);

			var result = editor.ModifyTextLines(CreateConstraints(maxLinesCount: 2), At(0, 1), fresh, pressed);

			Assert.Equal(["a", "b"], GetTexts(editor));
			Assert.Equal((1, 0), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_ShiftsLinesDownOnEnter_OnlyAsFarAsTheFirstEmptyLine()
		{
			var editor = CreateEditor("ab", "", "cd", "");
			var (fresh, pressed) = Tap(Keys.Enter);

			var result = editor.ModifyTextLines(CreateConstraints(maxLinesCount: 4), At(0, 1), fresh, pressed);

			Assert.Equal(["a", "b", "cd", ""], GetTexts(editor));
			Assert.Equal((1, 0), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_KeepsTheNewEmptyLine_OnEnterAtTheEndOfALine_AtTheLineLimit()
		{
			var editor = CreateEditor("ab", "", "cd");
			var (fresh, pressed) = Tap(Keys.Enter);

			var result = editor.ModifyTextLines(CreateConstraints(maxLinesCount: 3), At(0, 2), fresh, pressed);

			Assert.Equal(["ab", "", "cd"], GetTexts(editor));
			Assert.Equal((1, 0), (result.TextCursorPosition.Line, result.TextCursorPosition.Index));
		}

		[Fact]
		public void ModifyTextLines_NeverMergesManualBreaks()
		{
			var editor = CreateEditor("ab", "c");

			_ = editor.ModifyTextLines(CreateConstraints(maxLineCharacterCount: 5), At(0, 0), [], []);

			Assert.Equal(["ab", "c"], GetTexts(editor));
		}
	}
}
