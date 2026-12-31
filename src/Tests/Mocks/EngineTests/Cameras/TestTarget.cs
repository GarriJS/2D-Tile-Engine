using Engine.Physics.Positions.Models;
using Engine.Physics.Positions.Models.Contracts;
using Microsoft.Xna.Framework;

namespace EngineTests.Cameras
{
	/// <summary>
	/// Represents something with a fixed position for the camera to follow or pan to.
	/// </summary>
	public sealed class TestTarget(float x, float y) : IHavePosition
	{
		public Position Position { get; } = new() { Coordinates = new Vector2(x, y) };
	}
}
