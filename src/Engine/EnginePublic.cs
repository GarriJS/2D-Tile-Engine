using Engine.Core.Initialization.Models;
using Engine.Core.Modules.Contracts;
using Engine.DiskModels;
using Microsoft.Xna.Framework;
using System;

namespace Engine
{
	/// <summary>
	/// Represent a engine.
	/// </summary>
	public partial class Engine
	{
		/// <summary>
		/// Gets or sets a value describing whether the engine should launch in debug mode.
		/// </summary>
		public bool InDebugMode { get; set; }

		/// <summary>
		/// Gets or sets the debug sprite font name.
		/// </summary>
		public string DebugSpriteFontName { get; set; }

		/// <summary>
		/// Gets the disk model type resolver.
		/// </summary>
		public DiskModelTypeResolver DiskModelTypeResolver { get; } = new();

		/// <summary>
		/// Gets the graphics device manager.
		/// </summary>
		public GraphicsDeviceManager Graphics { get; }

		/// <summary>
		/// Initializes a new instance of the engine.
		/// </summary>
		public Engine()
		{
			this.Graphics = new GraphicsDeviceManager(this);
			this.Content.RootDirectory = "Content";
			this.Window.AllowUserResizing = true;
			this.IsMouseVisible = false;
			this.DiskModelTypeResolver.RegisterAssembly(typeof(BaseDiskModel).Assembly);
		}

		/// <summary>
		/// Sets the loading instructions.
		/// </summary>
		/// <param name="loadingInstructions">The loading instructions.</param>
		public void SetLoadingInstructions(LoadingInstructions loadingInstructions)
		{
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
