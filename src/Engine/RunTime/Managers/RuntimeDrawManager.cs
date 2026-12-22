using Engine.Cameras.Services.Contracts;
using Engine.RunTime.Constants;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using System;

namespace Engine.RunTime.Managers
{
	/// <summary>
	/// Represents a runtime draw manager. It draws the world, seen through the camera.
	/// </summary>
	/// <param name="game">The game.</param>
	/// <param name="preRenderService">The pre-render service.</param>
	/// <param name="drawContext">The draw context.</param>
	/// <param name="cameraService">The camera service, whose camera the world is drawn through.</param>
	public sealed class RuntimeDrawManager(Game game, IPreRenderService preRenderService, DrawContext drawContext, ICameraService cameraService) : DrawableGameComponent(game), IRuntimeDrawService
	{
		private readonly IPreRenderService _preRenderService = preRenderService;
		private readonly DrawContext _drawContext = drawContext;
		private readonly ICameraService _cameraService = cameraService;

		/// <summary>
		/// The drawables, by draw layer.
		/// </summary>
		private readonly RunTimeCollection<IAmDrawable> _runTimeCollection = new()
		{
			KeyFunction = drawable => drawable.DrawLayer
		};

		/// <summary>
		/// Initializes the runtime draw manager.
		/// </summary>
		public override void Initialize()
		{
			this.UpdateOrder = ManagerOrderConstants.UnusedOrder;
			this.DrawOrder = ManagerOrderConstants.DrawManagerDrawOrder;
			base.Initialize();
		}

		/// <inheritdoc />
		public void AddDrawable(IAmDrawable drawable)
		{
			this._runTimeCollection.AddModel(drawable);

			if (drawable is IAmPreRenderable subRender)
				this._preRenderService.AddPrerender(subRender);
		}

		/// <inheritdoc />
		public void RemoveDrawable(IAmDrawable drawable)
		{
			this._runTimeCollection.RemoveModel(drawable);

			if (drawable is IAmPreRenderable subRender)
				this._preRenderService.RemovePrerender(subRender);
		}

		/// <inheritdoc />
		public void AddDrawableGroup(IHaveDrawables drawableGroup)
		{
			ArgumentNullException.ThrowIfNull(drawableGroup);

			foreach (var drawable in drawableGroup.Drawables)
				this.AddDrawable(drawable);
		}

		/// <inheritdoc />
		public void RemoveDrawableGroup(IHaveDrawables drawableGroup)
		{
			ArgumentNullException.ThrowIfNull(drawableGroup);

			foreach (var drawable in drawableGroup.Drawables)
				this.RemoveDrawable(drawable);
		}

		/// <inheritdoc />
		public void ChangeDrawableLayer(int newDrawLayer, IAmDrawable drawable)
		{
			this.RemoveDrawable(drawable);
			drawable.DrawLayer = newDrawLayer;
			this.AddDrawable(drawable);
		}

		/// <summary>
		/// Draws the active drawables through the camera.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		public override void Draw(GameTime gameTime)
		{
			var cameraTransform = this._cameraService.Camera.Transform;
			this._drawContext.DrawingService.BeginDraw(cameraTransform);

			this._runTimeCollection.ForEachActive(drawable => drawable.Draw(gameTime, this._drawContext));

			base.Draw(gameTime);
			this._drawContext.DrawingService.EndDraw();
		}
	}
}
