using Engine.DiskModels.Physics;
using Engine.Physics.Models;
using Engine.Physics.Services.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Services
{
	/// <summary>
	/// Represents a position service.
	/// </summary>
	public sealed class PositionService : IPositionService
	{
		/// <inheritdoc />
		public Position GetPositionFromModel(PositionModel positionModel)
		{
			var result = new Position
			{
				Coordinates = new Vector2
				{
					X = positionModel.X,
					Y = positionModel.Y
				}
			};

			return result;
		}
	}
}
