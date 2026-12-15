using Common.UserInterface.Enums;
using Common.UserInterface.Layout;
using Common.UserInterface.Services.Contracts;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Common.UserInterface.Nodes
{
	/// <summary>
	/// A container which stacks its children in a row or a column. It can wrap rows and scroll vertically.
	/// </summary>
	public class UiPanelNode : UiNode
	{
		/// <summary>
		/// The children in the order they were added.
		/// </summary>
		private readonly List<UiNode> _children = [];

		/// <inheritdoc />
		public override IReadOnlyList<UiNode> Children => this._children;

		/// <summary>
		/// Gets or sets the direction.
		/// </summary>
		public UiDirection Direction { get; init; }

		/// <summary>
		/// Gets or sets the gap.
		/// </summary>
		public float Gap { get; init; }

		/// <summary>
		/// Gets or sets the padding.
		/// </summary>
		public UiEdges Padding { get; init; }

		/// <summary>
		/// Gets or sets the justify.
		/// </summary>
		public UiJustify Justify { get; init; }

		/// <summary>
		/// Gets or sets the align.
		/// </summary>
		public UiAlign Align { get; init; }

		/// <summary>
		/// Rows only. Children which do not fit continue on a new line.
		/// </summary>
		public bool Wrap { get; init; }

		/// <summary>
		/// Gets or sets the scrollable.
		/// </summary>
		public bool Scrollable { get; init; }

		/// <summary>
		/// How far the content has been scrolled down.
		/// </summary>
		public float ScrollOffset { get; private set; }

		/// <summary>
		/// The height of everything inside the padding, including the part scrolled out of view.
		/// </summary>
		public float ContentHeight { get; private set; }

		/// <summary>
		/// The furthest the content can be scrolled.
		/// </summary>
		public float MaxScrollOffset => Math.Max(0, this.ContentHeight - this.Bounds.Deflate(this.Padding).Height);

		/// <inheritdoc />
		public override bool BlocksPointer => base.BlocksPointer || this.Scrollable;

		/// <summary>
		/// Gets a value indicating whether the children are laid out along the horizontal axis.
		/// </summary>
		private bool IsRow => UiDirection.Row == this.Direction;

		/// <summary>
		/// Adds a child. A node can only have one parent.
		/// </summary>
		public void Add(UiNode child)
		{
			ArgumentNullException.ThrowIfNull(child);

			if (child.Parent is not null)
				throw new InvalidOperationException($"The node '{child.Id}' already has a parent.");

			child.Parent = this;
			this._children.Add(child);
			this.Invalidate();
		}

		/// <summary>
		/// Removes a child.
		/// </summary>
		public bool Remove(UiNode child)
		{
			if (false == this._children.Remove(child))
				return false;

			child.Parent = null;
			this.Invalidate();

			return true;
		}

		/// <summary>
		/// Removes all children.
		/// </summary>
		public void Clear()
		{
			foreach (var child in this._children)
				child.Parent = null;

			this._children.Clear();
			this.Invalidate();
		}

		/// <summary>
		/// Whether scrolling by the amount would move the content. Positive amounts scroll down.
		/// </summary>
		public bool CanScroll(float amount)
		{
			if (false == this.Scrollable)
				return false;

			return amount > 0 ? this.ScrollOffset < this.MaxScrollOffset : (amount < 0) && (this.ScrollOffset > 0);
		}

		/// <summary>
		/// Scrolls the content, stopping at either end. Positive amounts scroll down.
		/// </summary>
		public void ScrollBy(float amount)
		{
			if (false == this.CanScroll(amount))
				return;

			this.ScrollOffset = Math.Clamp(this.ScrollOffset + amount, 0, this.MaxScrollOffset);
			this.Invalidate();
		}

		/// <inheritdoc />
		public override UiNode HitTest(Vector2 point)
		{
			// Content scrolled out of view cannot be reached.
			if ((true == this.Scrollable) &&
				(false == this.Bounds.Contains(point)))
				return null;

			var result = base.HitTest(point);

			return result;
		}

		/// <inheritdoc />
		protected override UiSize MeasureContent(UiSize available, IUiTextMeasurer textMeasurer)
		{
			var innerWidth = Math.Max(0, available.Width - this.Padding.Horizontal);
			var innerHeight = Math.Max(0, available.Height - this.Padding.Vertical);

			// In a column, scrolling children are measured last so they can take just the height which is left.
			var sharesHeight = (false == this.IsRow) && (false == this.Scrollable);
			var children = this.VisibleChildren()
							   .OrderBy(e => sharesHeight && IsScrollingPanel(e))
							   .ToList();
			var usedHeight = this.Gap * Math.Max(0, children.Count - 1);

			foreach (var child in children)
			{
				var offeredHeight = innerHeight;

				if ((true == sharesHeight) && (true == IsScrollingPanel(child)))
					offeredHeight -= usedHeight;

				var childAvailable = new UiSize(
					Math.Max(0, innerWidth - child.Margin.Horizontal),
					this.Scrollable ? float.PositiveInfinity : Math.Max(0, offeredHeight - child.Margin.Vertical));
				child.Measure(childAvailable, textMeasurer);
				usedHeight += child.DesiredSize.Height + child.Margin.Vertical;
			}

			var lines = this.SplitIntoLines(innerWidth);
			var mainSizes = lines.Select(this.LineMainSize).ToList();
			var crossSizes = lines.Select(this.LineCrossSize).ToList();
			var main = mainSizes.DefaultIfEmpty().Max();
			var cross = crossSizes.Sum() + (this.Gap * Math.Max(0, lines.Count - 1));
			var width = (this.IsRow ? main : cross) + this.Padding.Horizontal;
			var height = (this.IsRow ? cross : main) + this.Padding.Vertical;

			// A scrolling panel never asks for more height than it was offered.
			if (true == this.Scrollable)
				height = Math.Min(height, available.Height);

			var result = new UiSize(width, height);

			return result;
		}

		/// <inheritdoc />
		protected override void ArrangeContent()
		{
			var inner = this.Bounds.Deflate(this.Padding);
			var lines = this.SplitIntoLines(inner.Width);
			var wraps = this.IsRow && this.Wrap;

			if (true == this.IsRow)
				this.ContentHeight = lines.Sum(this.LineCrossSize) + (this.Gap * Math.Max(0, lines.Count - 1));
			else
				this.ContentHeight = lines.Select(this.LineMainSize).DefaultIfEmpty().Max();

			this.ScrollOffset = this.Scrollable ? Math.Clamp(this.ScrollOffset, 0, Math.Max(0, this.ContentHeight - inner.Height)) : 0;

			var crossStart = this.IsRow ? inner.Y - this.ScrollOffset : inner.X;

			foreach (var line in lines)
			{
				var lineCross = wraps ? this.LineCrossSize(line) : (this.IsRow ? inner.Height : inner.Width);
				this.ArrangeLine(line, inner, crossStart, lineCross);
				crossStart += lineCross + this.Gap;
			}
		}

		/// <summary>
		/// Places one line of children, sharing the main axis out between them according to the justification.
		/// </summary>
		/// <param name="line">The children on the line.</param>
		/// <param name="inner">The area inside the padding.</param>
		/// <param name="crossStart">The position of the line on the cross axis.</param>
		/// <param name="lineCross">The size of the line on the cross axis.</param>
		private void ArrangeLine(List<UiNode> line, UiRect inner, float crossStart, float lineCross)
		{
			var available = this.IsRow ? inner.Width : inner.Height;
			var sizes = line.Select(this.MainSize).ToArray();
			var gaps = this.Gap * Math.Max(0, line.Count - 1);
			var totalWeight = line.Where(this.FillsMainAxis).Sum(this.MainWeight);

			// Scrolling columns have no limit to share out, so filling children keep their content size.
			if ((totalWeight > 0) &&
				((true == this.IsRow) || (false == this.Scrollable)))
			{
				var taken = gaps;

				for (var i = 0; i < line.Count; i++)
					taken += this.MainMargin(line[i]) + (this.FillsMainAxis(line[i]) ? 0 : sizes[i]);

				var leftOver = Math.Max(0, available - taken);

				for (var i = 0; i < line.Count; i++)
					if (true == this.FillsMainAxis(line[i]))
					{
						var share = leftOver * (this.MainWeight(line[i]) / totalWeight);
						sizes[i] = this.IsRow ? line[i].ClampWidth(share) : line[i].ClampHeight(share);
					}
			}

			var used = gaps + sizes.Sum() + line.Sum(this.MainMargin);
			var free = Math.Max(0, available - used);
			var gap = this.Gap;
			var position = (this.IsRow ? inner.X : inner.Y - this.ScrollOffset) + this.Justify switch
			{
				UiJustify.Center => free / 2,
				UiJustify.End => free,
				_ => 0
			};

			if ((UiJustify.SpaceBetween == this.Justify) &&
				(line.Count > 1))
				gap += free / (line.Count - 1);

			for (var i = 0; i < line.Count; i++)
			{
				var child = line[i];
				var margin = child.Margin;
				var crossLength = this.IsRow ? child.Height : child.Width;
				var crossMargin = this.IsRow ? margin.Vertical : margin.Horizontal;
				var cross = this.IsRow ? child.DesiredSize.Height : child.DesiredSize.Width;

				if ((UiLengthKind.Fill == crossLength.Kind) ||
					((UiAlign.Stretch == this.Align) && (UiLengthKind.Content == crossLength.Kind)))
				{
					var stretched = Math.Max(0, lineCross - crossMargin);
					cross = this.IsRow ? child.ClampHeight(stretched) : child.ClampWidth(stretched);
				}

				var crossFree = lineCross - crossMargin - cross;
				var crossPosition = crossStart + (this.IsRow ? margin.Top : margin.Left) + this.Align switch
				{
					UiAlign.Center => crossFree / 2,
					UiAlign.End => crossFree,
					_ => 0
				};
				position += this.IsRow ? margin.Left : margin.Top;

				child.Arrange(this.IsRow
					? new UiRect(position, crossPosition, sizes[i], cross)
					: new UiRect(crossPosition, position, cross, sizes[i]));

				position += sizes[i] + (this.IsRow ? margin.Right : margin.Bottom) + gap;
			}
		}

		/// <summary>
		/// Determines if the node is a panel that scrolls.
		/// </summary>
		/// <param name="node">The node.</param>
		/// <returns>A value indicating whether the node is a scrolling panel.</returns>
		private static bool IsScrollingPanel(UiNode node) => node is UiPanelNode { Scrollable: true };

		/// <summary>
		/// Gets the children that are visible.
		/// </summary>
		/// <returns>The visible children.</returns>
		private IEnumerable<UiNode> VisibleChildren()
		{
			var result = this._children.Where(e => e.Visible);

			return result;
		}

		/// <summary>
		/// Splits the visible children into lines, wrapping only when the panel is a wrapping row.
		/// </summary>
		/// <param name="innerWidth">The width available inside the padding.</param>
		/// <returns>The lines of children.</returns>
		private List<List<UiNode>> SplitIntoLines(float innerWidth)
		{
			var lines = new List<List<UiNode>>();
			var line = new List<UiNode>();
			var lineWidth = 0f;

			foreach (var child in this.VisibleChildren())
			{
				var width = child.DesiredSize.Width + child.Margin.Horizontal;

				if ((true == this.IsRow) && (true == this.Wrap) &&
					(line.Count > 0) && (lineWidth + this.Gap + width > innerWidth))
				{
					lines.Add(line);
					line = [];
				}

				lineWidth = line.Count == 0 ? width : lineWidth + this.Gap + width;
				line.Add(child);
			}

			if (line.Count > 0)
				lines.Add(line);

			return lines;
		}

		/// <summary>
		/// Gets the desired size of the child along the main axis.
		/// </summary>
		/// <param name="child">The child.</param>
		/// <returns>The size.</returns>
		private float MainSize(UiNode child) => this.IsRow ? child.DesiredSize.Width : child.DesiredSize.Height;

		/// <summary>
		/// Gets the margin of the child along the main axis.
		/// </summary>
		/// <param name="child">The child.</param>
		/// <returns>The margin.</returns>
		private float MainMargin(UiNode child) => this.IsRow ? child.Margin.Horizontal : child.Margin.Vertical;

		/// <summary>
		/// Gets the fill weight of the child along the main axis.
		/// </summary>
		/// <param name="child">The child.</param>
		/// <returns>The weight.</returns>
		private float MainWeight(UiNode child) => this.IsRow ? child.Width.Value : child.Height.Value;

		/// <summary>
		/// Determines if the child fills the space left on the main axis.
		/// </summary>
		/// <param name="child">The child.</param>
		/// <returns>A value indicating whether the child fills the main axis.</returns>
		private bool FillsMainAxis(UiNode child) => UiLengthKind.Fill == (this.IsRow ? child.Width : child.Height).Kind;

		/// <summary>
		/// Gets the size of a line along the main axis, including margins and gaps.
		/// </summary>
		/// <param name="line">The children on the line.</param>
		/// <returns>The size.</returns>
		private float LineMainSize(List<UiNode> line)
		{
			var maxGapCount = Math.Max(0, line.Count - 1);
			var result = line.Sum(e => this.MainSize(e) + this.MainMargin(e)) + (this.Gap * maxGapCount);

			return result;
		}

		/// <summary>
		/// Gets the size of a line along the cross axis, which is that of its largest child.
		/// </summary>
		/// <param name="line">The children on the line.</param>
		/// <returns>The size.</returns>
		private float LineCrossSize(List<UiNode> line)
		{
			var result = line.Max(e => this.IsRow
				? e.DesiredSize.Height + e.Margin.Vertical
				: e.DesiredSize.Width + e.Margin.Horizontal);

			return result;
		}
	}
}
