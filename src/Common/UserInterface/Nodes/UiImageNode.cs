using Engine.DiskModels.Drawing.Abstract;

namespace Common.UserInterface.Nodes
{
	/// <summary>
	/// A picture. Give it a width and height.
	/// </summary>
	public sealed class UiImageNode : UiNode
	{
		/// <summary>
		/// Gets or sets the image.
		/// </summary>
		public ImageBaseModel Image { get; init; }

		/// <inheritdoc />
		public override bool BlocksPointer => (this.Image is not null) || base.BlocksPointer;
	}
}
