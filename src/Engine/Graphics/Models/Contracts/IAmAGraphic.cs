using Engine.Core.Files.Models.Contract;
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
		/// Gets the dimensions.
		/// </summary>
		public SubArea Dimensions { get; }

		/// <summary>
		/// Sets the draw dimensions.
		/// </summary>
		/// <param name="dimensions">The dimensions.</param>
		public void SetDrawDimensions(SubArea dimensions);
	}
}
