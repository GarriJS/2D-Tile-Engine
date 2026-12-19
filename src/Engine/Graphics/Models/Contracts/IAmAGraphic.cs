using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime.Models.Contracts;

namespace Engine.Graphics.Models.Contracts
{
	/// <summary>
	/// Represent something that is a graphic.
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
