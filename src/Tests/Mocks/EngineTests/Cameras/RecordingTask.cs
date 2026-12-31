using Engine.Cameras.Enums;
using Engine.Cameras.Models;
using Engine.Cameras.Models.Contracts;
using Microsoft.Xna.Framework;

namespace EngineTests.Cameras
{
	/// <summary>
	/// A camera task that records what is called on it and finishes after a number of updates.
	/// </summary>
	public sealed class RecordingTask(string name, List<string> calls, int updatesToFinish = int.MaxValue, IReadOnlyList<CameraControl>? allowedControls = null) : IAmACameraTask
	{
		private int _updates;

		public IReadOnlyList<CameraControl> AllowedControls { get; } = allowedControls ?? [];

		public void Start(Camera camera)
		{
			calls.Add($"{name} start");
		}

		public bool Update(GameTime gameTime, Camera camera)
		{
			calls.Add($"{name} update");
			this._updates++;

			return this._updates >= updatesToFinish;
		}

		public void Stop(Camera camera)
		{
			calls.Add($"{name} stop");
		}
	}
}
