using Engine.Controls.Models;
using Microsoft.Xna.Framework;

namespace EngineIntegrationTests.Hosting
{
	/// <summary>
	/// Represents the control context the test module starts the engine with. It records its set-up and counts the frames of
	/// input it is handed.
	/// </summary>
	/// <param name="events">The event log its set-up is written to.</param>
	public sealed class RecordingControlContext(List<string> events) : ControlContext
	{
		private readonly List<string> _events = events;

		/// <summary>
		/// Gets how many frames of input the context has been handed.
		/// </summary>
		public int ProcessedFrames { get; private set; }

		/// <inheritdoc />
		protected override void Initialize()
		{
			this._events.Add(RecordedEvents.InitializeControlContext);
		}

		/// <inheritdoc />
		public override void ProcessControlState(GameTime gameTime, ControlState controlState, ControlState priorControlState)
		{
			this.ProcessedFrames++;
		}
	}
}
