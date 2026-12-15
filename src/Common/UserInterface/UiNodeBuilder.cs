using Common.UserInterface.Layout;
using Common.UserInterface.Models;
using Common.UserInterface.Nodes;
using Microsoft.Xna.Framework;
using System;

namespace Common.UserInterface
{
	/// <summary>
	/// Creates live nodes from their saved form.
	/// </summary>
	/// <param name="findClickHandler">Finds the function for a click event name.</param>
	public sealed class UiNodeBuilder(Func<string, Action<UiNode>> findClickHandler = null)
	{
		private readonly Func<string, Action<UiNode>> _findClickHandler = findClickHandler;

		/// <summary>
		/// Creates the node and its children from the model.
		/// </summary>
		public UiNode Build(UiNodeModel model)
		{
			ArgumentNullException.ThrowIfNull(model);

			UiNode node = model switch
			{
				ButtonNodeModel button => this.AddChildren(new UiButtonNode
				{
					Id = button.Id,
					MinWidth = button.MinWidth,
					MaxWidth = button.MaxWidth,
					MinHeight = button.MinHeight,
					MaxHeight = button.MaxHeight,
					Anchor = button.Anchor,
					Offset = new Vector2(button.OffsetX, button.OffsetY),
					Tooltip = button.Tooltip,
					Background = button.Background,
					Direction = button.Direction,
					Gap = button.Gap,
					Padding = button.Padding,
					Justify = button.Justify,
					Align = button.Align,
					Wrap = button.Wrap,
					Scrollable = button.Scrollable,
					ClickAnimation = button.ClickAnimation
				}, button),
				PanelNodeModel panel => this.AddChildren(new UiPanelNode
				{
					Id = panel.Id,
					MinWidth = panel.MinWidth,
					MaxWidth = panel.MaxWidth,
					MinHeight = panel.MinHeight,
					MaxHeight = panel.MaxHeight,
					Anchor = panel.Anchor,
					Offset = new Vector2(panel.OffsetX, panel.OffsetY),
					Tooltip = panel.Tooltip,
					Background = panel.Background,
					Direction = panel.Direction,
					Gap = panel.Gap,
					Padding = panel.Padding,
					Justify = panel.Justify,
					Align = panel.Align,
					Wrap = panel.Wrap,
					Scrollable = panel.Scrollable
				}, panel),
				TextNodeModel text => new UiTextNode
				{
					Id = text.Id,
					MinWidth = text.MinWidth,
					MaxWidth = text.MaxWidth,
					MinHeight = text.MinHeight,
					MaxHeight = text.MaxHeight,
					Anchor = text.Anchor,
					Offset = new Vector2(text.OffsetX, text.OffsetY),
					Tooltip = text.Tooltip,
					Background = text.Background,
					Text = text.Text,
					FontName = text.FontName,
					TextColor = text.TextColor
				},
				TextInputNodeModel input => new UiTextInputNode
				{
					Id = input.Id,
					MinWidth = input.MinWidth,
					MaxWidth = input.MaxWidth,
					MinHeight = input.MinHeight,
					MaxHeight = input.MaxHeight,
					Anchor = input.Anchor,
					Offset = new Vector2(input.OffsetX, input.OffsetY),
					Tooltip = input.Tooltip,
					Background = input.Background,
					Text = input.Text ?? string.Empty,
					MaxCharacters = input.MaxCharacters,
					FontName = input.FontName,
					TextColor = input.TextColor,
					ActiveBackground = input.ActiveBackground
				},
				CheckboxNodeModel checkbox => new UiCheckboxNode
				{
					Id = checkbox.Id,
					MinWidth = checkbox.MinWidth,
					MaxWidth = checkbox.MaxWidth,
					MinHeight = checkbox.MinHeight,
					MaxHeight = checkbox.MaxHeight,
					Anchor = checkbox.Anchor,
					Offset = new Vector2(checkbox.OffsetX, checkbox.OffsetY),
					Tooltip = checkbox.Tooltip,
					Background = checkbox.Background,
					IsChecked = checkbox.IsChecked,
					CheckedImage = checkbox.CheckedImage,
					UncheckedImage = checkbox.UncheckedImage
				},
				ImageNodeModel image => new UiImageNode
				{
					Id = image.Id,
					MinWidth = image.MinWidth,
					MaxWidth = image.MaxWidth,
					MinHeight = image.MinHeight,
					MaxHeight = image.MaxHeight,
					Anchor = image.Anchor,
					Offset = new Vector2(image.OffsetX, image.OffsetY),
					Tooltip = image.Tooltip,
					Background = image.Background,
					Image = image.Image
				},
				_ => throw new NotSupportedException($"No node exists for {model.GetType().Name}.")
			};

			node.Width = model.Width;
			node.Height = model.Height;
			node.Margin = model.Margin;
			node.Visible = model.Visible;
			node.Enabled = model.Enabled;

			if (false == string.IsNullOrEmpty(model.ClickEventName))
			{
				// A misspelled name fails here, rather than leaving a button which silently does nothing.
				var handler = this._findClickHandler?.Invoke(model.ClickEventName)
					?? throw new InvalidOperationException($"No click handler is registered for '{model.ClickEventName}'.");
				node.Clicked += handler;
			}

			return node;
		}

		/// <summary>
		/// Builds the children of a panel model and adds them to the panel.
		/// </summary>
		/// <param name="panel">The panel.</param>
		/// <param name="model">The panel model.</param>
		/// <returns>The panel.</returns>
		private UiPanelNode AddChildren(UiPanelNode panel, PanelNodeModel model)
		{
			foreach (var child in model.Children ?? [])
				panel.Add(this.Build(child));

			return panel;
		}
	}
}
