using Engine.Cameras.Enums;
using Engine.Cameras.Models;
using Engine.Cameras.Models.Contracts;
using Engine.Cameras.Services.Contracts;
using Engine.Controls.Models;
using Engine.Controls.Services.Contracts;
using Engine.Debugging.Enums;
using Engine.Debugging.Services.Contracts;
using Engine.RunTime.Constants;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace Engine.Cameras.Managers
{
	/// <summary>
	/// Represents a camera manager. It updates after the control manager and the runtime updateables, so it sees this frame's
	/// controls and a followed target has already moved.
	/// </summary>
	/// <remarks>
	/// While a task runs, the manager asks the active control context for the changes the task allows (see
	/// <see cref="IAmACameraTask.AllowedControls"/>). A control context that cannot move the camera while the task allows
	/// moving it leaves the camera where it is, and a warning is logged once for that control context.
	/// </remarks>
	/// <param name="game">The game.</param>
	/// <param name="graphicsDeviceService">The graphics device service, to keep the camera's viewport size current.</param>
	/// <param name="controlService">The control service, to find the active control context.</param>
	/// <param name="loggingService">The logging service.</param>
	/// <param name="camera">The camera.</param>
	public sealed class CameraManager(Game game, IGraphicsDeviceService graphicsDeviceService, IControlService controlService, ILoggingService loggingService, Camera camera) : GameComponent(game), ICameraService
	{
		private readonly IGraphicsDeviceService _graphicsDeviceService = graphicsDeviceService;
		private readonly IControlService _controlService = controlService;
		private readonly ILoggingService _loggingService = loggingService;

		/// <summary>
		/// The most queued tasks that can finish in one frame. Past it, the frame ends and the rest wait for the next one, so a
		/// task that keeps queuing tasks that finish at once cannot stop the frame from ending.
		/// </summary>
		private const int MaxTasksFinishedPerFrame = 32;

		/// <summary>
		/// A value indicating whether the warning about reaching <see cref="MaxTasksFinishedPerFrame"/> has been logged, so it
		/// is logged once rather than every frame.
		/// </summary>
		private bool _hasWarnedAboutFinishedTasks;

		/// <summary>
		/// The queued tasks, the first of which runs.
		/// </summary>
		private readonly Queue<IAmACameraTask> _queue = new();

		/// <summary>
		/// The task that was last started and not yet stopped, or null when none is.
		/// </summary>
		private IAmACameraTask? _runningTask;

		/// <summary>
		/// A value indicating whether a control context has been checked for moving the camera yet, since null is also a
		/// control context that can be checked.
		/// </summary>
		private bool _hasCheckedControlContext;

		/// <summary>
		/// The control context checked last, so the warning is logged once per control context rather than every frame.
		/// </summary>
		private ControlContext? _checkedControlContext;

		/// <inheritdoc />
		public Camera Camera { get; } = camera;

		/// <inheritdoc />
		public IAmACameraTask? BaseTask { get; set; }

		/// <inheritdoc />
		public bool IsIdle { get => 0 == this._queue.Count; }

		/// <summary>
		/// Initializes the camera manager.
		/// </summary>
		public override void Initialize()
		{
			this.UpdateOrder = ManagerOrderConstants.CAMERA_MANAGER_UPDATE_ORDER;
			base.Initialize();
		}

		/// <inheritdoc />
		public void Enqueue(IAmACameraTask task)
		{
			ArgumentNullException.ThrowIfNull(task);

			this._queue.Enqueue(task);
		}

		/// <inheritdoc />
		public void Interrupt(IAmACameraTask task)
		{
			ArgumentNullException.ThrowIfNull(task);

			this._queue.Clear();
			this._queue.Enqueue(task);
		}

		/// <inheritdoc />
		public void ClearQueue()
		{
			this._queue.Clear();
		}

		/// <summary>
		/// Updates the camera's viewport size, then runs the camera's tasks.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		public override void Update(GameTime gameTime)
		{
			var viewport = this._graphicsDeviceService.GraphicsDevice.Viewport;
			this.Camera.Viewport.Width = viewport.Width;
			this.Camera.Viewport.Height = viewport.Height;
			this.RunTasks(gameTime);

			base.Update(gameTime);
		}

		/// <summary>
		/// Runs the task that should run, applies the controls it allows, then keeps the camera inside its world limits. When a
		/// queued task finishes, the next task starts and runs in the same frame, so the camera never stands still for a frame
		/// between tasks, up to <see cref="MaxTasksFinishedPerFrame"/> tasks.
		/// </summary>
		/// <remarks>
		/// The controls are applied once, for the task still running after the others finished, so a frame in which tasks hand
		/// over does not count the player's input twice.
		/// </remarks>
		/// <param name="gameTime">The game time.</param>
		internal void RunTasks(GameTime gameTime)
		{
			var finishedTaskCount = 0;

			while (true == this.RunTask(gameTime))
			{
				finishedTaskCount++;

				if (MaxTasksFinishedPerFrame <= finishedTaskCount)
				{
					this.WarnAboutFinishedTasks();

					break;
				}
			}

			if (this._runningTask is not null)
				this.ApplyControls(gameTime, this._runningTask.AllowedControls);

			this.Camera.KeepInsideWorldLimits();
		}

		/// <summary>
		/// Logs a warning that too many queued tasks finished in one frame, the first time it happens.
		/// </summary>
		private void WarnAboutFinishedTasks()
		{
			if (true == this._hasWarnedAboutFinishedTasks)
				return;

			this._hasWarnedAboutFinishedTasks = true;
			this._loggingService.Log(LogLevel.Warn, nameof(CameraManager), $"{MaxTasksFinishedPerFrame} queued camera tasks finished in one frame, so the rest wait for the next frame. A task may be queuing tasks that finish at once.");
		}

		/// <summary>
		/// Runs the first queued task, or the base task when the queue is empty, stopping and starting tasks as needed. A queued
		/// task that finishes is removed from the queue and stopped.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <returns>A value indicating whether a queued task finished, so the next task should run too.</returns>
		private bool RunTask(GameTime gameTime)
		{
			var task = this.GetTaskToRun();
			this.SwitchToTask(task);

			if (task is null)
				return false;

			var finished = task.Update(gameTime, this.Camera);

			// The task may have changed the queue while it ran, so only remove it if it is still first.
			if ((false == finished) ||
				(false == this._queue.TryPeek(out var firstTask)) ||
				(firstTask != task))
				return false;

			_ = this._queue.Dequeue();
			this.SwitchToTask(null);

			return true;
		}

		/// <summary>
		/// Asks the active control context for the changes that are allowed and applies them to the camera.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="allowedControls">What the running task allows the control context to change.</param>
		private void ApplyControls(GameTime gameTime, IReadOnlyList<CameraControl> allowedControls)
		{
			if (0 == allowedControls.Count)
				return;

			var controlContext = this._controlService.ControlContext;
			var controlState = this._controlService.ControlState;
			var priorControlState = this._controlService.PriorControlState;

			if (true == IsAllowed(allowedControls, CameraControl.Move))
			{
				this.WarnIfTheCameraCannotMove(controlContext);

				if (controlContext is ICanMoveTheCamera movingControlContext)
				{
					var movement = movingControlContext.GetCameraMovement(gameTime, controlState, priorControlState, this.Camera);
					this.Camera.MoveByScreenDistance(movement);
				}
			}

			if ((true == IsAllowed(allowedControls, CameraControl.Zoom)) &&
				(controlContext is ICanZoomTheCamera zoomingControlContext))
			{
				var zoomFactor = zoomingControlContext.GetCameraZoomFactor(gameTime, controlState, priorControlState, this.Camera);
				this.Camera.ZoomBy(zoomFactor);
			}

			if ((true == IsAllowed(allowedControls, CameraControl.Rotate)) &&
				(controlContext is ICanRotateTheCamera rotatingControlContext))
			{
				var rotationChange = rotatingControlContext.GetCameraRotationChange(gameTime, controlState, priorControlState, this.Camera);
				this.Camera.RotateBy(rotationChange);
			}
		}

		/// <summary>
		/// Determines if the control is one of the allowed controls. Indexed rather than LINQ <c>Contains</c>, which goes through
		/// the interface and allocates an enumerator, as this runs every frame.
		/// </summary>
		/// <param name="allowedControls">What the running task allows the control context to change.</param>
		/// <param name="control">The control.</param>
		/// <returns>A value indicating whether the control is allowed.</returns>
		private static bool IsAllowed(IReadOnlyList<CameraControl> allowedControls, CameraControl control)
		{
			for (var i = 0; i < allowedControls.Count; i++)
				if (control == allowedControls[i])
					return true;

			return false;
		}

		/// <summary>
		/// Logs a warning when the control context cannot move the camera, unless it was the control context checked last.
		/// </summary>
		/// <param name="controlContext">The active control context, or null when there is none.</param>
		private void WarnIfTheCameraCannotMove(ControlContext? controlContext)
		{
			if ((true == this._hasCheckedControlContext) &&
				(controlContext == this._checkedControlContext))
				return;

			this._hasCheckedControlContext = true;
			this._checkedControlContext = controlContext;

			if (controlContext is ICanMoveTheCamera)
				return;

			var controlContextName = controlContext?.GetType().Name ?? "no control context";
			this._loggingService.Log(LogLevel.Warn, nameof(CameraManager), $"The running camera task lets the control context move the camera, but {controlContextName} cannot, so it stays where it is.");
		}

		/// <summary>
		/// Gets the task that should run.
		/// </summary>
		/// <returns>The first queued task, or the base task when the queue is empty.</returns>
		private IAmACameraTask? GetTaskToRun()
		{
			if (true == this._queue.TryPeek(out var firstTask))
				return firstTask;

			var result = this.BaseTask;

			return result;
		}

		/// <summary>
		/// Stops the running task and starts the given one, unless the given one is already running.
		/// </summary>
		/// <param name="task">The task to run, or null to run none.</param>
		private void SwitchToTask(IAmACameraTask? task)
		{
			if (task == this._runningTask)
				return;

			this._runningTask?.Stop(this.Camera);
			this._runningTask = task;
			this._runningTask?.Start(this.Camera);
		}
	}
}
