using Engine.DiskModels.Physics.Abstract;
using System;

namespace Engine.DiskModels.Physics
{
	public sealed class SubAreaModel : SubAreaBaseModel
	{
		public override bool Equals(object? obj)
		{
			if (obj is not SubAreaModel subAreaModel)
			{
				return false;
			}

			if ((this.Width != subAreaModel.Width) ||
				(this.Height != subAreaModel.Height))
			{
				return false;
			}

			return true;
		}

		public override int GetHashCode()
		{
			var result = HashCode.Combine(this.Width, this.Height);

			return result;
		}
	}
}
