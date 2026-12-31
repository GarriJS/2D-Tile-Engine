using Engine.Cameras.Models;
using Engine.Cameras.Models.Tasks;
using Engine.Cameras.Services.Contracts;
using Engine.Controls.Services.Contracts;
using Engine.Monogame;
using EngineIntegrationTests.Hosting;
using Microsoft.Xna.Framework;

namespace EngineIntegrationTests.Cameras
{
	[Collection(EngineCollection.Name)]
	public sealed class FreeMovementCameraTaskTests(EngineHost engineHost)
	{
		/// <summary>
		/// Runs the work with the camera at the world origin, unzoomed and unturned, a free movement task as its base task and the
		/// steering control context active, then puts the camera, its tasks and the control context back. Run it on the engine
		/// thread.
		/// </summary>
		/// <typeparam name="T">The type of the work's result.</typeparam>
		/// <param name="engine">The engine.</param>
		/// <param name="steering">The control context that steers the camera.</param>
		/// <param name="work">The work, given the camera.</param>
		/// <returns>The work's result.</returns>
		private static T RunSteered<T>(Engine.Engine engine, SteeringControlContext steering, Func<Camera, T> work)
		{
			var cameraService = engine.Services.GetRequiredService<ICameraService>();
			var controlService = engine.Services.GetRequiredService<IControlService>();
			var camera = cameraService.Camera;
			var previousView = camera.GetView();
			var previousBaseTask = cameraService.BaseTask;
			var previousControlContext = controlService.ControlContext;
			var startingView = new CameraView
			{
				Center = Vector2.Zero,
				Zoom = 1,
				Rotation = 0,
			};
			camera.SetView(startingView);
			cameraService.BaseTask = new FreeMovementCameraTask();
			controlService.SetControlContext(steering);

			try
			{
				var result = work(camera);

				return result;
			}
			finally
			{
				cameraService.ClearQueue();
				cameraService.BaseTask = previousBaseTask;

				if (previousControlContext is not null)
					controlService.SetControlContext(previousControlContext);

				camera.SetView(previousView);
			}
		}

		[SkippableFact]
		public void FreeMovementCameraTask_MovesTheCamera_ByTheControlContextsMovementEachFrame()
		{
			engineHost.SkipIfUnavailable();
			var steering = new SteeringControlContext
			{
				Movement = new Vector2(10, 0),
			};

			var cameraCenter = engineHost.Invoke(e => RunSteered(e, steering, camera =>
			{
				for (var frame = 0; frame < 3; frame++)
					engineHost.RunFrame(e);

				var center = camera.Position.Coordinates;

				return center;
			}));

			Assert.Equal(new Vector2(30, 0), cameraCenter);
		}

		[SkippableFact]
		public void FreeMovementCameraTask_ZoomsAndTurnsTheCamera_ByTheControlContextsChangesEachFrame()
		{
			engineHost.SkipIfUnavailable();
			var steering = new SteeringControlContext
			{
				ZoomFactor = 2,
				RotationChange = 0.25f,
			};

			var view = engineHost.Invoke(e => RunSteered(e, steering, camera =>
			{
				for (var frame = 0; frame < 2; frame++)
					engineHost.RunFrame(e);

				var cameraView = camera.GetView();

				return cameraView;
			}));

			Assert.Equal(4, view.Zoom, 3);
			Assert.Equal(0.5f, view.Rotation, 3);
		}

		[SkippableFact]
		public void FreeMovementCameraTask_PutsBackItsView_WhenItResumesAfterAQueuedTask()
		{
			engineHost.SkipIfUnavailable();
			var steering = new SteeringControlContext
			{
				Movement = new Vector2(10, 0),
			};
			var teleport = new TeleportCameraTask(new Vector2(900, 900));

			var centerAfterTask = engineHost.Invoke(e => RunSteered(e, steering, camera =>
			{
				var cameraService = e.Services.GetRequiredService<ICameraService>();

				for (var frame = 0; frame < 2; frame++)
					engineHost.RunFrame(e);

				// The queued task stops the free movement task, which keeps its view, then finishes in the same frame, so the free
				// movement task resumes and puts that view back.
				steering.Movement = Vector2.Zero;
				cameraService.Enqueue(teleport);
				engineHost.RunFrame(e);
				var center = camera.Position.Coordinates;

				return center;
			}));

			Assert.True(teleport.HasRun);
			Assert.Equal(new Vector2(20, 0), centerAfterTask);
		}
	}
}
