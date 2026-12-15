using Engine.RunTime.Constants;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.RunTime.Managers
{
	/// <summary>
	/// Represents a runtime overlaid draw manager.
	/// </summary>
	/// <param name="game">The game.</param>
	/// <param name="preRenderService">The pre-render service.</param>
	/// <param name="drawContext">The draw context.</param>
	public sealed class RuntimeOverlaidDrawManager(Game game, IPreRenderService preRenderService, DrawContext drawContext) : DrawableGameComponent(game), IRuntimeOverlaidDrawService
	{
		private readonly IPreRenderService _preRenderService = preRenderService;
		private readonly DrawContext _drawContext = drawContext;

		/// <summary>
		/// The run time collection.
		/// </summary>
		internal readonly RunTimeCollection<IAmDrawable> RunTimeCollection = new()
		{
			CurrentKey = null,
			KeyFunction = drawable => drawable.DrawLayer
		};

		/// <summary>
		/// Initializes the runtime draw manager.
		/// </summary>
		public override void Initialize()
		{
			this.UpdateOrder = ManagerOrderConstants.UnusedOrder;
			this.DrawOrder = ManagerOrderConstants.OverlaidDrawManagerDrawOrder;
			base.Initialize();
		}

		/// <summary>
		/// Adds the drawable.
		/// </summary>
		/// <param name="drawable">The drawable.</param>
		public void AddDrawable(IAmDrawable drawable)
		{
			this.RunTimeCollection.AddModel(drawable);

			if (drawable is IAmPreRenderable subRender)
				this._preRenderService.AddOverlaidPrerender(subRender);
		}

		/// <summary>
		/// Removes the drawable.
		/// </summary>
		/// <param name="drawable">The drawable.</param>
		public void RemoveDrawable(IAmDrawable drawable)
		{
			this.RunTimeCollection.RemoveModel(drawable);

			if (drawable is IAmPreRenderable subRender)
				this._preRenderService.RemoveOverlaidPrerender(subRender);
		}

		/// <summary>
		/// Changes the drawable draw layer.
		/// </summary>
		/// <param name="newDrawOrder">The new draw layer.</param>
		/// <param name="drawable">The drawable.</param>
		public void ChangeDrawableLayer(int newDrawOrder, IAmDrawable drawable)
		{
			this.RemoveDrawable(drawable);
			drawable.DrawLayer = newDrawOrder;
			this.AddDrawable(drawable);
		}

		/// <summary>
		/// Draws the active drawables.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		public override void Draw(GameTime gameTime)
		{
			this._drawContext.DrawingService.BeginDraw();

			this.RunTimeCollection.ForEachActive(drawable => drawable.Draw(gameTime, this._drawContext));

			base.Draw(gameTime);
			this._drawContext.DrawingService.EndDraw();
			this.RunTimeCollection.ResolvePendingLists();
		}
	}
}
