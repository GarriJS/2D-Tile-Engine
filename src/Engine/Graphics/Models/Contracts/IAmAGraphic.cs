using Engine.Core.Files.Models.Contracts;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.Graphics.Models.Contracts
{
	/// <summary>
	/// Represents anything that can be drawn as a picture, such as an image or animation. A graphic has a size but no
	/// position; its owner says where it goes.
	/// </summary>
	public interface IAmAGraphic : IAmSubDrawable, ICanBeSerialized<GraphicBaseModel>
	{
		/// <summary>
		/// Gets the size the graphic is drawn at now. For an animation, that is the size of its current frame.
		/// </summary>
		public SubArea Dimensions { get; }

		/// <summary>
		/// Sets the size the graphic is drawn at. How it fills the size depends on the graphic: an image follows its texture
		/// regions, and an animation resizes every frame. An image whose only region is simple keeps its texture box size. The size
		/// is copied, so changing the object afterwards does nothing.
		/// </summary>
		/// <param name="dimensions">The size to draw at.</param>
		public void SetDrawDimensions(SubArea dimensions);

		/// <summary>
		/// Draws the graphic rotated, scaled and flipped around an origin, and tinted. Drawing with
		/// <see cref="DrawTransform.IDENTITY"/> and a tint draws the same as <see cref="IAmSubDrawable.Draw"/> with that color.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="drawContext">The draw context.</param>
		/// <param name="coordinates">The coordinates the transform's origin is drawn at.</param>
		/// <param name="transform">The transform.</param>
		public void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, DrawTransform transform);
	}
}
