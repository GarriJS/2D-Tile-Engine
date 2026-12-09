using Common.UserInterface.Enums;
using Common.UserInterface;
using Common.UserInterface.Layout;
using Common.UserInterface.Nodes;
using Engine.DiskModels.Drawing;
using Microsoft.Xna.Framework;
using static CommonTests.UserInterface.UiTestHelpers;

namespace CommonTests.UserInterface
{
	public class UiInputTests
	{
		[Fact]
		public void EmptySpaceInAPanel_LetsThePointerThrough()
		{
			var button = Box("button", 20, 20);
			var panel = new UiPanelNode { Width = UiLength.Pixels(200), Height = UiLength.Pixels(200) }.With(button);
			var screen = Screen(panels: panel);

			Assert.True(screen.ClaimsPointer(new Vector2(10, 10)));
			Assert.False(screen.ClaimsPointer(new Vector2(100, 10)));
			Assert.False(screen.ClaimsPointer(new Vector2(10, 100)));
		}

		[Fact]
		public void PanelWithABackground_BlocksThePointer()
		{
			var panel = new UiPanelNode { Background = new SimpleImageModel(), Width = UiLength.Pixels(50), Height = UiLength.Pixels(50) };
			var screen = Screen(panels: panel);

			Assert.Same(panel, screen.HitTest(new Vector2(25, 25)));
			Assert.Null(screen.HitTest(new Vector2(60, 25)));
		}

		[Fact]
		public void HitTest_ChecksBothWidthAndHeight()
		{
			var button = Box("button", 20, 20);
			var screen = Screen(panels: new UiPanelNode { Padding = UiEdges.All(30) }.With(button));

			Assert.Same(button, screen.HitTest(new Vector2(40, 40)));
			Assert.Null(screen.HitTest(new Vector2(10, 40)));
			Assert.Null(screen.HitTest(new Vector2(40, 10)));
			Assert.Null(screen.HitTest(new Vector2(40, 60)));
		}

		[Fact]
		public void Modal_BlocksEverythingBeneathIt()
		{
			var under = Box("under", 50, 50);
			var screen = Screen(panels: under);
			var modal = Box("modal", 100, 100);
			modal.Visible = true;
			screen.ShowModal(new UiPanelNode { Anchor = UiAnchor.Center }.With(modal));
			screen.Layout();

			Assert.Null(screen.HitTest(new Vector2(10, 10)));
			Assert.True(screen.ClaimsPointer(new Vector2(10, 10)));
			Assert.Same(modal, screen.HitTest(new Vector2(400, 300)));

			screen.Remove(screen.Modals[0]);

			Assert.Same(under, screen.HitTest(new Vector2(10, 10)));
		}

		[Fact]
		public void Scroll_MovesContent_AndHidesWhatLeavesTheView()
		{
			var boxes = Enumerable.Range(0, 10).Select(i => (UiNode)Box($"{i}", 50, 20)).ToArray();
			var list = new UiPanelNode { Scrollable = true, MaxHeight = 60 }.With(boxes);
			var screen = Screen(panels: list);

			Assert.Equal(60, list.Bounds.Height);
			Assert.Equal(200, list.ContentHeight);
			Assert.Null(screen.HitTest(new Vector2(10, 70)));

			Assert.True(screen.Scroll(new Vector2(10, 10), 40));
			screen.Layout();

			Assert.Same(boxes[2], screen.HitTest(new Vector2(10, 10)));
			Assert.Equal(-40, boxes[0].Bounds.Y);

			screen.Scroll(new Vector2(10, 10), 1000);
			screen.Layout();

			Assert.Equal(140, list.ScrollOffset);
			Assert.False(screen.Scroll(new Vector2(10, 10), 1));
		}

		[Fact]
		public void Scroll_PassesToTheParent_WhenTheInnerPanelCannotMove()
		{
			var inner = new UiPanelNode { Scrollable = true, Height = UiLength.Pixels(40) }.With(Box("a", 50, 20));
			var outer = new UiPanelNode { Scrollable = true, Height = UiLength.Pixels(60) }.With(inner, Box("b", 50, 100));
			var screen = Screen(panels: outer);

			Assert.True(screen.Scroll(new Vector2(10, 10), 15));
			Assert.Equal(0, inner.ScrollOffset);
			Assert.Equal(15, outer.ScrollOffset);
		}

		[Fact]
		public void Click_HappensOnReleaseOverTheSameNode()
		{
			var button = Box("button", 20, 20);
			var clicks = 0;
			button.Clicked += _ => clicks++;
			var pointer = new UiPointer(Screen(panels: button));
			var inside = new Vector2(5, 5);
			var outside = new Vector2(500, 500);

			pointer.Update(inside, true, 16);
			Assert.Equal(0, clicks);
			pointer.Update(inside, false, 16);
			Assert.Equal(1, clicks);

			pointer.Update(inside, true, 16);
			pointer.Update(outside, false, 16);
			pointer.Update(outside, true, 16);
			pointer.Update(inside, false, 16);
			Assert.Equal(1, clicks);
		}

		[Fact]
		public void Click_OnAButtonsContent_ClicksTheButton_UnlessDisabled()
		{
			var button = new UiButtonNode().With(new UiTextNode { Text = "ok", Tooltip = "caption" });
			var clicks = 0;
			button.Clicked += _ => clicks++;
			var pointer = new UiPointer(Screen(panels: button));

			pointer.Update(new Vector2(5, 5), true, 16);
			pointer.Update(new Vector2(5, 5), false, 16);
			button.Enabled = false;
			pointer.Update(new Vector2(5, 5), true, 16);
			pointer.Update(new Vector2(5, 5), false, 16);

			Assert.Equal(1, clicks);
		}

		[Fact]
		public void Checkbox_TogglesWhenClicked()
		{
			var checkbox = new UiCheckboxNode();
			var changes = new List<bool>();
			checkbox.CheckedChanged += e => changes.Add(e.IsChecked);
			var pointer = new UiPointer(Screen(panels: checkbox));

			for (var i = 0; i < 2; i++)
			{
				pointer.Update(new Vector2(5, 5), true, 16);
				pointer.Update(new Vector2(5, 5), false, 16);
			}

			Assert.Equal([true, false], changes);
		}

		[Fact]
		public void Tooltip_AppearsAfterResting_AndStaysOnScreen()
		{
			var button = new UiButtonNode { Tooltip = "Save", Width = UiLength.Pixels(20), Height = UiLength.Pixels(20) };
			var screen = Screen(panels: button);
			var pointer = new UiPointer(screen);

			pointer.Update(new Vector2(5, 5), false, 16);
			pointer.Update(new Vector2(5, 5), false, 400);
			Assert.Null(pointer.Tooltip);
			pointer.Update(new Vector2(5, 5), false, 200);
			Assert.Equal("Save", pointer.Tooltip);
			pointer.Update(new Vector2(300, 300), false, 16);
			Assert.Null(pointer.Tooltip);

			Assert.Equal(new UiRect(26, 26, 100, 20), screen.PlaceTooltip(new Vector2(10, 10), new UiSize(100, 20)));
			Assert.Equal(new UiRect(674, 554, 100, 20), screen.PlaceTooltip(new Vector2(790, 590), new UiSize(100, 20)));
		}
	}
}
