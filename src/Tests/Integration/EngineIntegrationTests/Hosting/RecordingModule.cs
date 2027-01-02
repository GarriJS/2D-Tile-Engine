using Engine.Core.Assets.Models;
using Engine.Core.Initialization.Models;
using Engine.Core.Modules.Contracts;
using Engine.Core.Modules.Models;
using Engine.Monogame;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EngineIntegrationTests.Hosting
{
	/// <summary>
	/// Represents the one module the test engine runs. It gives the engine a service, a model processor, the test font, an
	/// initial model and a control context, and writes each step of start-up to <see cref="Events"/>.
	/// </summary>
	public sealed class RecordingModule : IEngineModule
	{
		/// <summary>
		/// The event log every recorded step is written to.
		/// </summary>
		private readonly List<string> _events = [];

		/// <summary>
		/// Gets the steps of start-up, in the order they happened.
		/// </summary>
		public IReadOnlyList<string> Events { get => this._events; }

		/// <summary>
		/// Gets the control context the module starts the engine with.
		/// </summary>
		public RecordingControlContext ControlContext { get; }

		/// <summary>
		/// Gets the service the module gives the engine.
		/// </summary>
		public RecordingService Service { get; }

		/// <summary>
		/// Creates the module, with its service and control context writing to its event log.
		/// </summary>
		public RecordingModule()
		{
			this.ControlContext = new RecordingControlContext(this._events);
			this.Service = new RecordingService(this._events);
		}

		/// <inheritdoc />
		public (Type type, object provider)[] GetServices(GameServiceContainer gameServices)
		{
			this._events.Add(RecordedEvents.GetServices);
			(Type type, object provider)[] result = [(typeof(RecordingService), this.Service)];

			return result;
		}

		/// <inheritdoc />
		public ModuleRegistrations GetRegistrations(GameServiceContainer gameServices)
		{
			this._events.Add(RecordedEvents.GetRegistrations);
			var startupModelProcessor = ModelProcessor.For<StartupModel, StartupObject>(this.ProcessStartupModel);

			// Registered here, before content loads, so the font service loads it and the debug counters can write with it.
			var graphicsDeviceService = gameServices.GetRequiredService<IGraphicsDeviceService>();
			var fontProvider = new IntegrationFontProvider(graphicsDeviceService);
			var fontRegistration = AssetRegistration.For(fontProvider);
			var result = new ModuleRegistrations
			{
				DiskModelAssemblies = [],
				ModelProcessors = [startupModelProcessor],
				AssetRegistrations = [fontRegistration],
				Functions = [],
				ContentKinds = [],
			};

			return result;
		}

		/// <inheritdoc />
		public ModuleStartup GetStartup(GameServiceContainer gameServices)
		{
			this._events.Add(RecordedEvents.GetStartup);
			var startupModel = new StartupModel();
			var result = new ModuleStartup
			{
				InitialModels = [startupModel],
				InitialControlContext = this.ControlContext,
			};

			return result;
		}

		/// <summary>
		/// Builds the startup object, recording that the initial model was processed.
		/// </summary>
		/// <param name="startupModel">The startup model.</param>
		/// <returns>The startup object.</returns>
		private StartupObject ProcessStartupModel(StartupModel startupModel)
		{
			this._events.Add(RecordedEvents.ProcessStartupModel);
			var result = new StartupObject();

			return result;
		}
	}
}
