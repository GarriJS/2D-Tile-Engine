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
	public sealed class PreRenderManager(Game game) : DrawableGameComponent(game), IPreRenderService
	{
		/// <summary>
		/// The prerenders.
		/// </summary>
		public readonly List<IAmPreRenderable> PreRenders = [];

		/// <summary>
		/// The overlaid prerenders.
		/// </summary>
		public readonly List<IAmPreRenderable> OverlaidPrerenders = [];

		/// <summary>
		/// Initializes the prerender manager.
		/// </summary>
		public override void Initialize()
		{
			this.DrawOrder = int.MinValue;
			base.Initialize();
		}

		/// <summary>
		/// Adds the prerender.
		/// </summary>
		/// <param name="prerender">The prerender.</param>
		public void AddPrerender(IAmPreRenderable prerender)
		{ 
			this.PreRenders.Add(prerender);
		}

		/// <summary>
		/// Removes the prerender.
		/// </summary>
		/// <param name="prerender">The prerender.</param>
		public void RemovePrerender(IAmPreRenderable prerender)
		{
			this.PreRenders.Remove(prerender);
		}

		/// <summary>
		/// Adds the overlaid prerender.
		/// </summary>
		/// <param name="prerender">The prerender.</param>
		public void AddOverlaidPrerender(IAmPreRenderable prerender)
		{
			this.OverlaidPrerenders.Add(prerender);
		}

		/// <summary>
		/// Removes the overlaid prerender.
		/// </summary>
		/// <param name="prerender">The prerender.</param>
		public void RemoveOverlaidPrerender(IAmPreRenderable prerender)
		{
			this.OverlaidPrerenders.Remove(prerender);
		}

		/// <summary>
		/// Draws the prerenders.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		public override void Draw(GameTime gameTime)
		{
			var drawContext = this.Game.Services.GetService<DrawContext>();

			foreach (var subRender in this.PreRenders)
				if (true == subRender.ShouldPreRender())
					subRender.PreRender(gameTime, drawContext);

			foreach (var subRender in this.OverlaidPrerenders)
				if (true == subRender.ShouldPreRender())
					subRender.PreRender(gameTime, drawContext);

			this.GraphicsDevice.Clear(Color.CornflowerBlue);
			base.Draw(gameTime);
		}
	}
}
