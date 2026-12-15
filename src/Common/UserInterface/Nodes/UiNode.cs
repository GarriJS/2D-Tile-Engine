using Common.UserInterface.Enums;
using Common.UserInterface.Layout;
using Common.UserInterface.Services.Contracts;
using Engine.DiskModels.Drawing.Abstract;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace Common.UserInterface.Nodes
{
	/// <summary>
	/// The base of everything in the user interface. Layout assigns each node its <see cref="Bounds"/>,
	/// which drawing, hit testing and scrolling all share.
	/// </summary>
	public abstract class UiNode
	{
		/// <summary>
		/// The shared empty list of children.
		/// </summary>
		private static readonly IReadOnlyList<UiNode> NoChildren = [];

		private UiLength _width;
		private UiLength _height;
		private UiEdges _margin;
		private bool _visible = true;

		/// <summary>
		/// Gets or sets the id.
		/// </summary>
		public string Id { get; init; }

		/// <summary>
		/// The requested width. Changing it lays the screen out again.
		/// </summary>
		public UiLength Width { get => this._width; set => this.SetLayoutValue(ref this._width, value); }

		/// <summary>
		/// The requested height. Changing it lays the screen out again.
		/// </summary>
		public UiLength Height { get => this._height; set => this.SetLayoutValue(ref this._height, value); }

		/// <summary>
		/// The space kept around the node.
		/// </summary>
		public UiEdges Margin { get => this._margin; set => this.SetLayoutValue(ref this._margin, value); }

		/// <summary>
		/// A hidden node takes no space and receives no input.
		/// </summary>
		public bool Visible { get => this._visible; set => this.SetLayoutValue(ref this._visible, value); }

		/// <summary>
		/// Gets or sets the min width.
		/// </summary>
		public float? MinWidth { get; init; }

		/// <summary>
		/// Gets or sets the max width.
		/// </summary>
		public float? MaxWidth { get; init; }

		/// <summary>
		/// Gets or sets the min height.
		/// </summary>
		public float? MinHeight { get; init; }

		/// <summary>
		/// Gets or sets the max height.
		/// </summary>
		public float? MaxHeight { get; init; }

		/// <summary>
		/// Only used by the top level nodes of a screen.
		/// </summary>
		public UiAnchor Anchor { get; init; }

		/// <summary>
		/// Moves a top level node away from its anchor.
		/// </summary>
		public Vector2 Offset { get; init; }

		/// <summary>
		/// Gets or sets the enabled.
		/// </summary>
		public bool Enabled { get; set; } = true;

		/// <summary>
		/// Gets or sets the tooltip.
		/// </summary>
		public string Tooltip { get; init; }

		/// <summary>
		/// Gets or sets the background.
		/// </summary>
		public ImageBaseModel Background { get; init; }

		/// <summary>
		/// Gets or sets the parent.
		/// </summary>
		public UiNode Parent { get; internal set; }

		/// <summary>
		/// Gets the children of the node, which is none unless a subclass has some.
		/// </summary>
		public virtual IReadOnlyList<UiNode> Children => NoChildren;

		/// <summary>
		/// The size the node asked for, without its margin.
		/// </summary>
		public UiSize DesiredSize { get; private set; }

		/// <summary>
		/// The final screen rectangle, without the margin.
		/// </summary>
		public UiRect Bounds { get; private set; }

		/// <summary>
		/// Whether clicking the node does something.
		/// </summary>
		public virtual bool IsInteractive => this.ClickedHandlerCount > 0;

		/// <summary>
		/// Whether the pointer stops at this node. Nodes with nothing to show or do let it pass through.
		/// </summary>
		public virtual bool BlocksPointer => (this.Background is not null) || (this.Tooltip is not null) || this.IsInteractive;

		/// <summary>
		/// Gets the number of click handlers.
		/// </summary>
		private int ClickedHandlerCount => this._clicked?.GetInvocationList().Length ?? 0;

		private Action<UiNode> _clicked;

		/// <summary>
		/// Occurs when the node is clicked.
		/// </summary>
		public event Action<UiNode> Clicked
		{
			add => this._clicked += value;
			remove => this._clicked -= value;
		}

		/// <summary>
		/// Set by the screen on its top level nodes.
		/// </summary>
		internal UiScreen Screen { get; set; }

		/// <summary>
		/// Marks the screen holding this node as needing layout.
		/// </summary>
		public void Invalidate()
		{
			var root = this;

			while (root.Parent is not null)
				root = root.Parent;

			root.Screen?.Invalidate();
		}

		/// <summary>
		/// Clicks the node, unless it is disabled.
		/// </summary>
		public void Click()
		{
			if (false == this.Enabled)
				return;

			this.OnClick();
			this._clicked?.Invoke(this);
		}

		/// <summary>
		/// Works out the desired size, given the space on offer.
		/// </summary>
		public void Measure(UiSize available, IUiTextMeasurer textMeasurer)
		{
			// A maximum size limits what the children are offered, not just the node itself.
			var offered = new UiSize(
				Math.Min(Resolve(this.Width, available.Width) ?? available.Width, this.MaxWidth ?? float.PositiveInfinity),
				Math.Min(Resolve(this.Height, available.Height) ?? available.Height, this.MaxHeight ?? float.PositiveInfinity));
			var content = this.MeasureContent(offered, textMeasurer);
			this.DesiredSize = new UiSize(
				this.ClampWidth(Resolve(this.Width, available.Width) ?? content.Width),
				this.ClampHeight(Resolve(this.Height, available.Height) ?? content.Height));
		}

		/// <summary>
		/// Takes the final rectangle and positions the content inside it.
		/// </summary>
		public void Arrange(UiRect bounds)
		{
			this.Bounds = bounds;
			this.ArrangeContent();
		}

		/// <summary>
		/// Gets the topmost node under the point which blocks the pointer.
		/// </summary>
		public virtual UiNode HitTest(Vector2 point)
		{
			if (false == this.Visible)
				return null;

			// Later children are drawn over earlier ones, so they are tested first.
			for (var i = this.Children.Count - 1; i >= 0; i--)
			{
				var hit = this.Children[i].HitTest(point);

				if (hit is not null)
					return hit;
			}

			var containsPoint = this.Bounds.Contains(point);
			var result = ((true == this.BlocksPointer) && (true == containsPoint)) ? this : null;

			return result;
		}

		/// <summary>
		/// Finds this node or a descendant by id.
		/// </summary>
		public UiNode Find(string id)
		{
			if (this.Id == id)
				return this;

			foreach (var child in this.Children)
			{
				var found = child.Find(id);

				if (found is not null)
					return found;
			}

			return null;
		}

		/// <summary>
		/// Called when the node is clicked, before the click handlers.
		/// </summary>
		protected virtual void OnClick() { }

		/// <summary>
		/// Measures the content of the node, which is nothing unless a subclass has some.
		/// </summary>
		/// <param name="available">The size available to the node.</param>
		/// <param name="textMeasurer">The text measurer.</param>
		/// <returns>The size the content wants.</returns>
		protected virtual UiSize MeasureContent(UiSize available, IUiTextMeasurer textMeasurer) => default;

		/// <summary>
		/// Places the content of the node once its bounds are known.
		/// </summary>
		protected virtual void ArrangeContent() { }

		/// <summary>
		/// Limits a width to the minimum and maximum width of the node.
		/// </summary>
		/// <param name="width">The width.</param>
		/// <returns>The limited width.</returns>
		internal float ClampWidth(float width)
		{
			var result = Clamp(width, this.MinWidth, this.MaxWidth);

			return result;
		}

		/// <summary>
		/// Limits a height to the minimum and maximum height of the node.
		/// </summary>
		/// <param name="height">The height.</param>
		/// <returns>The limited height.</returns>
		internal float ClampHeight(float height)
		{
			var result = Clamp(height, this.MinHeight, this.MaxHeight);

			return result;
		}

		/// <summary>
		/// Changes a value which affects layout.
		/// </summary>
		protected void SetLayoutValue<T>(ref T field, T value)
		{
			if (true == EqualityComparer<T>.Default.Equals(field, value))
				return;

			field = value;
			this.Invalidate();
		}

		/// <summary>
		/// Resolves a length to pixels.
		/// </summary>
		/// <param name="length">The length.</param>
		/// <param name="available">The size available, used for percentages.</param>
		/// <returns>The size in pixels, or nothing when the length depends on the layout.</returns>
		private static float? Resolve(UiLength length, float available)
		{
			return length.Kind switch
			{
				UiLengthKind.Pixels => length.Value,
				UiLengthKind.Percent when float.IsFinite(available) => available * length.Value,
				_ => null
			};
		}

		/// <summary>
		/// Limits a value to an optional minimum and maximum, and never below zero.
		/// </summary>
		/// <param name="value">The value.</param>
		/// <param name="min">The minimum.</param>
		/// <param name="max">The maximum.</param>
		/// <returns>The limited value.</returns>
		private static float Clamp(float value, float? min, float? max)
		{
			if (max.HasValue)
				value = Math.Min(value, max.Value);

			if (min.HasValue)
				value = Math.Max(value, min.Value);

			var result = Math.Max(0, value);

			return result;
		}
	}
}
