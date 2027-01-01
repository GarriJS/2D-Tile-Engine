using Engine.Core.Files.Models.Contracts;
using Engine.DiskModels.Physics;
using Engine.Physics.Areas.Models.SubAreas.Abstract;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Areas.Models.SubAreas
{
	/// <summary>
	/// Represents a sub area placed exactly at the location it is given.
	/// </summary>
	public sealed class SubArea : SubAreaBase, ICanBeSerialized<SubAreaModel>
	{
		/// <inheritdoc />
		public override Vector2 GetTopLeft(Vector2 location)
		{
			return location;
		}

		/// <inheritdoc />
		public override SubAreaModel ToModel()
		{
			var result = new SubAreaModel
			{
				Width = this.Width,
				Height = this.Height
			};

			return result;
		}

		/// <summary>
		/// Gets the width and height as text, for debugging.
		/// </summary>
		/// <returns>The sub area as text.</returns>
		public override string ToString()
		{
			var result = "{Width:" + this.Width + " Height:" + this.Height + "}";

			return result;
		}
	}
}
