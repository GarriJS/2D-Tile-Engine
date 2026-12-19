using Engine.Cameras.Enums;
using Engine.Cameras.Managers;
using Engine.Cameras.Models;
using Engine.Cameras.Models.Contracts;
using Engine.Cameras.Models.Tasks;
using Engine.Controls.Models;
using Engine.Debugging.Enums;
using Engine.Debugging.Services.Contracts;
using Engine.Physics.Positions.Models;
using Engine.Physics.Positions.Models.Contracts;
using EngineTests.RunTime;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Moq;
using static EngineTests.Cameras.CameraTestHelpers;

namespace EngineTests.Cameras.Managers
{
	[Collection(GameCollection.Name)]
	public class CameraManagerTests(GameFixture gameFixture) : GameTestBase(gameFixture)
	{
		private CameraManager CreateManager(Camera? camera = null, ControlContext? controlContext = null, ILoggingService? loggingService = null)
		{
			camera ??= CreateCamera();
			loggingService ??= new Mock<ILoggingService>().Object;
			var controlService = CreateControlService(controlContext);
			var result = new CameraManager(this.Game, new Mock<IGraphicsDeviceService>().Object, controlService.Object, loggingService, camera);

			return result;
		}

		[Fact]
		public void RunTasks_StartsAndRunsTheBaseTask_WhenTheQueueIsEmpty()
		{
			var calls = new List<string>();
			var manager = this.CreateManager();
			manager.BaseTask = new RecordingTask("base", calls);

			manager.RunTasks(Frame(16));
			manager.RunTasks(Frame(16));

			Assert.Equal(["base start", "base update", "base update"], calls);
		}

		[Fact]
		public void RunTasks_RunsQueuedTasksInOrder_ThenResumesTheBaseTaskInTheSameFrame()
		{
			var calls = new List<string>();
			var manager = this.CreateManager();
			manager.BaseTask = new RecordingTask("base", calls);
			manager.RunTasks(Frame(16));
			calls.Clear();
			manager.Enqueue(new RecordingTask("a", calls, updatesToFinish: 1));
			manager.Enqueue(new RecordingTask("b", calls, updatesToFinish: 1));

			manager.RunTasks(Frame(16));

			Assert.Equal(["base stop", "a start", "a update", "a stop", "b start", "b update", "b stop", "base start", "base update"], calls);
			Assert.True(manager.IsIdle);
		}

		[Fact]
		public void Interrupt_StopsTheRunningTaskAndRunsTheNewOne()
		{
			var calls = new List<string>();
			var manager = this.CreateManager();
			manager.Enqueue(new RecordingTask("a", calls));
			manager.Enqueue(new RecordingTask("never", calls));
			manager.RunTasks(Frame(16));
			calls.Clear();

			manager.Interrupt(new RecordingTask("b", calls));
			manager.RunTasks(Frame(16));

			Assert.Equal(["a stop", "b start", "b update"], calls);
		}

		[Fact]
		public void ClearQueue_StopsTheRunningTaskAndResumesTheBaseTask()
		{
			var calls = new List<string>();
			var manager = this.CreateManager();
			manager.BaseTask = new RecordingTask("base", calls);
			manager.Enqueue(new RecordingTask("a", calls));
			manager.RunTasks(Frame(16));
			calls.Clear();

			manager.ClearQueue();
			manager.RunTasks(Frame(16));

			Assert.Equal(["a stop", "base start", "base update"], calls);
		}

		[Fact]
		public void BaseTask_StopsTheOldBaseTask_WhenReplaced()
		{
			var calls = new List<string>();
			var manager = this.CreateManager();
			manager.BaseTask = new RecordingTask("old", calls);
			manager.RunTasks(Frame(16));
			calls.Clear();

			manager.BaseTask = new RecordingTask("new", calls);
			manager.RunTasks(Frame(16));

			Assert.Equal(["old stop", "new start", "new update"], calls);
		}

		[Fact]
		public void IsIdle_IsFalse_WhileATaskIsQueued()
		{
			var manager = this.CreateManager();

			manager.Enqueue(new HoldCameraTask { DurationMilliseconds = 100 });

			Assert.False(manager.IsIdle);
		}

		[Fact]
		public void RunTasks_KeepsTheCameraInsideItsWorldLimits()
		{
			var camera = CreateCamera();
			camera.WorldLimits = new Rectangle(0, 0, 1000, 1000);
			var manager = this.CreateManager(camera);
			manager.Enqueue(new PanCameraTask { Destination = View(-500, -500), DurationMilliseconds = 0 });

			manager.RunTasks(Frame(16));

			Assert.Equal(new Vector2(400, 300), camera.Position.Coordinates);
		}

		[Fact]
		public void ReturnCameraTask_MeetsAMovingFollowTargetExactly_SoFollowingResumesWithoutAJump()
		{
			var camera = CreateCamera(0, 0);
			var manager = this.CreateManager(camera);
			var target = new TestTarget(0, 0);
			var followTask = new FollowCameraTask { Target = target };
			manager.BaseTask = followTask;
			manager.RunTasks(Frame(16));
			manager.Enqueue(new PanCameraTask { Destination = View(1000, 0, zoom: 2), DurationMilliseconds = 100 });
			manager.Enqueue(new ReturnCameraTask { Destination = followTask, DurationMilliseconds = 100 });

			for (var i = 0; i < 4; i++)
			{
				target.Position.X += 25;
				manager.RunTasks(Frame(50));
			}

			Assert.True(manager.IsIdle);
			Assert.Equal(new Vector2(100, 0), camera.Position.Coordinates);
			Assert.Equal(1, camera.Zoom);
		}

		[Fact]
		public void RunTasks_MovesZoomsAndRotatesTheCamera_ByTheControlContext_WhenTheTaskAllowsAll()
		{
			var camera = CreateCamera(0, 0);
			var controlContext = new CameraControlContext { Movement = new Vector2(10, 0), ZoomFactor = 2, RotationChange = 0.5f };
			var manager = this.CreateManager(camera, controlContext);
			manager.BaseTask = new RecordingTask("base", [], allowedControls: [CameraControl.Move, CameraControl.Zoom, CameraControl.Rotate]);

			manager.RunTasks(Frame(16));

			Assert.Equal(2, camera.Zoom);
			Assert.Equal(0.5f, camera.Rotation);
			Assert.NotEqual(Vector2.Zero, camera.Position.Coordinates);
		}

		[Fact]
		public void RunTasks_AppliesTheControlsOnce_WhenATaskHandsOverToTheNextInTheSameFrame()
		{
			var camera = CreateCamera(0, 0);
			var controlContext = new CameraControlContext { ZoomFactor = 2 };
			var manager = this.CreateManager(camera, controlContext);
			manager.BaseTask = new RecordingTask("base", [], allowedControls: [CameraControl.Zoom]);
			manager.Enqueue(new RecordingTask("a", [], updatesToFinish: 1, allowedControls: [CameraControl.Zoom]));

			manager.RunTasks(Frame(16));

			Assert.Equal(2, camera.Zoom);
		}

		[Fact]
		public void RunTasks_AppliesOnlyWhatTheTaskAllows()
		{
			var camera = CreateCamera(0, 0);
			var controlContext = new CameraControlContext { Movement = new Vector2(10, 0), ZoomFactor = 2, RotationChange = 0.5f };
			var manager = this.CreateManager(camera, controlContext);
			manager.BaseTask = new RecordingTask("base", [], allowedControls: [CameraControl.Zoom]);

			manager.RunTasks(Frame(16));

			Assert.Equal(2, camera.Zoom);
			Assert.Equal(0, camera.Rotation);
			Assert.Equal(Vector2.Zero, camera.Position.Coordinates);
		}

		[Fact]
		public void RunTasks_ChangesNothing_WhenTheTaskAllowsNothing()
		{
			var camera = CreateCamera(0, 0);
			var controlContext = new CameraControlContext { Movement = new Vector2(10, 0), ZoomFactor = 2, RotationChange = 0.5f };
			var manager = this.CreateManager(camera, controlContext);
			manager.BaseTask = new RecordingTask("base", []);

			manager.RunTasks(Frame(16));

			Assert.Equal(1, camera.Zoom);
			Assert.Equal(0, camera.Rotation);
			Assert.Equal(Vector2.Zero, camera.Position.Coordinates);
		}

		[Fact]
		public void RunTasks_WarnsOncePerControlContext_ThatCannotMoveTheCamera()
		{
			var loggingService = new Mock<ILoggingService>();
			var manager = this.CreateManager(controlContext: new PlainControlContext(), loggingService: loggingService.Object);
			manager.BaseTask = new RecordingTask("base", [], allowedControls: [CameraControl.Move]);

			manager.RunTasks(Frame(16));
			manager.RunTasks(Frame(16));

			loggingService.Verify(e => e.Log(LogLevel.Warn, nameof(CameraManager), It.IsAny<string>()), Times.Once);
		}

		[Fact]
		public void RunTasks_DoesNotWarn_WhenTheTaskDoesNotAllowMoving()
		{
			var loggingService = new Mock<ILoggingService>();
			var manager = this.CreateManager(controlContext: new PlainControlContext(), loggingService: loggingService.Object);
			manager.BaseTask = new RecordingTask("base", [], allowedControls: [CameraControl.Zoom]);

			manager.RunTasks(Frame(16));

			loggingService.Verify(e => e.Log(It.IsAny<LogLevel>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
		}

		[Fact]
		public void RunTasks_DoesNotWarn_WhenTheControlContextCanMoveTheCamera()
		{
			var loggingService = new Mock<ILoggingService>();
			var manager = this.CreateManager(controlContext: new CameraControlContext(), loggingService: loggingService.Object);
			manager.BaseTask = new RecordingTask("base", [], allowedControls: [CameraControl.Move]);

			manager.RunTasks(Frame(16));

			loggingService.Verify(e => e.Log(It.IsAny<LogLevel>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
		}

		[Fact]
		public void RunTasks_WarnsAgain_WhenTheControlContextChanges()
		{
			var loggingService = new Mock<ILoggingService>();
			var controlService = CreateControlService(new PlainControlContext());
			var manager = new CameraManager(this.Game, new Mock<IGraphicsDeviceService>().Object, controlService.Object, loggingService.Object, CreateCamera());
			manager.BaseTask = new RecordingTask("base", [], allowedControls: [CameraControl.Move]);

			manager.RunTasks(Frame(16));
			controlService.SetupGet(e => e.ControlContext).Returns(new PlainControlContext());
			manager.RunTasks(Frame(16));

			loggingService.Verify(e => e.Log(LogLevel.Warn, nameof(CameraManager), It.IsAny<string>()), Times.Exactly(2));
		}

		[Fact]
		public void RunTasks_EndsTheFrame_WhenTasksKeepQueuingTasksThatFinishAtOnce()
		{
			var loggingService = new Mock<ILoggingService>();
			var manager = this.CreateManager(loggingService: loggingService.Object);
			var updates = new List<string>();
			manager.Enqueue(new RequeuingTask(manager, updates));

			manager.RunTasks(Frame(16));
			manager.RunTasks(Frame(16));

			Assert.Equal(64, updates.Count);
			Assert.False(manager.IsIdle);
			loggingService.Verify(e => e.Log(LogLevel.Warn, nameof(CameraManager), It.IsAny<string>()), Times.Once);
		}

		private sealed class TestTarget(float x, float y) : IHavePosition
		{
			public Position Position { get; } = new() { Coordinates = new Vector2(x, y) };
		}

		/// <summary>
		/// A camera task that finishes at once, after queuing a copy of itself.
		/// </summary>
		private sealed class RequeuingTask(CameraManager manager, List<string> updates) : IAmACameraTask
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
}
