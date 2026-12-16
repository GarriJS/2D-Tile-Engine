using Engine.DiskModels.Drawing.Abstract;
using System.Collections.Generic;

namespace Engine.DiskModels.Drawing.Comparers
{
	public sealed class ImageModelComparer : IEqualityComparer<ImageBaseModel>
	{
		public bool Equals(ImageBaseModel? a, ImageBaseModel? b)
		{
			if (true == ReferenceEquals(a, b))
				return true;

			if ((a is null) ||
				(b is null))
				return false;

			var result = a.Equals(b);

			return result;
		}

		public int GetHashCode(ImageBaseModel model)
		{
			if (model is null)
				return 0;

			// The model's own hash agrees with its own Equals, which a hash of the texture name alone did not when the names
			// differed only in case.
			var result = model.GetHashCode();

			return result;
		}
	}
}
