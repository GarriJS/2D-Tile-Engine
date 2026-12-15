using Common.UserInterface.Enums;
using Common.UserInterface.Layout;
using Common.UserInterface.Nodes;
using Common.UserInterface.Services.Contracts;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Common.UserInterface
{
	/// <summary>
	/// The top of the user interface: anchored panels, with modals above them.
	/// </summary>
	public sealed class UiScreen
	{
		private readonly List<UiNode> _panels = [];
		private readonly List<UiNode> _modals = [];
		private bool _isDirty = true;

		/// <summary>
		/// The panels, in drawing order.
		/// </summary>
		public IReadOnlyList<UiNode> Panels => this._panels;

		/// <summary>
		/// The open modals. The last one is on top and is the only one receiving input.
		/// </summary>
		public IReadOnlyList<UiNode> Modals => this._modals;

		/// <summary>
		/// Gets or sets the size.
		/// </summary>
		public UiSize Size { get; private set; }

		/// <summary>
		/// Whether a modal is open.
		/// </summary>
		public bool HasModal => this._modals.Count > 0;

		/// <summary>
		/// Adds a panel.
		/// </summary>
		public void Add(UiNode panel) => this.AddTo(this._panels, panel);

		/// <summary>
		/// Opens a modal above everything else.
		/// </summary>
		public void ShowModal(UiNode modal) => this.AddTo(this._modals, modal);

		/// <summary>
		/// Removes a panel or a modal.
		/// </summary>
		public bool Remove(UiNode node)
		{
			if ((false == this._panels.Remove(node)) &&
				(false == this._modals.Remove(node)))
				return false;

			node.Screen = null;
			this.Invalidate();

			return true;
		}

		/// <summary>
		/// Finds a node by id, searching modals first.
		/// </summary>
		public UiNode Find(string id)
		{
			var result = this._modals.Concat(this._panels)
									 .Select(e => e.Find(id))
									 .FirstOrDefault(e => e is not null);

			return result;
		}

		/// <summary>
		/// Sets the screen size.
		/// </summary>
		public void Resize(float width, float height)
		{
			var size = new UiSize(width, height);

			if (size == this.Size)
				return;

			this.Size = size;
			this.Invalidate();
		}

		/// <summary>
		/// Marks the layout as out of date.
		/// </summary>
		public void Invalidate() => this._isDirty = true;

		/// <summary>
		/// Lays out the screen if anything has changed. Call this from the update loop.
		/// </summary>
		/// <returns>A value indicating whether layout ran.</returns>
		public bool UpdateLayout(IUiTextMeasurer textMeasurer)
		{
			if (false == this._isDirty)
				return false;

			this._isDirty = false;

			foreach (var node in this._panels.Concat(this._modals))
				if (true == node.Visible)
					this.Place(node, textMeasurer);

			return true;
		}

		/// <summary>
		/// Gets the node under the point, or null when the point is over nothing in the user interface.
		/// </summary>
		public UiNode HitTest(Vector2 point)
		{
			if (true == this.HasModal)
			{
				var modalHit = this._modals[^1].HitTest(point);

				return modalHit;
			}

			for (var i = this._panels.Count - 1; i >= 0; i--)
			{
				var hit = this._panels[i].HitTest(point);

				if (hit is not null)
					return hit;
			}

			return null;
		}

		/// <summary>
		/// Whether the user interface claims the pointer, so that the world below should ignore it.
		/// </summary>
		public bool ClaimsPointer(Vector2 point)
		{
			var result = this.HasModal || (this.HitTest(point) is not null);

			return result;
		}

		/// <summary>
		/// Scrolls the innermost panel under the point which can still move that way.
		/// </summary>
		/// <returns>A value indicating whether anything scrolled.</returns>
		public bool Scroll(Vector2 point, float amount)
		{
			for (var node = this.HitTest(point); node is not null; node = node.Parent)
				if ((node is UiPanelNode panel) &&
					(true == panel.CanScroll(amount)))
				{
					panel.ScrollBy(amount);

					return true;
				}

			return false;
		}

		/// <summary>
		/// Gets where to draw a tooltip: below and right of the pointer, moved as needed to stay on screen.
		/// </summary>
		public UiRect PlaceTooltip(Vector2 pointer, UiSize tooltipSize, float distance = 16)
		{
			var x = pointer.X + distance;
			var y = pointer.Y + distance;

			if (x + tooltipSize.Width > this.Size.Width)
				x = pointer.X - distance - tooltipSize.Width;

			if (y + tooltipSize.Height > this.Size.Height)
				y = pointer.Y - distance - tooltipSize.Height;

			var left = Math.Max(0, x);
			var top = Math.Max(0, y);
			var result = new UiRect(left, top, tooltipSize.Width, tooltipSize.Height);

			return result;
		}

		/// <summary>
		/// Adds a root node to a list, which a node can only be once.
		/// </summary>
		/// <param name="list">The list.</param>
		/// <param name="node">The node.</param>
		private void AddTo(List<UiNode> list, UiNode node)
		{
			ArgumentNullException.ThrowIfNull(node);

			if ((node.Parent is not null) || (node.Screen is not null))
				throw new InvalidOperationException($"The node '{node.Id}' is already in use.");

			node.Screen = this;
			list.Add(node);
			this.Invalidate();
		}

		/// <summary>
		/// Measures a root node and arranges it at its anchor.
		/// </summary>
		/// <param name="node">The node.</param>
		/// <param name="textMeasurer">The text measurer.</param>
		private void Place(UiNode node, IUiTextMeasurer textMeasurer)
		{
			var margin = node.Margin;
			var available = new UiSize(
				Math.Max(0, this.Size.Width - margin.Horizontal),
				Math.Max(0, this.Size.Height - margin.Vertical));
			node.Measure(available, textMeasurer);
			var width = UiLengthKind.Fill == node.Width.Kind ? node.ClampWidth(available.Width) : node.DesiredSize.Width;
			var height = UiLengthKind.Fill == node.Height.Kind ? node.ClampHeight(available.Height) : node.DesiredSize.Height;

			var x = node.Anchor switch
			{
				UiAnchor.Top or UiAnchor.Center or UiAnchor.Bottom => margin.Left + ((available.Width - width) / 2),
				UiAnchor.TopRight or UiAnchor.Right or UiAnchor.BottomRight => this.Size.Width - margin.Right - width,
				_ => margin.Left
			};
			var y = node.Anchor switch
			{
				UiAnchor.Left or UiAnchor.Center or UiAnchor.Right => margin.Top + ((available.Height - height) / 2),
				UiAnchor.BottomLeft or UiAnchor.Bottom or UiAnchor.BottomRight => this.Size.Height - margin.Bottom - height,
				_ => margin.Top
			};

			node.Arrange(new UiRect(x + node.Offset.X, y + node.Offset.Y, width, height));
		}
	}
}
