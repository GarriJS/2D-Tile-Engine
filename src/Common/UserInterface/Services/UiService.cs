using Common.Controls.Contexts;
using Common.Controls.Cursors.Services.Contracts;
using Common.Core.Constants;
using Common.UserInterface.Models;
using Common.UserInterface.Nodes;
using Common.UserInterface.Services.Contracts;
using Engine.Controls.Models;
using Engine.Controls.Services.Contracts;
using Engine.Core.Fonts.Services.Contracts;
using Engine.Core.Initialization.Services.Contracts;
using Engine.Graphics.Services.Contracts;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace Common.UserInterface.Services
{
	/// <summary>
	/// Owns the user interface screen, and runs and draws it.
	/// </summary>
	public sealed class UiService : IUiService
	{
		/// <summary>
		/// How far one notch of the scroll wheel moves a panel, in pixels.
		/// </summary>
		private const float ScrollNotchPixels = 40;

		private readonly IGraphicsDeviceService _graphicsDeviceService;
		private readonly IControlService _controlService;
		private readonly ICursorService _cursorService;
		private readonly IRuntimeOverlaidDrawService _runtimeOverlaidDrawService;
		private readonly UiTextMeasurer _textMeasurer;
		private readonly UiNodeBuilder _nodeBuilder;
		private readonly UiRenderer _renderer;

		/// <summary>
		/// Initializes the user interface service.
		/// </summary>
		/// <param name="graphicsDeviceService">The graphics device service.</param>
		/// <param name="controlService">The control service.</param>
		/// <param name="cursorService">The cursor service.</param>
		/// <param name="functionService">The function service.</param>
		/// <param name="graphicTextService">The graphic text service.</param>
		/// <param name="imageService">The image service.</param>
		/// <param name="fontService">The font service.</param>
		/// <param name="runtimeOverlaidDrawService">The runtime overlaid draw service.</param>
		public UiService(IGraphicsDeviceService graphicsDeviceService, IControlService controlService, ICursorService cursorService, IFunctionService functionService, IGraphicTextService graphicTextService, IImageService imageService, IFontService fontService, IRuntimeOverlaidDrawService runtimeOverlaidDrawService)
		{
			this._graphicsDeviceService = graphicsDeviceService;
			this._controlService = controlService;
			this._cursorService = cursorService;
			this._runtimeOverlaidDrawService = runtimeOverlaidDrawService;
			this._textMeasurer = new UiTextMeasurer(graphicTextService);
			this._nodeBuilder = new UiNodeBuilder(clickEventName => FindClickHandler(functionService, clickEventName));
			this.Screen = new UiScreen();
			this.Pointer = new UiPointer(this.Screen);
			this._renderer = new UiRenderer(this.Screen, this.Pointer, this._textMeasurer, imageService, fontService)
			{
				DrawLayer = RunTimeConstants.BaseUiDrawLayer
			};
		}

		/// <summary>
		/// Gets the screen.
		/// </summary>
		public UiScreen Screen { get; }

		/// <summary>
		/// Gets the pointer.
		/// </summary>
		public UiPointer Pointer { get; }

		/// <summary>
		/// Starts drawing the user interface.
		/// </summary>
		public void PostLoadInitialize()
		{
			this._runtimeOverlaidDrawService.AddDrawable(this._renderer);
		}

		/// <summary>
		/// Creates the node and its children from the model.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns>The node.</returns>
		public UiNode Build(UiNodeModel model)
		{
			var node = this._nodeBuilder.Build(model);

			foreach (var textInput in Descendants(node))
				if (textInput is UiTextInputNode input)
					input.Activated += this.Activate;

			return node;
		}

		/// <summary>
		/// Creates a panel from the model and adds it to the screen.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns>The panel.</returns>
		public UiNode AddPanel(PanelNodeModel model)
		{
			var panel = this.Build(model);
			this.Screen.Add(panel);

			return panel;
		}

		/// <summary>
		/// Creates a panel from the model and opens it as a modal.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <returns>The modal.</returns>
		public UiNode ShowModal(PanelNodeModel model)
		{
			var modal = this.Build(model);
			this.Screen.ShowModal(modal);

			return modal;
		}

		/// <summary>
		/// Removes the node with the id from the screen, or from its parent when it is not at the top.
		/// </summary>
		/// <param name="id">The node id.</param>
		/// <returns>A value indicating whether a node was removed.</returns>
		public bool Remove(string id)
		{
			var node = this.Screen.Find(id);

			if (node is null)
				return false;

			if (node.Parent is UiPanelNode parent)
			{
				var removedFromParent = parent.Remove(node);

				return removedFromParent;
			}

			var result = this.Screen.Remove(node);

			return result;
		}

		/// <summary>
		/// Determines whether the user interface claims the point, so that the world below should ignore it.
		/// </summary>
		/// <param name="point">The point.</param>
		/// <returns>A value indicating whether the user interface claims the point.</returns>
		public bool ClaimsPointer(Vector2 point)
		{
			var result = this.Screen.ClaimsPointer(point);

			return result;
		}

		/// <summary>
		/// Lays out the screen and processes the pointer. Call once a frame.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="controlState">The control state.</param>
		public void Update(GameTime gameTime, ControlState controlState)
		{
			if (controlState is null)
				return;

			var viewport = this._graphicsDeviceService.GraphicsDevice.Viewport;
			var position = controlState.MousePosition;
			this.Screen.Resize(viewport.Width, viewport.Height);
			this.Screen.UpdateLayout(this._textMeasurer);

			if (0 != controlState.MouseVerticalScrollDelta)
				this.Screen.Scroll(position, -Math.Sign(controlState.MouseVerticalScrollDelta) * ScrollNotchPixels);

			this.Pointer.Update(position, ButtonState.Pressed == controlState.MouseState.LeftButton, gameTime.ElapsedGameTime.TotalMilliseconds);
			this._renderer.PointerPosition = position;
		}

		/// <summary>
		/// Sends typing to the text input.
		/// </summary>
		/// <param name="textInput">The text input.</param>
		private void Activate(UiTextInputNode textInput)
		{
			if (true == textInput.IsActive)
				return;

			textInput.IsActive = true;
			this._controlService.SetControlContext(new UiTextInputControlContext(this._cursorService, this._controlService, textInput));
		}

		/// <summary>
		/// Finds the click handler registered under a name.
		/// </summary>
		/// <param name="functionService">The function service.</param>
		/// <param name="clickEventName">The click handler name.</param>
		/// <returns>The handler.</returns>
		/// <exception cref="InvalidOperationException">Thrown when no handler has the name, or it is not an Action&lt;UiNode&gt;.</exception>
		private static Action<UiNode> FindClickHandler(IFunctionService functionService, string clickEventName)
		{
			var result = functionService.GetFunction<Action<UiNode>>(clickEventName);

			return result;
		}

		/// <summary>
		/// Gets a node followed by all of its descendants.
		/// </summary>
		/// <param name="node">The node.</param>
		/// <returns>The node and its descendants.</returns>
		private static IEnumerable<UiNode> Descendants(UiNode node)
		{
			yield return node;

			foreach (var child in node.Children)
				foreach (var descendant in Descendants(child))
					yield return descendant;
		}
	}
}
