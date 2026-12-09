using Common.UserInterface.Enums;
using Common.UserInterface.Layout;
using Common.UserInterface.Nodes;
using static CommonTests.UserInterface.UiTestHelpers;

namespace CommonTests.UserInterface
{
	public class UiLayoutTests
	{
		[Fact]
		public void Column_StacksChildren_WithPaddingMarginAndGap()
		{
			var a = Box("a", 100, 30);
			var b = Box("b", 60, 40, new UiEdges(5, 7, 0, 0));
			var panel = new UiPanelNode { Padding = UiEdges.All(10), Gap = 4 }.With(a, b);

			Screen(panels: panel);

			Assert.Equal(new UiRect(0, 0, 120, 101), panel.Bounds);
			Assert.Equal(new UiRect(10, 10, 100, 30), a.Bounds);
			Assert.Equal(new UiRect(15, 51, 60, 40), b.Bounds);
		}

		[Theory]
		[InlineData(UiAlign.Start, 0)]
		[InlineData(UiAlign.Center, 15)]
		[InlineData(UiAlign.End, 30)]
		public void Row_AlignsShorterChildrenVertically(UiAlign align, float expectedY)
		{
			var tall = Box("tall", 10, 50);
			var small = Box("small", 10, 20);
			var row = new UiPanelNode { Direction = UiDirection.Row, Align = align }.With(tall, small);

			Screen(panels: row);

			Assert.Equal(expectedY, small.Bounds.Y);
		}

		[Theory]
		[InlineData(UiJustify.Start, 0, 20)]
		[InlineData(UiJustify.Center, 80, 100)]
		[InlineData(UiJustify.End, 160, 180)]
		[InlineData(UiJustify.SpaceBetween, 0, 180)]
		public void Row_JustifiesChildren(UiJustify justify, float firstX, float secondX)
		{
			var a = Box("a", 20, 10);
			var b = Box("b", 20, 10);
			var row = new UiPanelNode { Direction = UiDirection.Row, Justify = justify, Width = UiLength.Pixels(200) }.With(a, b);

			Screen(panels: row);

			Assert.Equal(firstX, a.Bounds.X);
			Assert.Equal(secondX, b.Bounds.X);
		}

		[Fact]
		public void Fill_SharesOnlyTheSpaceLeftByOtherChildren_ByWeight()
		{
			var fixedChild = Box("fixed", 100, 10);
			var one = new UiPanelNode { Width = UiLength.Fill(1) };
			var two = new UiPanelNode { Width = UiLength.Fill(2) };
			var row = new UiPanelNode { Direction = UiDirection.Row, Width = UiLength.Pixels(400) }.With(fixedChild, one, two);

			Screen(panels: row);

			Assert.Equal(100, one.Bounds.Width);
			Assert.Equal(200, two.Bounds.Width);
			Assert.Equal(200, two.Bounds.X);
		}

		[Fact]
		public void Percent_IsRelativeToTheParent()
		{
			var child = new UiPanelNode { Width = UiLength.Percent(0.5f), Height = UiLength.Percent(0.25f) };
			var panel = new UiPanelNode { Width = UiLength.Pixels(200), Height = UiLength.Pixels(400) }.With(child);

			Screen(panels: panel);

			Assert.Equal(new UiRect(0, 0, 100, 100), child.Bounds);
		}

		[Fact]
		public void Stretch_WidensContentSizedChildren()
		{
			var narrow = new UiTextNode { Text = "ab" };
			var wide = new UiTextNode { Text = "abcdef" };
			var column = new UiPanelNode { Align = UiAlign.Stretch }.With(narrow, wide);

			Screen(panels: column);

			Assert.Equal(60, narrow.Bounds.Width);
		}

		[Fact]
		public void Wrap_ContinuesOnANewLine_WithoutChangingTheTree()
		{
			var boxes = Enumerable.Range(0, 5).Select(i => (UiNode)Box($"{i}", 40, 10)).ToArray();
			var row = new UiPanelNode { Direction = UiDirection.Row, Wrap = true, Width = UiLength.Pixels(100) }.With(boxes);

			var screen = Screen(panels: row);

			Assert.Equal([0f, 0f, 10f, 10f, 20f], boxes.Select(e => e.Bounds.Y));
			Assert.Equal(30, row.Bounds.Height);
			Assert.Equal(5, row.Children.Count);

			row.Width = UiLength.Pixels(300);
			screen.Layout();

			Assert.All(boxes, e => Assert.Equal(0, e.Bounds.Y));
			Assert.Equal(10, row.Bounds.Height);
		}

		[Fact]
		public void Panels_NestToAnyDepth()
		{
			var leaf = Box("leaf", 10, 10);
			var inner = new UiPanelNode { Padding = UiEdges.All(1) }.With(leaf);
			var middle = new UiPanelNode { Padding = UiEdges.All(2), Direction = UiDirection.Row }.With(inner);
			var outer = new UiPanelNode { Padding = UiEdges.All(3) }.With(middle);

			var screen = Screen(panels: outer);

			Assert.Equal(new UiRect(6, 6, 10, 10), leaf.Bounds);
			Assert.Same(leaf, screen.Find("leaf"));
		}

		[Theory]
		[InlineData(UiAnchor.TopLeft, 5, 5)]
		[InlineData(UiAnchor.Top, 350, 5)]
		[InlineData(UiAnchor.TopRight, 695, 5)]
		[InlineData(UiAnchor.Center, 350, 275)]
		[InlineData(UiAnchor.BottomLeft, 5, 545)]
		[InlineData(UiAnchor.BottomRight, 695, 545)]
		public void Anchor_AttachesPanelsToTheScreen(UiAnchor anchor, float x, float y)
		{
			var panel = new UiPanelNode { Anchor = anchor, Margin = UiEdges.All(5), Width = UiLength.Pixels(100), Height = UiLength.Pixels(50) };

			Screen(panels: panel);

			Assert.Equal(new UiRect(x, y, 100, 50), panel.Bounds);
		}

		[Fact]
		public void Resize_MovesAnchoredAndFillingPanels()
		{
			var corner = new UiPanelNode { Anchor = UiAnchor.BottomRight, Width = UiLength.Pixels(100), Height = UiLength.Pixels(50) };
			var bar = new UiPanelNode { Width = UiLength.Fill(), Height = UiLength.Pixels(20) };
			var screen = Screen(800, 600, corner, bar);

			screen.Resize(1000, 700);
			screen.Layout();

			Assert.Equal(new UiRect(900, 650, 100, 50), corner.Bounds);
			Assert.Equal(1000, bar.Bounds.Width);
		}

		[Fact]
		public void Layout_RunsOnlyWhenSomethingChanges()
		{
			var text = new UiTextNode { Text = "ab" };
			var panel = new UiPanelNode().With(text);
			var screen = Screen(panels: panel);

			Assert.False(screen.UpdateLayout(new FakeTextMeasurer()));

			text.Text = "abcd";

			Assert.True(screen.UpdateLayout(new FakeTextMeasurer()));
			Assert.Equal(40, panel.Bounds.Width);
		}

		[Fact]
		public void HiddenNodes_TakeNoSpace()
		{
			var a = Box("a", 10, 10);
			var b = Box("b", 10, 10);
			var column = new UiPanelNode { Gap = 5 }.With(a, b);
			var screen = Screen(panels: column);

			a.Visible = false;
			screen.Layout();

			Assert.Equal(0, b.Bounds.Y);
			Assert.Equal(10, column.Bounds.Height);
		}

		[Theory]
		[InlineData(true)]
		[InlineData(false)]
		public void ScrollingList_GetsTheHeightItsSiblingsLeave(bool headerFirst)
		{
			var header = Box("header", 50, 40);
			var list = new UiPanelNode { Scrollable = true }.With([.. Enumerable.Range(0, 100).Select(i => Box($"{i}", 50, 20))]);
			var panel = new UiPanelNode { Anchor = UiAnchor.BottomLeft, Gap = 10, Margin = UiEdges.All(5) };
			panel.With(headerFirst ? [header, list] : [list, header]);

			Screen(800, 600, panel);

			Assert.Equal(590, panel.Bounds.Height);
			Assert.Equal(540, list.Bounds.Height);
		}

		[Fact]
		public void ScrollingList_RespectsItsParentsMaximumHeight()
		{
			var list = new UiPanelNode { Scrollable = true }.With([.. Enumerable.Range(0, 100).Select(i => Box($"{i}", 50, 20))]);
			var panel = new UiPanelNode { MaxHeight = 200, Padding = UiEdges.All(10) }.With(Box("header", 50, 40), list);

			Screen(800, 600, panel);

			Assert.Equal(200, panel.Bounds.Height);
			Assert.Equal(140, list.Bounds.Height);
		}
	}
}
