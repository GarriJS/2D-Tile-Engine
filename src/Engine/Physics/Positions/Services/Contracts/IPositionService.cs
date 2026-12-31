using Engine.DiskModels.Physics;
using Engine.Physics.Positions.Models;

namespace Engine.Physics.Positions.Services.Contracts
{
	/// <summary>
	/// Builds positions from their models. Each call gives a new position, so two things only share a position when one is
	/// handed the other's.
	/// </summary>
	public interface IPositionService
	{
		/// <summary>
		/// Gets the position from the model.
		/// </summary>
		/// <param name="positionModel">The position model.</param>
		/// <returns>The position.</returns>
		public Position GetPositionFromModel(PositionModel positionModel);
	}
}
