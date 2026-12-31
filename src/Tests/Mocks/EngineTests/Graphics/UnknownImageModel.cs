using Engine.DiskModels.Drawing.Abstract;
using Engine.DiskModels.Physics;
using Engine.Physics.Areas.Models.SubAreas;

namespace EngineTests.Graphics
{
	public sealed class UnknownImageModel : ImageBaseModel
	{
		public override SubArea GetDimensions() => new() { Width = 0, Height = 0 };

		public override void SetDrawDimensions(SubAreaModel dimensions) { }
	}
}
