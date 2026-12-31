using Common.UserInterface.Models;
using Common.UserInterface.Nodes;
using Engine.Controls.Models;
using Microsoft.Xna.Framework.Input;

namespace CommonTests.UserInterface
{
	public class UiTextInputStateTests
	{
		private static void Press(UiTextInputState state, UiTextInputNode node, Keys key)
		{
			state.Apply(node, [key], [new ElapsedTimeExtender<Keys> { Subject = key, ElapsedTime = 0, PriorElapsedTime = 0 }]);
			state.Apply(node, [], []);
		}

		private static void Type(UiTextInputState state, UiTextInputNode node, string typedText)
		{
			state.Apply(node, [], [], typedText);
		}

		[Fact]
		public void Typing_AppendsAtTheCaret()
		{
			var node = new UiTextInputNode { FontName = "font", MaxCharacters = 10 };
			var state = new UiTextInputState();

			Type(state, node, "a");
			Type(state, node, "B");

			Assert.Equal("aB", node.Text);
			Assert.Equal(2, node.CaretIndex);
		}

		[Fact]
		public void Backspace_RemovesTheCharacterBeforeTheCaret()
		{
			var node = new UiTextInputNode { FontName = "font", MaxCharacters = 10, Text = "ab", CaretIndex = 2 };
			var state = new UiTextInputState();

			Press(state, node, Keys.Back);

			Assert.Equal("a", node.Text);
			Assert.Equal(1, node.CaretIndex);
		}

		[Fact]
		public void Typing_StopsAtTheCharacterLimit()
		{
			var node = new UiTextInputNode { FontName = "font", MaxCharacters = 2, Text = "ab", CaretIndex = 2 };
			var state = new UiTextInputState();

			Type(state, node, "c");

			Assert.Equal("ab", node.Text);
		}

		[Fact]
		public void Clicking_AsksForTheTypedText()
		{
			var node = new UiTextInputNode { FontName = "font" };
			UiTextInputNode? activated = null;
			node.Activated += e => activated = e;

			node.Click();

			Assert.Same(node, activated);
		}
	}
}
