using Engine.Core.Contracts;

namespace EngineIntegrationTests.Hosting
{
	/// <summary>
	/// Represents a module service that writes each lifecycle phase it is given to the event log, so the start-up tests can
	/// check the phases ran once each and in order.
	/// </summary>
	/// <param name="events">The event log the phases are written to.</param>
	public sealed class RecordingService(List<string> events) : IDoConfiguration, ILoadContent, IPostLoadInitialize
	{
		private readonly List<string> _events = events;

		/// <inheritdoc />
		public void ConfigureService()
		{
			this._events.Add(RecordedEvents.Configure);
		}

		/// <inheritdoc />
		public void LoadContent()
		{
			this._events.Add(RecordedEvents.LoadContent);
		}

		/// <inheritdoc />
		public void PostLoadInitialize()
		{
			this._events.Add(RecordedEvents.PostLoadInitialize);
		}
	}
}
