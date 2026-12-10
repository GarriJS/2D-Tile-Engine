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
		/// <summary>
		/// Gets or sets the draw layer.
		/// </summary>
		public required int DrawLayer { get; set; }

		/// <summary>
		/// The run time collection.
		/// </summary>
		public readonly RunTimeCollection<IAmDebugDrawable> RunTimeCollection = new()
		{
			CurrentKey = null,
			KeyFunction = drawable => drawable.DrawLayer
		};

		/// <summary>
		/// Adds the drawable.
		/// </summary>
		/// <param name="drawable">The drawable.</param>
		public void AddDrawable(IAmDebugDrawable drawable)
		{
			this.RunTimeCollection.AddModel(drawable);
		}

		/// <summary>
		/// Removes the drawable.
		/// </summary>
		/// <param name="drawable">The drawable.</param>
		public void RemoveDrawable(IAmDebugDrawable drawable)
		{
			this.RunTimeCollection.RemoveModel(drawable);
		}

		/// <summary>
		/// Changes the drawable draw layer.
		/// </summary>
		/// <param name="newDrawOrder">The new draw layer.</param>
		/// <param name="drawable">The drawable.</param>
		public void ChangeDrawableLayer(int newDrawOrder, IAmDebugDrawable drawable)
		{
			this.RemoveDrawable(drawable);
			drawable.DrawLayer = newDrawOrder;
			this.AddDrawable(drawable);
		}

		/// <summary>
		/// Draws the drawable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		public void Draw(GameTime gameTime, DrawContext drawContext)
		{
			foreach (var kvp in this.RunTimeCollection._activeModels)
			{
				this.RunTimeCollection.CurrentKey = kvp.Key;

				foreach (var drawable in kvp.Value)
				{
					if (true == this.RunTimeCollection._pendingRemovals.Contains(drawable))
						continue;

					drawable.DrawDebug(gameTime, drawContext);
				}

				this.RunTimeCollection.ResolvePendingModels();
				this.RunTimeCollection.CurrentKey = null;
			}

			this.RunTimeCollection.ResolvePendingLists();
		}
	}
}
