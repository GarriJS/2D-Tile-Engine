using Engine.Controls.Models;
using Microsoft.Xna.Framework.Input;

namespace EngineTests.Controls.Models
{
	public class ControlStateTests
	{
		private static ActionControlConfiguration CreateAction(string actionName)
		{
			var result = new ActionControlConfiguration
			{
				ActionName = actionName,
				ControlKeys = [],
				ControlMouseButtons = [],
			};

			return result;
		}

		private static ControlState CreateState(Keys[]? freshKeys = null, (Keys Key, double Elapsed)[]? pressedKeys = null, string[]? freshActions = null, (string Name, double Elapsed)[]? activeActions = null)
		{
			var pressed = (pressedKeys ?? []).Select(e => new ElapsedTimeExtender<Keys> { Subject = e.Key, ElapsedTime = e.Elapsed, PriorElapsedTime = 0 })
											 .ToList();
			var fresh = (freshActions ?? []).Select(e => CreateAction(e))
											.ToList();
			var active = (activeActions ?? []).Select(e => new ElapsedTimeExtender<ActionControlConfiguration> { Subject = CreateAction(e.Name), ElapsedTime = e.Elapsed, PriorElapsedTime = 0 })
											  .ToList();
			var result = new ControlState
			{
				MouseState = new MouseState(12, 34, 0, ButtonState.Released, ButtonState.Released, ButtonState.Released, ButtonState.Released, ButtonState.Released),
				MouseVerticalScrollDelta = 0,
				TypedText = string.Empty,
				FreshPressedKeys = [.. (freshKeys ?? [])],
				PressedKeys = pressed,
				FreshActionControls = fresh,
				ActiveActionControls = active,
			};

			return result;
		}

		[Fact]
		public void MousePosition_ReturnsTheMouseStatePosition()
		{
			var state = CreateState();

			Assert.Equal(new Microsoft.Xna.Framework.Vector2(12, 34), state.MousePosition);
		}

		[Fact]
		public void KeyIsFresh_ReturnsTrue_OnlyForFreshKeys()
		{
			var state = CreateState(freshKeys: [Keys.A]);

			Assert.True(state.KeyIsFresh(Keys.A));
			Assert.False(state.KeyIsFresh(Keys.B));
		}

		[Fact]
		public void KeyIsActive_ReturnsTrue_OnlyForPressedKeys()
		{
			var state = CreateState(pressedKeys: [(Keys.A, 0)]);

			Assert.True(state.KeyIsActive(Keys.A));
			Assert.False(state.KeyIsActive(Keys.B));
		}

		[Theory]
		[InlineData(99, false)]
		[InlineData(100, true)]
		[InlineData(101, true)]
		public void KeyIsActiveForGivenTime_RequiresTheKeyToHaveBeenHeldLongEnough(double elapsed, bool expected)
		{
			var state = CreateState(pressedKeys: [(Keys.A, elapsed)]);

			var result = state.KeyIsActiveForGivenTime(Keys.A, 100);

			Assert.Equal(expected, result);
		}

		[Fact]
		public void KeyIsActiveForGivenTime_ReturnsFalse_ForAKeyThatIsNotPressed()
		{
			var state = CreateState(pressedKeys: [(Keys.B, 500)]);

			Assert.False(state.KeyIsActiveForGivenTime(Keys.A, 100));
		}

		[Fact]
		public void ActionNameIsFresh_ReturnsTrue_OnlyForFreshActions()
		{
			var state = CreateState(freshActions: ["Jump"]);

			Assert.True(state.ActionNameIsFresh("Jump"));
			Assert.False(state.ActionNameIsFresh("Run"));
		}

		[Fact]
		public void ActionNameIsActive_ReturnsTrue_OnlyForActiveActions()
		{
			var state = CreateState(activeActions: [("Run", 0)]);

			Assert.True(state.ActionNameIsActive("Run"));
			Assert.False(state.ActionNameIsActive("Jump"));
		}

		[Theory]
		[InlineData(49, false)]
		[InlineData(50, true)]
		public void ActionNameIsActiveForGivenTime_RequiresTheActionToHaveBeenHeldLongEnough(double elapsed, bool expected)
		{
			var state = CreateState(activeActions: [("Run", elapsed)]);

			var result = state.ActionNameIsActiveForGivenTime("Run", 50);

			Assert.Equal(expected, result);
		}

		[Fact]
		public void Queries_ReturnFalse_WhenNothingIsHeld()
		{
			var state = CreateState();

			Assert.False(state.KeyIsFresh(Keys.A));
			Assert.False(state.KeyIsActive(Keys.A));
			Assert.False(state.KeyIsActiveForGivenTime(Keys.A, 0));
			Assert.False(state.ActionNameIsFresh("Jump"));
			Assert.False(state.ActionNameIsActive("Jump"));
			Assert.False(state.ActionNameIsActiveForGivenTime("Jump", 0));
		}
	}
}
