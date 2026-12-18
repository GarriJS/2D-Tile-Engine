using Engine.Debugging.Models.Contracts;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.Debugging.Models
{
	/// <summary>
	/// Represents a debug overlaid draw runtime.
	/// </summary>
	public sealed class DebugOverlaidDrawRuntime : IAmDrawable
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
			this._runTimeCollection.ForEachActive(drawable => drawable.DrawDebug(gameTime, drawContext));
		}
	}
}
