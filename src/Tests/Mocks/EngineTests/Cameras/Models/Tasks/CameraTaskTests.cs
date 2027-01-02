using Engine.Cameras.Enums;
using Engine.Cameras.Models.Tasks;
using Microsoft.Xna.Framework;
using static EngineTests.Cameras.CameraTestHelpers;

namespace EngineTests.Cameras.Models.Tasks
{
	public sealed class CameraTaskTests
	{
		[Fact]
		public void PanCameraTask_BlendsFromWhereTheCameraWasWhenItStarted()
		{
			var camera = CreateCamera(0, 0);
			var task = new PanCameraTask { Destination = View(100, 0), DurationMilliseconds = 100 };
			camera.Position.Coordinates = new Vector2(50, 0);
			task.Start(camera);

			var finished = task.Update(Frame(50), camera);

			Assert.False(finished);
			Assert.Equal(new Vector2(75, 0), camera.Position.Coordinates);
		}

		[Fact]
		public void PanCameraTask_FinishesAtTheDestination_AfterTheDuration()
		{
			var camera = CreateCamera(0, 0);
			var task = new PanCameraTask { Destination = View(100, 0, zoom: 2), DurationMilliseconds = 100 };
			task.Start(camera);

			_ = task.Update(Frame(60), camera);
			var finished = task.Update(Frame(60), camera);

			Assert.True(finished);
			Assert.Equal(new Vector2(100, 0), camera.Position.Coordinates);
			Assert.Equal(2, camera.Zoom);
		}

		[Fact]
		public void PanCameraTask_UsesTheEasing()
		{
			var camera = CreateCamera(0, 0);
			var task = new PanCameraTask { Destination = View(100, 0), DurationMilliseconds = 100, Easing = e => e * e };
			task.Start(camera);

			_ = task.Update(Frame(50), camera);

			Assert.Equal(new Vector2(25, 0), camera.Position.Coordinates);
		}

		[Fact]
		public void HoldCameraTask_FinishesAfterTheDuration()
		{
			var camera = CreateCamera();
			var task = new HoldCameraTask { DurationMilliseconds = 100 };
			task.Start(camera);

			var finishedEarly = task.Update(Frame(60), camera);
			var finished = task.Update(Frame(60), camera);

			Assert.False(finishedEarly);
			Assert.True(finished);
		}

		[Fact]
		public void FollowCameraTask_CentersOnTheTargetPlusTheOffset()
		{
			var camera = CreateCamera();
			var task = new FollowCameraTask { Target = new TestTarget(10, 20), Offset = new Vector2(8, 8) };
			task.Start(camera);

			_ = task.Update(Frame(16), camera);

			Assert.Equal(new Vector2(18, 28), camera.Position.Coordinates);
		}

		[Fact]
		public void FollowCameraTask_AllowsOnlyZoomFromTheControlContext()
		{
			var task = new FollowCameraTask { Target = new TestTarget(10, 20) };

			Assert.Equal([CameraControl.Zoom], task.AllowedControls);
		}

		[Fact]
		public void FollowCameraTask_PutsBackItsZoomAndRotation_WhenItResumes()
		{
			var camera = CreateCamera();
			var task = new FollowCameraTask { Target = new TestTarget(10, 20) };
			task.Start(camera);
			_ = task.Update(Frame(16), camera);
			task.Stop(camera);
			camera.Zoom = 3;
			camera.Rotation = 1;

			task.Start(camera);

			Assert.Equal(1, camera.Zoom);
			Assert.Equal(0, camera.Rotation);
		}

		[Fact]
		public void FreeMovementCameraTask_AllowsMovingZoomingAndRotating()
		{
			var task = new FreeMovementCameraTask();

			Assert.Equal([CameraControl.Move, CameraControl.Zoom, CameraControl.Rotate], task.AllowedControls);
		}

		[Fact]
		public void FreeMovementCameraTask_PutsBackItsView_WhenItResumes()
		{
			var camera = CreateCamera(0, 0);
			var task = new FreeMovementCameraTask();
			task.Start(camera);
			task.Stop(camera);
			camera.SetView(View(500, 500, zoom: 4, rotation: 1));

			task.Start(camera);

			Assert.Equal(new Vector2(0, 0), camera.Position.Coordinates);
			Assert.Equal(1, camera.Zoom);
		}

		[Fact]
		public void FreeMovementCameraTask_LeavesTheCameraAlone_WhenItStartsForTheFirstTime()
		{
			var camera = CreateCamera(0, 0);
			var task = new FreeMovementCameraTask();
			camera.SetView(View(500, 500, zoom: 4, rotation: 1));

			task.Start(camera);

			Assert.Equal(new Vector2(500, 500), camera.Position.Coordinates);
			Assert.Equal(4, camera.Zoom);
		}

		[Fact]
		public void FreeMovementCameraTask_NeverFinishes()
		{
			var camera = CreateCamera(0, 0);
			var task = new FreeMovementCameraTask();
			task.Start(camera);

			var finished = task.Update(Frame(100_000), camera);

			Assert.False(finished);
		}

		[Fact]
		public void FreeMovementCameraTask_GetDestination_IsTheCurrentView_BeforeItIsStopped()
		{
			var camera = CreateCamera(0, 0);
			var task = new FreeMovementCameraTask();
			camera.SetView(View(200, 100, zoom: 2));

			var result = task.GetDestination(camera);

			Assert.Equal(new Vector2(200, 100), result.Center);
			Assert.Equal(2, result.Zoom);
		}

		[Fact]
		public void FreeMovementCameraTask_GetDestination_IsTheViewItWasStoppedAt_OnceStopped()
		{
			var camera = CreateCamera(0, 0);
			var task = new FreeMovementCameraTask();
			camera.SetView(View(200, 100, zoom: 2));
			task.Stop(camera);
			camera.SetView(View(900, 900));

			var result = task.GetDestination(camera);

			Assert.Equal(new Vector2(200, 100), result.Center);
			Assert.Equal(2, result.Zoom);
		}

		[Fact]
		public void ReturnCameraTask_FinishesAtTheDestinationOfTheGivenTask()
		{
			var camera = CreateCamera(0, 0);
			var followTask = new FollowCameraTask { Target = new TestTarget(100, 0) };
			var task = new ReturnCameraTask { Destination = followTask, DurationMilliseconds = 100 };
			task.Start(camera);

			var finished = task.Update(Frame(100), camera);

			Assert.True(finished);
			Assert.Equal(new Vector2(100, 0), camera.Position.Coordinates);
		}

		[Fact]
		public void PanAndReturnCameraTasks_AllocateNothing_WhileRunning()
		{
			var camera = CreateCamera(0, 0);
			var panTask = new PanCameraTask { Destination = View(100, 0), DurationMilliseconds = 1000 };
			var followTask = new FollowCameraTask { Target = new TestTarget(100, 0) };
			var returnTask = new ReturnCameraTask { Destination = followTask, DurationMilliseconds = 1000 };
			var frame = Frame(16);
			panTask.Start(camera);
			returnTask.Start(camera);
			_ = panTask.Update(frame, camera);
			_ = returnTask.Update(frame, camera);

			var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
			_ = panTask.Update(frame, camera);
			_ = returnTask.Update(frame, camera);
			var allocated = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;

			Assert.Equal(0, allocated);
		}

		[Fact]
		public void PanHoldAndReturnCameraTasks_AllowNoControls()
		{
			var followTask = new FollowCameraTask { Target = new TestTarget(0, 0) };

			Assert.Empty(new PanCameraTask { Destination = View(0, 0), DurationMilliseconds = 1 }.AllowedControls);
			Assert.Empty(new HoldCameraTask { DurationMilliseconds = 1 }.AllowedControls);
			Assert.Empty(new ReturnCameraTask { Destination = followTask, DurationMilliseconds = 1 }.AllowedControls);
		}
	}
}
