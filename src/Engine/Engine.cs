using Engine.Controls.Models;
using Engine.Controls.Services.Contracts;
using Engine.Core.Assets;
using Engine.Core.Contracts;
using Engine.Core.Initialization;
using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Services.Contracts;
using Engine.Core.Modules.Contracts;
using Engine.Core.State.Contracts;
using Engine.Debugging.Constants;
using Engine.DiskModels;
using Engine.Monogame;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System.Linq;

// LOGGING
namespace Engine
{
	/// <summary>
	/// Represents a engine.
	/// </summary>
	public sealed partial class Engine : Game
	{
		/// <summary>
		/// The control service, resolved once the engine services have started.
		/// </summary>
		private IControlService _controlService;

		/// <summary>
		/// The function service, resolved once the engine services have started.
		/// </summary>
		private IFunctionService _functionService;

		/// <summary>
		/// The game state service, resolved once the engine services have started.
		/// </summary>
		private IGameStateService _gameStateService;

		/// <summary>
		/// The model processing service, resolved once the engine services have started.
		/// </summary>
		private IModelProcessingService _modelProcessingService;

		/// <summary>
		/// Gets or sets the loading instructions.
		/// </summary>
		internal LoadingInstructions LoadingInstructions { get; private set; }

		/// <summary>
		/// Gets the modules, in layer order.
		/// </summary>
		private List<IEngineModule> Modules { get; } = [];

		/// <summary>
		/// Gets the initializations.
		/// </summary>
		internal List<IDoConfiguration> Configurables { get; } = [];

		/// <summary>
		/// Gets the loadables.
		/// </summary>
		internal List<ILoadContent> Loadables { get; } = [];

		/// <summary>
		/// Gets the post load initializer.
		/// </summary>
		internal List<IPostLoadInitialize> PostLoadInitializers { get; } = [];

		/// <inheritdoc />
		protected override void Initialize()
		{
			this.StartServices();

			// Do initializations
			this.Graphics.PreferredBackBufferWidth = 1080;
			this.Graphics.PreferredBackBufferHeight = 720;
			this.Graphics.ApplyChanges();

			foreach (var configurable in this.Configurables)
				configurable.ConfigureService();

			this.LoadRegistrations();

			// ConfigureService game managers
			base.Initialize();

			// Debug to be moved
			_ = this._gameStateService.CreateGameStateFlag(DebugConstants.DEBUG_FLAG_NAME, this.InDebugMode);

			// Do post initializer
			foreach (var initializer in this.PostLoadInitializers)
				initializer.PostLoadInitialize();
		}

		// Is called by base.ConfigureService in ConfigureService()
		/// <inheritdoc />
		protected override void LoadContent()
		{
			// Do any content loading
			foreach (var loadable in this.Loadables)
				loadable.LoadContent();

			this.Loadables.Clear();

			this.StartModules();
		}

		/// <summary>
		/// Starts the engine services, then the services of each module in layer order.
		/// </summary>
		private void StartServices()
		{
			ServiceInitializer.StartEngineServices(this);
			this._controlService = this.Services.GetRequiredService<IControlService>();
			this._functionService = this.Services.GetRequiredService<IFunctionService>();
			this._gameStateService = this.Services.GetRequiredService<IGameStateService>();
			this._modelProcessingService = this.Services.GetRequiredService<IModelProcessingService>();

			foreach (var module in this.Modules)
			{
				var serviceContractPairs = module.GetServices(this.Services);

				ServiceInitializer.StartServices(this, serviceContractPairs);
			}
		}

		/// <summary>
		/// Loads the registrations of the engine, then of each module in layer order.
		/// </summary>
		private void LoadRegistrations()
		{
			ModelMapper.LoadEngineModelProcessingMappings(this.Services);
			AssetRegistrationMapper.LoadEngineAssetRegistrations(this.Services);

			foreach (var module in this.Modules)
			{
				var registrations = module.GetRegistrations(this.Services);

				foreach (var assembly in registrations.DiskModelAssemblies)
					this.DiskModelTypeResolver.RegisterAssembly(assembly);

				ModelMapper.LoadModelProcessingMappings(this.Services, registrations.ModelProcessors);
				AssetRegistrationMapper.LoadAssetRegistrations(this.Services, registrations.AssetRegistrations);

				foreach (var function in registrations.Functions)
					this._functionService.AddFunction(function.Key, function.Value);
			}
		}

		/// <summary>
		/// Processes the initial models of each module in layer order, then sets the initial control context. When more
		/// than one module supplies a control context, the last one wins.
		/// </summary>
		private void StartModules()
		{
			ControlContext initialControlContext = null;

			foreach (var module in this.Modules)
			{
				var startup = module.GetStartup(this.Services);

				this._modelProcessingService.ProcessInitialModels(startup.InitialModels);
				initialControlContext = startup.InitialControlContext ?? initialControlContext;
			}

			if (initialControlContext is not null)
				this._controlService.SetControlContext(initialControlContext);
		}

		/// <inheritdoc />
		protected override void Update(GameTime gameTime)
		{
			var controlState = this._controlService.ControlState;

			if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.OemTilde))
				this.Exit();

			if (true == controlState.FreshPressedKeys.Any(e => e == Keys.F1))
			{
				_ = this._gameStateService.CheckGameStateFlagValue(DebugConstants.DEBUG_FLAG_NAME, out var currentValue);
				_ = this._gameStateService.ChangeGameStateFlagState(DebugConstants.DEBUG_FLAG_NAME, false == currentValue);
			}

			base.Update(gameTime);
		}

		/// <inheritdoc />
		protected override void Draw(GameTime gameTime)
		{
			base.Draw(gameTime);
		}
	}
}
