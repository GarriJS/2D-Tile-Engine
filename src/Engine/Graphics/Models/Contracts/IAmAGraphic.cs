using Engine.Core.Files.Models.Contracts;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime.Models.Contracts;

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
	}
}
