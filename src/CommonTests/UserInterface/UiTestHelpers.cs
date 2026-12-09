using Common.UserInterface;
using Common.UserInterface.Layout;
using Common.UserInterface.Nodes;
using Common.UserInterface.Services.Contracts;
using Microsoft.Xna.Framework;

namespace CommonTests.UserInterface
{
	/// <summary>
	/// Every character is 10 wide and every line 20 tall, so expected positions are easy to work out.
	/// </summary>
	internal sealed class FakeTextMeasurer : IUiTextMeasurer
	{
		public Vector2 Measure(string fontName, string text)
		{
			var lines = (text ?? string.Empty).Split('\n');

			return new Vector2(lines.Max(e => e.Length) * 10, lines.Length * 20);
		}
	}

	internal static class UiTestHelpers
	{
		public static UiScreen Screen(float width = 800, float height = 600, params UiNode[] panels)
		{
			var screen = new UiScreen();
			screen.Resize(width, height);

			foreach (var panel in panels)
				screen.Add(panel);

			screen.UpdateLayout(new FakeTextMeasurer());

			return screen;
		}

		public static void Layout(this UiScreen screen) => screen.UpdateLayout(new FakeTextMeasurer());

		public static UiPanelNode With(this UiPanelNode panel, params UiNode[] children)
		{
			foreach (var child in children)
				panel.Add(child);

			return panel;
		}

		/// <summary>
		/// A fixed size node which blocks the pointer.
		/// </summary>
		public static UiButtonNode Box(string id, float width, float height, UiEdges margin = default)
		{
			return new UiButtonNode { Id = id, Width = UiLength.Pixels(width), Height = UiLength.Pixels(height), Margin = margin };
		}
	}
}
