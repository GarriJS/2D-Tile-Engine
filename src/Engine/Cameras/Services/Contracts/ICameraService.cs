using Engine.Cameras.Models;
using Engine.Cameras.Models.Contracts;

namespace Engine.Cameras.Services.Contracts
{
	/// <summary>
	/// Represents a camera service, which runs the camera's tasks each update.
	/// </summary>
	/// <remarks>
	/// Queued tasks run one at a time, in order, each until it finishes. While the queue is empty the base task runs. Changes
	/// to the base task and the queue take effect on the next update.
	/// </remarks>
	public interface ICameraService
	{
		/// <summary>
		/// Gets the camera.
		/// </summary>
		public Camera Camera { get; }

		/// <summary>
		/// Gets or sets the task that runs whenever the queue is empty, such as following the player, or null to leave the camera
		/// where it is.
		/// </summary>
		public IAmACameraTask? BaseTask { get; set; }

		/// <summary>
		/// Gets a value indicating whether the queue is empty, so only the base task is running.
		/// </summary>
		public bool IsIdle { get; }

		/// <summary>
		/// Adds a task to the end of the queue.
		/// </summary>
		/// <param name="task">The task.</param>
		public void Enqueue(IAmACameraTask task);

		/// <summary>
		/// Clears the queue and queues the task, so it runs from the next update.
		/// </summary>
		/// <param name="task">The task.</param>
		public void Interrupt(IAmACameraTask task);

		/// <summary>
		/// Clears the queue, so the base task runs from the next update.
		/// </summary>
		public void ClearQueue();
	}
}
