using Engine.Cameras.Enums;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace Engine.Cameras.Models.Contracts
{
	/// <summary>
	/// Represents something the camera is doing, such as following a target or panning to a view.
	/// </summary>
	/// <remarks>
	/// A task holds its own progress, so queue a new task each time rather than queueing one task twice.
	/// </remarks>
	public interface IAmACameraTask
	{
		/// <summary>
		/// Gets what the active control context may change while the task runs, which is nothing when it is empty. The camera
		/// service asks the control context for these changes and applies them after the task has updated, so the task itself never
		/// reads the controls.
		/// </summary>
		public IReadOnlyList<CameraControl> AllowedControls { get; }

		/// <summary>
		/// Starts the task. It is called each time the task begins running, including when a base task resumes after the queue
		/// empties.
		/// </summary>
		/// <param name="camera">The camera.</param>
		public void Start(Camera camera);

		/// <summary>
		/// Updates the task, changing the camera.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="camera">The camera.</param>
		/// <returns>
		/// A value indicating whether the task has finished. A queued task that finishes is removed from the queue. A base task
		/// keeps running whatever it returns.
		/// </returns>
		public bool Update(GameTime gameTime, Camera camera);

		/// <summary>
		/// Stops the task. It is called each time the task stops running: when it finishes, is cleared from the queue, is replaced
		/// as the base task, or, as a base task, gives way to queued tasks.
		/// </summary>
		/// <param name="camera">The camera.</param>
		public void Stop(Camera camera);
	}
}
