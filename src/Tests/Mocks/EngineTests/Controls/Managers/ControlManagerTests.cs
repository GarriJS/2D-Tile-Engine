using Engine.Controls.Enums;
using Engine.Controls.Managers;
using Engine.Controls.Models;
using Microsoft.Xna.Framework.Input;

namespace EngineTests.Controls.Managers
{
	public sealed class ControlManagerTests
	{
		private const double FrameMilliseconds = 16;

		private static readonly ActionControl Jump = new()
		{
			ActionType = new()
			{
				Name = "jump",
			},
			ControlKeys = [Keys.Space, Keys.W],
			ControlMouseButtons = [],
		};

		private static readonly ActionControl Select = new()
		{
			ActionType = new()
			{
				Name = "select",
			},
			ControlKeys = null!,
			ControlMouseButtons = [MouseButton.LeftButton],
		};

		private static readonly ActionControl Pan = new()
		{
			ActionType = new()
			{
				Name = "pan",
			},
			ControlKeys = [],
			ControlMouseButtons = [MouseButton.MiddleButton],
		};

		private static readonly List<ActionControl> Actions = [Jump, Select, Pan];

		private static ControlState CreateEmptyState()
		{
			var result = new ControlState
			{
				MouseState = default,
				MousePosition = default,
				MouseVerticalScrollDelta = 0,
				TypedText = string.Empty,
				FreshPressedKeys = [],
				PressedKeys = [],
				FreshActionControls = [],
				ActiveActionControls = [],
			};

			return result;
		}

		private static MouseState CreateMouseState(int scrollWheelValue = 0, bool left = false, bool middle = false)
		{
			var leftButton = true == left ? ButtonState.Pressed : ButtonState.Released;
			var middleButton = true == middle ? ButtonState.Pressed : ButtonState.Released;
			var result = new MouseState(0, 0, scrollWheelValue, leftButton, middleButton, ButtonState.Released, ButtonState.Released, ButtonState.Released);

			return result;
		}

		/// <summary>
		/// Creates the control state of the next frame.
		/// </summary>
		private static ControlState NextFrame(ControlState priorState, Keys[] heldKeys, MouseState mouseState = default)
		{
			var result = ControlManager.CreateControlState(priorState, heldKeys, mouseState, Actions, FrameMilliseconds);

			return result;
		}

		[Fact]
		public void CreateControlState_TakesTheMousePositionFromTheMouseState()
		{
			var mouseState = new MouseState(12, 34, 0, ButtonState.Released, ButtonState.Released, ButtonState.Released, ButtonState.Released, ButtonState.Released);

			var result = NextFrame(CreateEmptyState(), [], mouseState);

			Assert.Equal(new Microsoft.Xna.Framework.Vector2(12, 34), result.MousePosition);
		}

		[Fact]
		public void FillControlState_RefillsTheBuffer_AndLeavesThePriorStateWhole()
		{
			var firstBuffer = new ControlStateBuffer();
			var secondBuffer = new ControlStateBuffer();
			var first = ControlManager.FillControlState(secondBuffer.State, firstBuffer, [Keys.A], default, Actions, FrameMilliseconds, "a");
			var second = ControlManager.FillControlState(first, secondBuffer, [Keys.A, Keys.B], default, Actions, FrameMilliseconds, "b");

			var third = ControlManager.FillControlState(second, firstBuffer, [Keys.B], default, Actions, FrameMilliseconds, "c");

			Assert.Same(first, third);
			Assert.Equal([Keys.A, Keys.B], second.PressedKeys.Select(e => e.Subject));
			Assert.Equal([Keys.B], second.FreshPressedKeys);
			Assert.Equal("b", second.TypedText);
			Assert.Equal([Keys.B], third.PressedKeys.Select(e => e.Subject));
			Assert.Empty(third.FreshPressedKeys);
			Assert.Equal(FrameMilliseconds, third.PressedKeys[0].ElapsedTime);
			Assert.Equal("c", third.TypedText);
		}

		[Fact]
		public void FillControlState_ClearsWhatTheBufferHeld_TwoFramesBefore()
		{
			var firstBuffer = new ControlStateBuffer();
			var secondBuffer = new ControlStateBuffer();
			var first = ControlManager.FillControlState(secondBuffer.State, firstBuffer, [Keys.A, Keys.Space], CreateMouseState(left: true), Actions, FrameMilliseconds, "a");
			var second = ControlManager.FillControlState(first, secondBuffer, [], default, Actions, FrameMilliseconds, string.Empty);

			var third = ControlManager.FillControlState(second, firstBuffer, [], default, Actions, FrameMilliseconds, string.Empty);

			Assert.Empty(third.PressedKeys);
			Assert.Empty(third.FreshPressedKeys);
			Assert.Empty(third.ActiveActionControls);
			Assert.Empty(third.FreshActionControls);
			Assert.Equal(string.Empty, third.TypedText);
		}

		[Fact]
		public void CreateControlState_CarriesTheTypedText()
		{
			var state = ControlManager.CreateControlState(CreateEmptyState(), [], default, Actions, FrameMilliseconds, "h\u00e9");

			Assert.Equal("h\u00e9", state.TypedText);
		}

		[Fact]
		public void CreateControlState_HasNoTypedText_WhenNothingWasTyped()
		{
			var state = NextFrame(CreateEmptyState(), []);

			Assert.Equal(string.Empty, state.TypedText);
		}

		[Fact]
		public void CreateControlState_MarksANewlyHeldKeyFresh_WithNoTimeHeld()
		{
			var state = NextFrame(CreateEmptyState(), [Keys.A]);

			Assert.Equal([Keys.A], state.FreshPressedKeys);
			Assert.Equal([(Keys.A, 0d)], state.PressedKeys.Select(e => (e.Subject, e.ElapsedTime)));
		}

		[Fact]
		public void CreateControlState_AddsTheFrameTime_ToAKeyStillHeld_WhichIsNoLongerFresh()
		{
			var first = NextFrame(CreateEmptyState(), [Keys.A]);

			var second = NextFrame(first, [Keys.A]);
			var third = NextFrame(second, [Keys.A]);

			Assert.Empty(third.FreshPressedKeys);
			Assert.Equal([(Keys.A, 32d, 16d)], third.PressedKeys.Select(e => (e.Subject, e.ElapsedTime, e.PriorElapsedTime)));
		}

		[Fact]
		public void CreateControlState_DropsAKeyThatWasReleased()
		{
			var first = NextFrame(CreateEmptyState(), [Keys.A, Keys.B]);

			var second = NextFrame(first, [Keys.B]);

			Assert.Equal([Keys.B], second.PressedKeys.Select(e => e.Subject));
			Assert.Empty(second.FreshPressedKeys);
		}

		[Fact]
		public void CreateControlState_ListsHeldKeys_OlderFirst_ThenFreshInTheOrderGiven()
		{
			var first = NextFrame(CreateEmptyState(), [Keys.C]);

			var second = NextFrame(first, [Keys.B, Keys.C, Keys.A]);

			Assert.Equal([Keys.B, Keys.A], second.FreshPressedKeys);
			Assert.Equal([Keys.C, Keys.B, Keys.A], second.PressedKeys.Select(e => e.Subject));
		}

		[Fact]
		public void CreateControlState_TriggersAnAction_FromAnyOfItsKeys()
		{
			var state = NextFrame(CreateEmptyState(), [Keys.W]);

			Assert.Equal([Jump], state.FreshActionControls);
			Assert.Equal([(Jump, 0d)], state.ActiveActionControls.Select(e => (e.Subject, e.ElapsedTime)));
		}

		[Fact]
		public void CreateControlState_KeepsAnActionActive_WhileAnyOfItsKeysIsHeld_EvenAfterSwitchingKeys()
		{
			var first = NextFrame(CreateEmptyState(), [Keys.Space]);

			var second = NextFrame(first, [Keys.Space, Keys.W]);
			var third = NextFrame(second, [Keys.W]);

			Assert.Empty(third.FreshActionControls);
			Assert.Equal([(Jump, 32d, 16d)], third.ActiveActionControls.Select(e => (e.Subject, e.ElapsedTime, e.PriorElapsedTime)));
		}

		[Fact]
		public void CreateControlState_EndsAnAction_WhenNothingThatTriggersItIsHeld()
		{
			var first = NextFrame(CreateEmptyState(), [Keys.Space]);

			var second = NextFrame(first, [Keys.A]);

			Assert.Empty(second.ActiveActionControls);
			Assert.Empty(second.FreshActionControls);
		}

		[Fact]
		public void CreateControlState_TriggersAnAction_FromAMouseButton_EvenWithNoKeys()
		{
			var state = NextFrame(CreateEmptyState(), [], CreateMouseState(left: true));

			Assert.Equal([Select], state.FreshActionControls);
		}

		[Fact]
		public void CreateControlState_TriggersAnAction_FromTheMiddleMouseButton()
		{
			var state = NextFrame(CreateEmptyState(), [], CreateMouseState(middle: true));

			Assert.Equal([Pan], state.FreshActionControls);
		}

		[Fact]
		public void CreateControlState_ListsActiveActions_OlderFirst_ThenFreshInConfigurationOrder()
		{
			var first = NextFrame(CreateEmptyState(), [], CreateMouseState(middle: true));

			var second = NextFrame(first, [Keys.Space], CreateMouseState(left: true, middle: true));

			Assert.Equal([Jump, Select], second.FreshActionControls);
			Assert.Equal([Pan, Jump, Select], second.ActiveActionControls.Select(e => e.Subject));
		}

		[Theory]
		[InlineData(0, 240, 2f)]
		[InlineData(240, 120, -1f)]
		[InlineData(60, 60, 0f)]
		public void CreateControlState_GivesTheScrollWheelChange_InNotches(int priorScroll, int scroll, float expectedNotches)
		{
			var first = NextFrame(CreateEmptyState(), [], CreateMouseState(scrollWheelValue: priorScroll));

			var second = NextFrame(first, [], CreateMouseState(scrollWheelValue: scroll));

			Assert.Equal(expectedNotches, second.MouseVerticalScrollDelta);
		}
	}
}
