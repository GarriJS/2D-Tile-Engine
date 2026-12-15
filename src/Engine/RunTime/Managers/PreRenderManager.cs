using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Engine.RunTime.Managers
{
	/// <summary>
	/// Represents a prerender manager.
	/// </summary>
	/// <param name="game">The game.</param>
	/// <param name="drawContext">The draw context.</param>
	public sealed class PreRenderManager(Game game, DrawContext drawContext) : DrawableGameComponent(game), IPreRenderService
	{
		private readonly DrawContext _drawContext = drawContext;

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
		public IReadOnlyList<IAmPreRenderable> PreRenders => this._preRenders;

		/// <summary>
		/// Gets the overlaid prerenders.
		/// </summary>
		public IReadOnlyList<IAmPreRenderable> OverlaidPrerenders => this._overlaidPrerenders;

		/// <summary>
		/// Initializes the prerender manager.
		/// </summary>
		public override void Initialize()
		{
			this.DrawOrder = int.MinValue;
			base.Initialize();
		}

		/// <summary>
		/// Adds the prerender, unless it is already added, so a single removal always removes it.
		/// </summary>
		/// <param name="prerender">The prerender.</param>
		public void AddPrerender(IAmPreRenderable prerender)
		{
			if (true == this._preRenders.Contains(prerender))
				return;

			this._preRenders.Add(prerender);
		}

		/// <summary>
		/// Removes the prerender.
		/// </summary>
		/// <param name="prerender">The prerender.</param>
		public void RemovePrerender(IAmPreRenderable prerender)
		{
			this._preRenders.Remove(prerender);
		}

		/// <summary>
		/// Adds the overlaid prerender, unless it is already added, so a single removal always removes it.
		/// </summary>
		/// <param name="prerender">The prerender.</param>
		public void AddOverlaidPrerender(IAmPreRenderable prerender)
		{
			if (true == this._overlaidPrerenders.Contains(prerender))
				return;

			this._overlaidPrerenders.Add(prerender);
		}

		/// <summary>
		/// Removes the overlaid prerender.
		/// </summary>
		/// <param name="prerender">The prerender.</param>
		public void RemoveOverlaidPrerender(IAmPreRenderable prerender)
		{
			this._overlaidPrerenders.Remove(prerender);
		}

		/// <summary>
		/// Draws the prerenders.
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

			this.GraphicsDevice.Clear(Color.CornflowerBlue);
			base.Draw(gameTime);
		}
	}
}
