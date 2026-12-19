using Engine.DiskModels.Physics;
using Engine.Physics.Areas.Models.SubAreas;

namespace Engine.DiskModels.Drawing.Abstract
{
	public abstract class GraphicBaseModel : BaseDiskModel
	{
		public abstract SubArea GetDimensions();

		public abstract void SetDrawDimensions(SubAreaModel dimensions);
	}
}
