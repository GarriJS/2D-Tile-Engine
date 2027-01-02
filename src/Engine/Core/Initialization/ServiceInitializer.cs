using Engine.Audio.Services;
using Engine.Audio.Services.Contracts;
using Engine.Cameras.Managers;
using Engine.Cameras.Models;
using Engine.Cameras.Services.Contracts;
using Engine.Controls.Managers;
using Engine.Controls.Services;
using Engine.Controls.Services.Contracts;
using Engine.Core.Assets.Managers;
using Engine.Core.Assets.Services;
using Engine.Core.Assets.Services.Contracts;
using Engine.Core.Contracts;
using Engine.Core.Files.Services;
using Engine.Core.Files.Services.Contracts;
using Engine.Core.Fonts.Services;
using Engine.Core.Fonts.Services.Contracts;
using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Services;
using Engine.Core.Initialization.Services.Contracts;
using Engine.Core.Textures.Services;
using Engine.Core.Textures.Services.Contracts;
using Engine.Debugging.Services;
using Engine.Debugging.Services.Contracts;
using Engine.DiskModels;
using Engine.Graphics.Services;
using Engine.Graphics.Services.Contracts;
using Engine.Monogame;
using Engine.Physics.Areas.Services;
using Engine.Physics.Areas.Services.Contracts;
using Engine.Physics.Collisions.Services;
using Engine.Physics.Collisions.Services.Contracts;
using Engine.Physics.Positions.Services;
using Engine.Physics.Positions.Services.Contracts;
using Engine.RunTime.Managers;
using Engine.RunTime.Models;
using Engine.RunTime.Services;
using Engine.RunTime.Services.Contracts;
using Engine.Screens.Services;
using Engine.Screens.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;

namespace Engine.Core.Initialization
{
	/// <summary>
	/// Builds the engine's services and registers each layer's services with the engine, its game components and the
	/// lifecycle phases. It is the engine's composition root.
	/// </summary>
	internal static class ServiceInitializer
	{
		/// <summary>
		/// Starts the engine services.
		/// </summary>
		/// <param name="engine">The engine.</param>
		/// <param name="loadingInstructions">The loading instructions.</param>
		internal static void StartEngineServices(Engine engine, LoadingInstructions loadingInstructions)
		{
			var serviceContractPairs = GetEngineServiceContractPairs(engine, loadingInstructions);

			StartServices(engine, serviceContractPairs);
		}

		/// <summary>
		/// Starts the services of one layer, registering each with the engine and with the lifecycle phases it takes part in.
		/// </summary>
		/// <remarks>
		/// Within the layer, the phases run each service before the services it depends on (see
		/// <see cref="ServiceLifecycleOrder"/>), so a service that relies on one of them having finished a phase fails at once.
		/// </remarks>
		/// <param name="engine">The engine.</param>
		/// <param name="serviceContractPairs">The service contract pairs of the layer.</param>
		/// <exception cref="InvalidOperationException">Thrown when a service cannot be registered.</exception>
		internal static void StartServices(Engine engine, (Type type, object provider)[]? serviceContractPairs)
		{
			foreach (var (type, provider) in serviceContractPairs ?? [])
			{
				try
				{
					engine.Services.AddService(type, provider);

					if (provider is GameComponent gameComponent)
						engine.Components.Add(gameComponent);
				}
				catch (Exception ex)
				{
					throw new InvalidOperationException($"Service initialization failed for {type}: {ex.Message}", ex);
				}
			}

			var lifecycleOrder = ServiceLifecycleOrder.GetDependentsFirst(serviceContractPairs);
			var disposables = new List<IDisposable>();

			foreach (var provider in lifecycleOrder)
			{
				if (provider is IConfigure configurable)
					engine.Configurables.Add(configurable);

				if (provider is ILoadContent loadable)
					engine.Loadables.Add(loadable);

				if (provider is IPrepare preparable)
					engine.Preparables.Add(preparable);

				// MonoGame disposes the game components and the content manager itself.
				if ((provider is IDisposable disposable) &&
					(provider is not GameComponent) &&
					(provider is not ContentManager))
					disposables.Add(disposable);
			}

			// Later layers use earlier ones, so each layer goes in front of the layers before it and is disposed first.
			engine.Disposables.InsertRange(0, disposables);
		}

		/// <summary>
		/// Gets the service contract pairs.
		/// </summary>
		/// <param name="engine">The engine.</param>
		/// <param name="loadingInstructions">The loading instructions.</param>
		/// <returns>The service contract pairs.</returns>
		private static (Type type, object provider)[] GetEngineServiceContractPairs(Engine engine, LoadingInstructions loadingInstructions)
		{
			// Services registered by earlier layers
			var graphicsDeviceService = engine.Services.GetRequiredService<IGraphicsDeviceService>();

			// Built in dependency order
			var loggingService = new LoggingService(engine.Settings.LogDirectory, engine.Settings.MinimumLogLevel);
			var assetLoadingService = new AssetLoadingManager(engine, loggingService, engine.Settings.AssetLoadingMode);
			var assetService = new AssetService(loggingService, assetLoadingService);
			var fontService = new FontService(assetService, loggingService, engine.Settings.DebugSpriteFontName);
			var drawingService = new DrawingService(graphicsDeviceService);
			var writingService = new WritingService(drawingService, fontService, loggingService);
			var screenService = new ScreenService(graphicsDeviceService, drawingService, engine.Settings.GameResolution, engine.Settings.ResolutionScaling);
			var drawContext = new DrawContext(drawingService, writingService, graphicsDeviceService);
			var runtimeUpdateService = new RuntimeUpdateManager(engine);
			var loadingInstructionsService = new LoadingInstructionsService(loadingInstructions);
			var jsonService = new JsonService();
			var actionControlService = new ActionControlService(jsonService, loadingInstructionsService, loggingService);
			var controlService = new ControlManager(engine, actionControlService, screenService);
			var camera = CreateCamera(engine);
			var cameraService = new CameraManager(engine, screenService, controlService, loggingService, camera);
			var runtimeWorldDrawService = new RuntimeWorldDrawManager(engine, drawContext, cameraService);
			var runtimeOverlaidDrawService = new RuntimeOverlaidDrawManager(engine, drawContext);
			var modelProcessingService = new ModelProcessingService(loggingService);
			var functionService = new FunctionService();
			var positionService = new PositionService();
			var randomService = new RandomService();
			var debugService = new DebugService(runtimeWorldDrawService, runtimeOverlaidDrawService, runtimeUpdateService, fontService, positionService, engine.Settings.StartInDebugMode);
			var textureService = new TextureService(assetService);
			var areaService = new AreaService(positionService, loggingService);
			var collisionService = new CollisionService(functionService, loggingService, engine.Settings.CollisionRuleName);
			var graphicService = new GraphicService(areaService, modelProcessingService, loggingService);
			var imageService = new ImageService(textureService, graphicService, loggingService);
			var animationService = new AnimationService(imageService, randomService, loggingService);
			var independentGraphicService = new IndependentGraphicService(positionService, graphicService, loggingService);
			var graphicTextService = new GraphicTextService(fontService, loggingService);
			var soundService = new SoundService(assetService, randomService, loggingService);
			var audioService = new AudioService(loggingService);

			// The lifecycle phases run each service before the ones it depends on, whatever the order here (see IConfigure)
			(Type type, object provider)[] pairs =
			[
				(typeof(ContentManager), engine.Content),
				(typeof(ILoggingService), loggingService),
				(typeof(IRuntimeUpdateService), runtimeUpdateService),
				(typeof(ICameraService), cameraService),
				(typeof(IRuntimeWorldDrawService), runtimeWorldDrawService),
				(typeof(IRuntimeOverlaidDrawService), runtimeOverlaidDrawService),
				(typeof(IControlService), controlService),
				(typeof(IFunctionService), functionService),
				(typeof(IJsonService), jsonService),
				(typeof(IAssetService), assetService),
				(typeof(IAssetLoadingService), assetLoadingService),
				(typeof(IDebugService), debugService),
				(typeof(ITextureService), textureService),
				(typeof(IActionControlService), actionControlService),
				(typeof(IFontService), fontService),
				(typeof(IDrawingService), drawingService),
				(typeof(IScreenService), screenService),
				(typeof(IWritingService), writingService),
				(typeof(DrawContext), drawContext),
				(typeof(IGraphicService), graphicService),
				(typeof(IImageService), imageService),
				(typeof(IIndependentGraphicService), independentGraphicService),
				(typeof(IGraphicTextService), graphicTextService),
				(typeof(IAnimationService), animationService),
				(typeof(ISoundService), soundService),
				(typeof(IAudioService), audioService),
				(typeof(IPositionService), positionService),
				(typeof(IAreaService), areaService),
				(typeof(ICollisionService), collisionService),
				(typeof(IRandomService), randomService),
				(typeof(ILoadingInstructionsService), loadingInstructionsService),
				(typeof(IModelProcessingService), modelProcessingService),
				(typeof(DiskModelTypeResolver), engine.DiskModelTypeResolver),
			];

			return pairs;
		}

		/// <summary>
		/// Creates the camera, looking at the window with the world's origin in the top left corner, so the world is drawn where
		/// it was before the camera moves.
		/// </summary>
		/// <param name="engine">The engine.</param>
		/// <returns>The camera.</returns>
		private static Camera CreateCamera(Engine engine)
		{
			var windowSize = new Vector2
			{
				X = engine.Settings.WindowWidth,
				Y = engine.Settings.WindowHeight,
			};
			var center = windowSize / 2;
			var result = new Camera
			{
				Position =
				{
					Coordinates = center,
				},
				Viewport =
				{
					Width = windowSize.X,
					Height = windowSize.Y,
				},
			};

			return result;
		}
	}
}
