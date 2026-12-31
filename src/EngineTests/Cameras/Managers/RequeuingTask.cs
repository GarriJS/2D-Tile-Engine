using Engine.Cameras.Enums;
using Engine.Cameras.Managers;
using Engine.Cameras.Models;
using Engine.Cameras.Models.Contracts;
using Microsoft.Xna.Framework;

namespace EngineTests.Cameras.Managers
{
	/// <summary>
	/// A camera task that finishes at once, after queuing a copy of itself.
	/// </summary>
	public sealed class RequeuingTask(CameraManager manager, List<string> updates) : IAmACameraTask
	{
		public IReadOnlyList<CameraControl> AllowedControls { get; } = [];

		public void Start(Camera camera)
		{
		}

		public bool Update(GameTime gameTime, Camera camera)
		{
			updates.Add("update");
			manager.Enqueue(new RequeuingTask(manager, updates));

			return true;
		}

		public void Stop(Camera camera)
		{
		}
	}
}
