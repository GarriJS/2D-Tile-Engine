using Engine.DiskModels.Physics;
using Engine.Physics.Models;
using Engine.Physics.Services.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Services
{
	/// <summary>
	/// Represents a position service.
	/// </summary>
	sealed public class PositionService : IPositionService
	{
		/// <summary>
		/// Gets the position from the model.
		/// </summary>
		/// <param name="positionModel">The position model.</param>
		/// <returns>The position.</returns>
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
