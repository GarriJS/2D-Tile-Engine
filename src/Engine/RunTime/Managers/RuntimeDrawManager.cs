using Engine.RunTime.Constants;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using System;

namespace Engine.RunTime.Managers
{
	/// <summary>
	/// Represents a draw manager that draws its drawables by draw layer, lowest first, in one sprite batch.
	/// </summary>
	/// <remarks>
	/// The world and overlaid draw managers differ only in the transform they draw with, so that is all they supply.
	/// </remarks>
	/// <param name="game">The game.</param>
	/// <param name="drawContext">The draw context.</param>
	/// <param name="drawOrder">The draw order, which decides when this manager draws among the game's components.</param>
	public abstract class RuntimeDrawManager(Game game, DrawContext drawContext, int drawOrder) : DrawableGameComponent(game), IRuntimeDrawService
	{
		private readonly DrawContext _drawContext = drawContext;
		private readonly int _drawOrder = drawOrder;

		/// <summary>
		/// The drawables, by draw layer.
		/// </summary>
		private readonly RunTimeCollection<IAmDrawable> _runTimeCollection = new()
		{
			KeyFunction = drawable => drawable.DrawLayer
		};

		/// <summary>
		/// Initializes the draw manager.
		/// </summary>
		public override void Initialize()
		{
			this.UpdateOrder = ManagerOrderConstants.UNUSED_ORDER;
			this.DrawOrder = this._drawOrder;
			base.Initialize();
		}

		/// <inheritdoc />
		public void AddDrawable(IAmDrawable drawable)
		{
			this._runTimeCollection.AddModel(drawable);
		}

		/// <inheritdoc />
		public void RemoveDrawable(IAmDrawable drawable)
		{
			this._runTimeCollection.RemoveModel(drawable);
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
		/// Draws the active drawables with the transform from <see cref="GetTransform"/>.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		public sealed override void Draw(GameTime gameTime)
		{
			var transform = this.GetTransform();
			this._drawContext.DrawingService.BeginDraw(transform);

			this._runTimeCollection.ForEachActive(drawable => drawable.Draw(gameTime, this._drawContext));

			base.Draw(gameTime);
			this._drawContext.DrawingService.EndDraw();
		}

		/// <summary>
		/// Gets the transform the drawables are drawn with. It is read once at the start of each draw.
		/// </summary>
		/// <returns>The transform, or null to draw in screen coordinates.</returns>
		protected abstract Matrix? GetTransform();
	}
}
