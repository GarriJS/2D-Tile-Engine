using Engine.Controls.Models;
using Microsoft.Xna.Framework;

namespace EngineTests.Cameras
{
	/// <summary>
	/// A control context that cannot control the camera.
	/// </summary>
	public sealed class PlainControlContext : ControlContext
	{
		protected override void Initialize()
		{
		}

		public override void ProcessControlState(GameTime gameTime, ControlState controlState, ControlState priorControlState)
		{
		}
	}
}
