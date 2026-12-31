using Engine.Controls.Services.Contracts;
using Engine.Monogame;
using EngineIntegrationTests.Hosting;

namespace EngineIntegrationTests.Startup
{
	[Collection(EngineCollection.Name)]
	public sealed class EngineStartupTests(EngineHost engineHost)
	{
		[SkippableFact]
		public void Engine_RunsStartupStepsOnceEach_InPhaseOrder()
		{
			Skip.IfNot(engineHost.IsAvailable, engineHost.UnavailableReason);

			var events = engineHost.Module.Events;

			Assert.Equal(
			[
				RecordedEvents.GetServices,
				RecordedEvents.Configure,
				RecordedEvents.GetRegistrations,
				RecordedEvents.LoadContent,
				RecordedEvents.GetStartup,
				RecordedEvents.ProcessStartupModel,
				RecordedEvents.InitializeControlContext,
				RecordedEvents.PostLoadInitialize,
			], events);
		}

		[SkippableFact]
		public void Engine_HandsEachFrameOfInput_ToTheInitialControlContext()
		{
			Skip.IfNot(engineHost.IsAvailable, engineHost.UnavailableReason);
			var activeContext = engineHost.Invoke(e => e.Services.GetRequiredService<IControlService>().ControlContext);
			var framesBefore = engineHost.Module.ControlContext.ProcessedFrames;

			engineHost.RunFrames(3);

			Assert.Same(engineHost.Module.ControlContext, activeContext);
			Assert.Equal(framesBefore + 3, engineHost.Module.ControlContext.ProcessedFrames);
		}
	}
}
