using Engine.RunTime.Models.Contracts;

namespace Engine.RunTime.Services.Contracts
{
	/// <summary>
	/// Represents a service that draws its drawables by draw layer, lowest first.
	/// </summary>
	/// <remarks>
	/// It holds what <see cref="IRuntimeWorldDrawService"/> and <see cref="IRuntimeOverlaidDrawService"/> share. Ask for one
	/// of those, as they say where the drawables are drawn.
	/// </remarks>
	public interface IRuntimeDrawService
	{
		/// <summary>
		/// Adds the drawable.
		/// </summary>
		/// <param name="drawable">The drawable.</param>
		public void AddDrawable(IAmDrawable drawable);

		/// <summary>
		/// Removes the drawable.
		/// </summary>
		/// <param name="drawable">The drawable.</param>
		public void RemoveDrawable(IAmDrawable drawable);

		/// <summary>
		/// Adds each of the group's drawables on its own, on its own draw layer, so other drawables can be drawn between them.
		/// Adding the group again adds only the drawables not yet added, and moves any whose draw layer changed.
		/// </summary>
		/// <param name="drawableGroup">The drawable group.</param>
		public void AddDrawableGroup(IHaveDrawables drawableGroup);

		/// <summary>
		/// Removes each of the group's drawables.
		/// </summary>
		/// <param name="drawableGroup">The drawable group.</param>
		public void RemoveDrawableGroup(IHaveDrawables drawableGroup);

		/// <summary>
		/// Moves the drawable to another draw layer.
		/// </summary>
		/// <param name="newDrawLayer">The draw layer to move it to.</param>
		/// <param name="drawable">The drawable.</param>
		public void ChangeDrawableLayer(int newDrawLayer, IAmDrawable drawable);
	}
}
