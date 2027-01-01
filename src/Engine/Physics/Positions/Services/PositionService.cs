using Engine.DiskModels.Physics;
using Engine.Physics.Positions.Models;
using Engine.Physics.Positions.Services.Contracts;
using Microsoft.Xna.Framework;
using System;

namespace Engine.Physics.Positions.Services
{
	/// <summary>
	/// Builds positions from their models.
	/// </summary>
	public sealed class PositionService : IPositionService
	{
		/// <inheritdoc />
		public Position GetPositionFromModel(PositionModel positionModel)
		{
			ArgumentNullException.ThrowIfNull(positionModel);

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
