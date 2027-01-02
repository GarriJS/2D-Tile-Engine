using Engine.Controls.Models;
using Engine.Controls.Services.Contracts;
using Engine.Core.Assets;
using Engine.Core.Contracts;
using Engine.Core.Initialization;
using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Services.Contracts;
using Engine.Core.Modules.Contracts;
using Engine.Debugging.Enums;
using Engine.Debugging.Services.Contracts;
using Engine.DiskModels;
using Engine.Monogame;
using Engine.Screens.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace Engine
{
	/// <summary>
	/// Represents the engine, which starts the services of the engine and of each module and runs the game loop.
	/// </summary>
	public sealed partial class Engine : Game
	{
		/// <summary>
		/// The control service, resolved once the engine services have started.
		/// </summary>
		private IControlService _controlService = null!;

		/// <summary>
		/// The function service, resolved once the engine services have started.
		/// </summary>
		private IFunctionService _functionService = null!;

		/// <summary>
		/// The debug service, resolved once the engine services have started.
		/// </summary>
		private IDebugService _debugService = null!;

		/// <summary>
		/// The model processing service, resolved once the engine services have started.
		/// </summary>
		private IModelProcessingService _modelProcessingService = null!;

		/// <summary>
		/// The logging service, resolved once the engine services have started.
		/// </summary>
		private ILoggingService _loggingService = null!;

		/// <summary>
		/// The screen service, resolved once the engine services have started, which brackets each frame's drawing.
		/// </summary>
		private IScreenService _screenService = null!;

		/// <summary>
		/// Gets the loading instructions, or null until <see cref="SetLoadingInstructions"/> is called.
		/// </summary>
		internal LoadingInstructions? LoadingInstructions { get; private set; }

		/// <summary>
		/// Gets the modules, in layer order.
		/// </summary>
		private List<IEngineModule> Modules { get; } = [];

		/// <summary>
		/// Gets the services to configure, in the order they are configured: layer by layer, and dependents first within a
		/// layer (see <see cref="ServiceLifecycleOrder"/>).
		/// </summary>
		internal List<IConfigure> Configurables { get; } = [];

		/// <summary>
		/// Gets the services that load content, in the same order as <see cref="Configurables"/>. It is cleared once the
		/// content is loaded.
		/// </summary>
		internal List<ILoadContent> Loadables { get; } = [];

		/// <summary>
		/// Gets the services to prepare once the content is loaded, in the same order as <see cref="Configurables"/>.
		/// </summary>
		internal List<IPrepare> Preparables { get; } = [];

		/// <summary>
		/// Gets the services to dispose when the engine is disposed, in the order they are disposed: later layers first, and
		/// dependents first within a layer, so no service is disposed while another still uses it. The game components and
		/// the content manager are left out, as MonoGame disposes them.
		/// </summary>
		internal List<IDisposable> Disposables { get; } = [];

		/// <inheritdoc />
		protected override void Initialize()
		{
			this.StartServices();

			this.Graphics.PreferredBackBufferWidth = this.Settings.WindowWidth;
			this.Graphics.PreferredBackBufferHeight = this.Settings.WindowHeight;
			this.Graphics.ApplyChanges();

			foreach (var configurable in this.Configurables)
				configurable.Configure();

			this.LoadRegistrations();

			// Initializes the game components, then calls LoadContent.
			base.Initialize();
		}

		/// <inheritdoc />
		/// <remarks>
		/// MonoGame calls this from <see cref="Game.Initialize"/>, after the game components are initialized. It loads the
		/// services' content, prepares them, and then starts the modules, so every service is ready before game code runs.
		/// </remarks>
		protected override void LoadContent()
		{
			foreach (var loadable in this.Loadables)
				loadable.LoadContent();

			this.Loadables.Clear();

			foreach (var preparable in this.Preparables)
				preparable.Prepare();

			this.StartModules();
		}

		/// <summary>
		/// Starts the engine services, then the services of each module in layer order.
		/// </summary>
		/// <exception cref="InvalidOperationException">Thrown when the loading instructions were never set.</exception>
		internal void StartServices()
		{
			// Without this check, a missing call only fails later, deep inside whichever service first reads content.
			if (this.LoadingInstructions is null)
				throw new InvalidOperationException($"The loading instructions were not set. Call {nameof(this.SetLoadingInstructions)} before running the engine.");

			ServiceInitializer.StartEngineServices(this, this.LoadingInstructions);
			this._controlService = this.Services.GetRequiredService<IControlService>();
			this._functionService = this.Services.GetRequiredService<IFunctionService>();
			this._debugService = this.Services.GetRequiredService<IDebugService>();
			this._modelProcessingService = this.Services.GetRequiredService<IModelProcessingService>();
			this._loggingService = this.Services.GetRequiredService<ILoggingService>();
			this._screenService = this.Services.GetRequiredService<IScreenService>();

			// A crash is when the log matters most, and it would otherwise lose the lines still waiting to be written.
			AppDomain.CurrentDomain.UnhandledException += this.LogUnhandledException;

			foreach (var module in this.Modules)
			{
				var serviceContractPairs = module.GetServices(this.Services);

				ServiceInitializer.StartServices(this, serviceContractPairs);
			}
		}

		/// <summary>
		/// Loads the registrations of the engine, then of each module in layer order, and then warns about any linkage whose
		/// folder no registered content kind reads.
		/// </summary>
		private void LoadRegistrations()
		{
			ModelMapper.LoadEngineModelProcessingMappings(this.Services);
			AssetRegistrationMapper.LoadEngineAssetRegistrations(this.Services);
			var engineContentKinds = ContentLinkageChecker.GetEngineContentKinds();
			var contentKinds = new List<ContentKindRegistration>(engineContentKinds);

			foreach (var module in this.Modules)
			{
				var registrations = module.GetRegistrations(this.Services);

				foreach (var assembly in registrations.DiskModelAssemblies)
					this.DiskModelTypeResolver.RegisterAssembly(assembly);

				ModelMapper.LoadModelProcessingMappings(this.Services, registrations.ModelProcessors);
				AssetRegistrationMapper.LoadAssetRegistrations(this.Services, registrations.AssetRegistrations);

				foreach (var functions in registrations.Functions)
					this._functionService.AddFunctions(functions);

				contentKinds.AddRange(registrations.ContentKinds);
			}

			if (this.LoadingInstructions is not null)
				ContentLinkageChecker.WarnAboutUnreadLinkages(this.LoadingInstructions.Linkages, contentKinds, this._loggingService);
		}

		/// <summary>
		/// Processes the initial models of each module in layer order, then sets the initial control context. When more
		/// than one module supplies a control context, the last one wins, and a warning names the modules and contexts.
		/// </summary>
		private void StartModules()
		{
			var controlContextOffers = new List<(IEngineModule Module, ControlContext? ControlContext)>();

			foreach (var module in this.Modules)
			{
				var startup = module.GetStartup(this.Services);

				this._modelProcessingService.ProcessInitialModels(startup.InitialModels);
				controlContextOffers.Add((module, startup.InitialControlContext));
			}

			var initialControlContext = StartupControlContextChooser.Choose(controlContextOffers, this._loggingService);

			if (initialControlContext is not null)
				this._controlService.SetControlContext(initialControlContext);
		}

		/// <inheritdoc />
		protected override void Update(GameTime gameTime)
		{
			var keyboardState = Keyboard.GetState();
			var gamePadState = GamePad.GetState(PlayerIndex.One);

			if (true == this.Settings.IsQuitRequested(keyboardState, gamePadState))
				this.Exit();

			base.Update(gameTime);

			// Read after the game components update, so the control state is this frame's and the toggle shows in this frame's draw.
			if (true == this.Settings.IsDebugToggleRequested(this._controlService.ControlState))
				this._debugService.SetDebugMode(false == this._debugService.IsDebugMode);
		}

		/// <inheritdoc />
		/// <remarks>Clears the screen to the background color before the game components draw.</remarks>
		protected override void Draw(GameTime gameTime)
		{
			// With a game resolution, everything between these is drawn into the game's image, then scaled into the window.
			this._screenService.BeginFrame();
			this.GraphicsDevice.Clear(this.Settings.BackgroundColor);
			base.Draw(gameTime);
			this._screenService.EndFrame();
		}

		/// <summary>
		/// Logs an exception nothing caught, then writes out the log before the process ends.
		/// </summary>
		/// <param name="sender">The sender.</param>
		/// <param name="eventArgs">The event arguments, holding the exception.</param>
		private void LogUnhandledException(object sender, UnhandledExceptionEventArgs eventArgs)
		{
			this._loggingService.Log(LogLevel.Error, nameof(Engine), $"The game crashed: {eventArgs.ExceptionObject}");

			if (this._loggingService is IDisposable disposableLoggingService)
				disposableLoggingService.Dispose();
		}

		/// <inheritdoc />
		/// <remarks>
		/// Also disposes every disposable service (see <see cref="Disposables"/>) before MonoGame disposes the graphics device,
		/// so the drawing service frees its sprite batch and pixel while the device still exists. The audio service stops its
		/// sounds, and the logging service, which every other service uses, is disposed last and writes out the log.
		/// </remarks>
		protected override void Dispose(bool disposing)
		{
			if (true == disposing)
			{
				AppDomain.CurrentDomain.UnhandledException -= this.LogUnhandledException;

				foreach (var disposable in this.Disposables)
					disposable.Dispose();
			}

			base.Dispose(disposing);
		}
	}
}
