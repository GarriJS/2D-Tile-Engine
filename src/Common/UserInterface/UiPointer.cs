using Common.UserInterface.Nodes;
using Microsoft.Xna.Framework;

namespace Common.UserInterface
{
	/// <summary>
	/// Turns pointer movement and button state into hovering, clicking and tooltips.
	/// </summary>
	/// <param name="screen">The screen.</param>
	public sealed class UiPointer(UiScreen screen)
	{
		private readonly UiScreen _screen = screen;
		private bool _wasDown;
		private double _hoverMilliseconds;

		/// <summary>
		/// How long the pointer must rest on a node before its tooltip shows.
		/// </summary>
		public double TooltipDelayMilliseconds { get; init; } = 500;

		/// <summary>
		/// Gets or sets the hovered.
		/// </summary>
		public UiNode Hovered { get; private set; }

		/// <summary>
		/// The clickable node being held down.
		/// </summary>
		public UiNode Pressed { get; private set; }

		/// <summary>
		/// The tooltip to show now, if any.
		/// </summary>
		public string Tooltip { get; private set; }

		/// <summary>
		/// A click happens when the button is released over the node it was pressed on.
		/// </summary>
		public void Update(Vector2 position, bool isDown, double elapsedMilliseconds)
		{
			var hit = this._screen.HitTest(position);
			this._hoverMilliseconds = hit == this.Hovered ? this._hoverMilliseconds + elapsedMilliseconds : 0;
			this.Hovered = hit;
			this.Tooltip = (false == isDown) && (this._hoverMilliseconds >= this.TooltipDelayMilliseconds)
				? FindUpwards(hit, e => e.Tooltip is not null)?.Tooltip
				: null;
			var target = FindUpwards(hit, e => e.IsInteractive);

			if ((true == isDown) && (false == this._wasDown))
				this.Pressed = target;

			var clicked = (false == isDown) && (true == this._wasDown) && (target == this.Pressed) ? target : null;

			if (false == isDown)
				this.Pressed = null;

			this._wasDown = isDown;

			// Last, as the handler may change the screen.
			clicked?.Click();
		}

		/// <summary>
		/// Finds the first node, starting at the given one and moving up through its parents, that matches.
		/// </summary>
		/// <param name="node">The node to start at.</param>
		/// <param name="predicate">The condition.</param>
		/// <returns>The matching node, or nothing.</returns>
		private static UiNode FindUpwards(UiNode node, System.Func<UiNode, bool> predicate)
		{
			while ((node is not null) && (false == predicate(node)))
				node = node.Parent;

			return node;
		}
	}
}
