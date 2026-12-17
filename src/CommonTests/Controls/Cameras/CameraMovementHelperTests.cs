using BaseContent.BaseContentConstants.Controls;
using Common.Controls.Cameras;
using Engine.Controls.Models;
using Engine.Physics.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace CommonTests.Controls.Cameras
{
	public class CameraMovementHelperTests
	{
		private static ControlState CreateControlState(params string[] activeActionNames)
		{
			var activeActionControls = activeActionNames.Select(e => new ElapsedTimeExtender<ActionControlConfiguration>
			{
				ElapsedTime = 0,
				PriorElapsedTime = 0,
				Subject = new ActionControlConfiguration
				{
					ActionName = e,
					ControlKeys = null,
					ControlMouseButtons = null,
				},
			})
														.ToList();
			var result = new ControlState
			{
				Direction = null,
				MouseState = new MouseState(),
				MouseVerticalScrollDelta = 0,
				FreshPressedKeys = [],
				PressedKeys = [],
				FreshActionControls = [],
				ActiveActionControls = activeActionControls,
			};

			return result;
		}

		private static GameTime Frame(double milliseconds)
		{
			var result = new GameTime(TimeSpan.Zero, TimeSpan.FromMilliseconds(milliseconds));

			return result;
		}

		[Fact]
		public void GetCameraMovement_IsZero_WhenNoCameraControlIsHeld()
		{
			var controlState = CreateControlState();

			var result = CameraMovementHelper.GetCameraMovement(Frame(100), controlState);

			Assert.Equal(Vector2.Zero, result);
		}

		[Fact]
		public void GetCameraMovement_MovesEachWay_ByTheTimeThatPassed()
		{
			var up = CameraMovementHelper.GetCameraMovement(Frame(100), CreateControlState(BaseControlNames.CameraUp));
			var down = CameraMovementHelper.GetCameraMovement(Frame(100), CreateControlState(BaseControlNames.CameraDown));
			var left = CameraMovementHelper.GetCameraMovement(Frame(100), CreateControlState(BaseControlNames.CameraLeft));
			var right = CameraMovementHelper.GetCameraMovement(Frame(50), CreateControlState(BaseControlNames.CameraRight));

			Assert.Equal(new Vector2(0, -60), up);
			Assert.Equal(new Vector2(0, 60), down);
			Assert.Equal(new Vector2(-60, 0), left);
			Assert.Equal(new Vector2(30, 0), right);
		}

		[Fact]
		public void GetCameraMovement_MovesDiagonallyAsFastAsStraight()
		{
			var controlState = CreateControlState(BaseControlNames.CameraUp, BaseControlNames.CameraRight);

			var result = CameraMovementHelper.GetCameraMovement(Frame(100), controlState);

			Assert.Equal(60, result.Length(), 3);
			Assert.True(result.X > 0);
			Assert.True(result.Y < 0);
		}

		[Fact]
		public void GetCameraMovement_IsZero_WhenOppositeControlsAreHeld()
		{
			var controlState = CreateControlState(BaseControlNames.CameraLeft, BaseControlNames.CameraRight);

			var result = CameraMovementHelper.GetCameraMovement(Frame(100), controlState);

			Assert.Equal(Vector2.Zero, result);
		}
	}
}
