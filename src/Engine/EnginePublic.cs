using Engine.Core.Initialization.Models;
using Engine.Core.Modules.Contracts;
using Engine.Core.Settings.Models;
using Engine.DiskModels;
using Microsoft.Xna.Framework;
using System;

namespace Engine
{
	/// <summary>
	/// Represents the engine, which starts the services of the engine and of each module and runs the game loop.
	/// </summary>
	public partial class Engine
	{
		/// <summary>
		/// Gets the settings the game chose for the engine.
		/// </summary>
		public EngineSettings Settings { get; }

		/// <summary>
		/// Gets the disk model type resolver.
		/// </summary>
		public DiskModelTypeResolver DiskModelTypeResolver { get; } = new();

		/// <summary>
		/// Gets the graphics device manager.
		/// </summary>
		public GraphicsDeviceManager Graphics { get; }

		/// <summary>
		/// Creates the engine with the settings the game chose.
		/// </summary>
		/// <param name="settings">The engine settings.</param>
		public Engine(EngineSettings settings)
		{
			ArgumentNullException.ThrowIfNull(settings);

			this.Settings = settings;
			this.Graphics = new GraphicsDeviceManager(this);
			this.Content.RootDirectory = "Content";
			this.Window.AllowUserResizing = settings.AllowWindowResizing;
			this.IsMouseVisible = settings.ShowSystemCursor;
			this.DiskModelTypeResolver.RegisterAssembly(typeof(BaseDiskModel).Assembly);
		}

		/// <summary>
		/// Sets the loading instructions. They must be set before the engine runs, and they are set here rather than in the
		/// constructor because building them needs <see cref="Graphics"/>.
		/// </summary>
		/// <param name="loadingInstructions">The loading instructions.</param>
		public void SetLoadingInstructions(LoadingInstructions loadingInstructions)
		{
			ArgumentNullException.ThrowIfNull(loadingInstructions);

			this.LoadingInstructions = loadingInstructions;
		}

		/// <summary>
		/// Adds a module. Modules are added in layer order, each after the modules it depends on.
		/// </summary>
		/// <param name="module">The module.</param>
		public void AddModule(IEngineModule module)
		{
			ArgumentNullException.ThrowIfNull(module);

			this.Modules.Add(module);
		}
	}
}
