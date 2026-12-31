using Engine.Debugging.Models.Contracts;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.Debugging.Models
{
	/// <summary>
	/// Represents a debug draw runtime: a drawable that draws its debug drawables by draw layer, lowest first.
	/// </summary>
	/// <remarks>
	/// Where they appear depends on which draw service it is added to, so the same class serves both the world and the
	/// overlay.
	/// </remarks>
	public sealed class DebugDrawRuntime : IAmDrawable
	{
		/// <inheritdoc />
		public required int DrawLayer { get; set; }

		/// <summary>
		/// The drawables, by draw layer.
		/// </summary>
		private readonly RunTimeCollection<IAmDebugDrawable> _runTimeCollection = new()
		{
			KeyFunction = drawable => drawable.DrawLayer
		};

		/// <summary>
		/// Adds the drawable.
		/// </summary>
		/// <param name="drawable">The drawable.</param>
		public void AddDrawable(IAmDebugDrawable drawable)
		{
			this._runTimeCollection.AddModel(drawable);
		}

		/// <summary>
		/// Removes the drawable.
		/// </summary>
		/// <param name="drawable">The drawable.</param>
		public void RemoveDrawable(IAmDebugDrawable drawable)
		{
			this._runTimeCollection.RemoveModel(drawable);
		}

		/// <summary>
		/// Changes the drawable draw layer.
		/// </summary>
		/// <param name="newDrawLayer">The new draw layer.</param>
		/// <param name="drawable">The drawable.</param>
		public void ChangeDrawableLayer(int newDrawLayer, IAmDebugDrawable drawable)
		{
			this.RemoveDrawable(drawable);
			drawable.DrawLayer = newDrawLayer;
			this.AddDrawable(drawable);
		}

		/// <inheritdoc />
		public void Draw(GameTime gameTime, DrawContext drawContext)
		{
			this._runTimeCollection.ForEachActive(static (drawable, state) => drawable.DrawDebug(state.GameTime, state.DrawContext), (GameTime: gameTime, DrawContext: drawContext));
		}
	}
}
