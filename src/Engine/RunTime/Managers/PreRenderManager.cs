using Engine.RunTime.Constants;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Engine.RunTime.Managers
{
	/// <summary>
	/// Represents a prerender manager. It draws first each frame, then clears the screen for the world to be drawn on.
	/// </summary>
	/// <remarks>
	/// The screen is cleared here, after the pre-renders, because drawing to a render target and switching back can throw
	/// away what the screen held, so a clear before the pre-renders would not last.
	/// </remarks>
	/// <param name="game">The game.</param>
	/// <param name="drawContext">The draw context.</param>
	/// <param name="backgroundColor">The color the screen is cleared to.</param>
	public sealed class PreRenderManager(Game game, DrawContext drawContext, Color backgroundColor) : DrawableGameComponent(game), IPreRenderService
	{
		private readonly DrawContext _drawContext = drawContext;
		private readonly Color _backgroundColor = backgroundColor;

		/// <summary>
		/// The prerenders.
		/// </summary>
		private readonly List<IAmPreRenderable> _preRenders = [];

		/// <summary>
		/// The overlaid prerenders.
		/// </summary>
		private readonly List<IAmPreRenderable> _overlaidPrerenders = [];

		/// <summary>
		/// Gets the prerenders.
		/// </summary>
		public IReadOnlyList<IAmPreRenderable> PreRenders { get => this._preRenders; }

		/// <summary>
		/// Gets the overlaid prerenders.
		/// </summary>
		public IReadOnlyList<IAmPreRenderable> OverlaidPrerenders { get => this._overlaidPrerenders; }

		/// <summary>
		/// Initializes the prerender manager.
		/// </summary>
		public override void Initialize()
		{
			this.DrawOrder = ManagerOrderConstants.PreRenderManagerDrawOrder;
			base.Initialize();
		}

		/// <inheritdoc />
		/// <remarks>Does nothing if the prerender is already added, so a single removal always removes it.</remarks>
		public void AddPrerender(IAmPreRenderable prerender)
		{
			if (true == this._preRenders.Contains(prerender))
				return;

			this._preRenders.Add(prerender);
		}

		/// <inheritdoc />
		public void RemovePrerender(IAmPreRenderable prerender)
		{
			_ = this._preRenders.Remove(prerender);
		}

		/// <inheritdoc />
		/// <remarks>Does nothing if the overlaid prerender is already added, so a single removal always removes it.</remarks>
		public void AddOverlaidPrerender(IAmPreRenderable prerender)
		{
			if (true == this._overlaidPrerenders.Contains(prerender))
				return;

			this._overlaidPrerenders.Add(prerender);
		}

		/// <inheritdoc />
		public void RemoveOverlaidPrerender(IAmPreRenderable prerender)
		{
			_ = this._overlaidPrerenders.Remove(prerender);
		}

		/// <summary>
		/// Draws the prerenders, then clears the screen to the background color.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		public override void Draw(GameTime gameTime)
		{
			foreach (var subRender in this._preRenders)
				if (true == subRender.ShouldPreRender())
					subRender.PreRender(gameTime, this._drawContext);

			foreach (var subRender in this._overlaidPrerenders)
				if (true == subRender.ShouldPreRender())
					subRender.PreRender(gameTime, this._drawContext);

			this.GraphicsDevice.Clear(this._backgroundColor);
			base.Draw(gameTime);
		}
	}
}
