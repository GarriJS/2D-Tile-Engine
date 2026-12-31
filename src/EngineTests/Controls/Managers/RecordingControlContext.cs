using Engine.Controls.Models;
using Engine.Controls.Services.Contracts;
using Microsoft.Xna.Framework;

namespace EngineTests.Controls.Managers
{
	/// <summary>
	/// A control context that records when it is initialized and which context was active then.
	/// </summary>
	public sealed class RecordingControlContext(IControlService controlService) : ControlContext
	{
		public int InitializeCount { get; private set; }

		public ControlContext? ActiveContextWhenInitialized { get; private set; }

		protected override void Initialize()
		{
			this.InitializeCount++;
			this.ActiveContextWhenInitialized = controlService.ControlContext;
		}

		public override void ProcessControlState(GameTime gameTime, ControlState controlState, ControlState priorControlState)
		{
		}
	}
}
