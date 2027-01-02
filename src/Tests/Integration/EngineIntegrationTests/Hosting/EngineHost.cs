using Engine.Core.Assets.Enums;
using Engine.Core.Initialization.Models;
using Engine.Core.Settings.Models;
using Engine.Debugging.Enums;
using Engine.Screens.Enums;
using Microsoft.Xna.Framework;
using System.Collections.Concurrent;
using System.Reflection;
using System.Runtime.ExceptionServices;

namespace EngineIntegrationTests.Hosting
{
	/// <summary>
	/// Runs one real engine, with a real window and graphics device, for the whole test run.
	/// </summary>
	/// <remarks>
	/// The window and its graphics context belong to the thread that created them, and xunit may run each test on a different
	/// thread, so the engine lives on a thread of its own and tests hand it work through <see cref="Invoke{T}"/>. Only one
	/// engine is created: opening and closing many windows from test threads has crashed the test host before. When no
	/// graphics device can be created, such as on a machine with no graphics driver, <see cref="IsAvailable"/> is false and
	/// the tests skip.
	/// </remarks>
	public sealed class EngineHost : IDisposable
	{
		/// <summary>
		/// The width of the window, in pixels.
		/// </summary>
		public const int WindowWidth = 320;

		/// <summary>
		/// The height of the window, in pixels.
		/// </summary>
		public const int WindowHeight = 180;

		/// <summary>
		/// The environment variable that, when <c>1</c>, makes a test fail rather than skip when the engine did not start.
		/// </summary>
		public const string RequireGraphicsDeviceVariable = "ENGINE_REQUIRE_GRAPHICS_DEVICE";

		/// <summary>
		/// How long to wait for the engine thread to finish when the host is disposed.
		/// </summary>
		private static readonly TimeSpan ShutdownTimeout = TimeSpan.FromSeconds(10);

		/// <summary>
		/// MonoGame's internal step that runs the graphics work other threads queued for the main thread, such as creating a
		/// texture a worker loaded.
		/// </summary>
		/// <remarks>
		/// <see cref="Game.Run()"/> calls it every loop, but <see cref="Game.RunOneFrame"/>, which the host runs frames with, does
		/// not. Without it a worker thread loading a texture would wait forever. It is internal, so it is found by reflection,
		/// and a MonoGame version without it fails every test here rather than hanging one.
		/// </remarks>
		private static readonly MethodInfo RunQueuedGraphicsWorkMethod = typeof(Game).Assembly.GetType("Microsoft.Xna.Framework.Threading")?.GetMethod("Run", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
			?? throw new InvalidOperationException("MonoGame has no Threading.Run, which the host calls after each frame to hand worker threads' graphics work to the main thread.");

		/// <summary>
		/// The work queued for the engine thread, in order.
		/// </summary>
		private readonly BlockingCollection<Action> _work = new();

		/// <summary>
		/// The thread the engine is created, run and disposed on.
		/// </summary>
		private readonly Thread _thread;

		/// <summary>
		/// The engine, or null when it could not start.
		/// </summary>
		private Engine.Engine? _engine;

		/// <summary>
		/// Gets the module the engine runs, which records start-up.
		/// </summary>
		public RecordingModule Module { get; } = new();

		/// <summary>
		/// Gets why the engine could not start, or null when it started.
		/// </summary>
		public string? UnavailableReason { get; private set; }

		/// <summary>
		/// Gets a value indicating whether the engine started with a graphics device.
		/// </summary>
		public bool IsAvailable { get => this.UnavailableReason is null; }

		/// <summary>
		/// Gets how many frames the engine has run, including the one that started it.
		/// </summary>
		public int FramesRun { get; private set; }

		/// <summary>
		/// Starts the engine thread, and waits until the engine has run its first frame or failed to start.
		/// </summary>
		public EngineHost()
		{
			using var startedSignal = new ManualResetEventSlim();
			this._thread = new Thread(this.RunEngineThread)
			{
				IsBackground = true,
				Name = "Engine host",
			};
			this._thread.Start(startedSignal);
			startedSignal.Wait();
		}

		/// <summary>
		/// Skips the calling test when the engine did not start, such as on a machine with no graphics device. Call it first in
		/// every test.
		/// </summary>
		/// <remarks>
		/// Where a graphics device is expected, such as in CI, set <see cref="RequireGraphicsDeviceVariable"/> to <c>1</c> and
		/// the test fails instead, so a broken graphics set-up can't pass quietly as skipped tests.
		/// </remarks>
		/// <exception cref="InvalidOperationException">Thrown when the engine did not start and a graphics device is required.</exception>
		public void SkipIfUnavailable()
		{
			if (true == this.IsAvailable)
				return;

			if ("1" == Environment.GetEnvironmentVariable(RequireGraphicsDeviceVariable))
				throw new InvalidOperationException($"{RequireGraphicsDeviceVariable} is 1, but the engine did not start: {this.UnavailableReason}");

			Skip.If(true, this.UnavailableReason);
		}

		/// <summary>
		/// Runs the work on the engine thread, with the engine, and waits for it.
		/// </summary>
		/// <typeparam name="T">The type of the work's result.</typeparam>
		/// <param name="work">The work.</param>
		/// <returns>The work's result.</returns>
		/// <exception cref="InvalidOperationException">Thrown when the engine did not start.</exception>
		public T Invoke<T>(Func<Engine.Engine, T> work)
		{
			if ((false == this.IsAvailable) ||
				(this._engine is null))
				throw new InvalidOperationException($"The engine did not start: {this.UnavailableReason}");

			var engine = this._engine;
			var completion = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
			this._work.Add(() => RunWork(engine, work, completion));

			try
			{
				var result = completion.Task.GetAwaiter().GetResult();

				return result;
			}
			catch (Exception ex)
			{
				// Rethrown with its own stack, so a failed assertion inside the work reads as it would in the test.
				ExceptionDispatchInfo.Capture(ex).Throw();

				throw;
			}
		}

		/// <summary>
		/// Runs the work on the engine thread, with the engine, and waits for it.
		/// </summary>
		/// <param name="work">The work.</param>
		/// <exception cref="InvalidOperationException">Thrown when the engine did not start.</exception>
		public void Invoke(Action<Engine.Engine> work)
		{
			_ = this.Invoke(engine =>
			{
				work(engine);

				return true;
			});
		}

		/// <summary>
		/// Runs frames of the engine: one update and one draw each.
		/// </summary>
		/// <param name="frameCount">How many frames to run.</param>
		/// <exception cref="InvalidOperationException">Thrown when the engine did not start.</exception>
		public void RunFrames(int frameCount)
		{
			this.Invoke(engine =>
			{
				for (var frame = 0; frame < frameCount; frame++)
					this.RunFrame(engine);
			});
		}

		/// <summary>
		/// Runs one frame of the engine, then the graphics work other threads queued for the main thread, as
		/// <see cref="Game.Run()"/> does. Only call it from work given to <see cref="Invoke{T}"/>.
		/// </summary>
		/// <param name="engine">The engine.</param>
		public void RunFrame(Engine.Engine engine)
		{
			engine.RunOneFrame();
			_ = RunQueuedGraphicsWorkMethod.Invoke(null, null);
			this.FramesRun++;
		}

		/// <inheritdoc />
		/// <remarks>Disposes the engine on its own thread, then waits for the thread to finish.</remarks>
		public void Dispose()
		{
			this._work.CompleteAdding();
			_ = this._thread.Join(ShutdownTimeout);
			this._work.Dispose();
		}

		/// <summary>
		/// Creates and starts the engine, then runs queued work until the host is disposed, and disposes the engine.
		/// </summary>
		/// <param name="startedSignal">The signal set once the engine has started or failed to.</param>
		private void RunEngineThread(object? startedSignal)
		{
			try
			{
				this._engine = this.StartEngine();
			}
			catch (Exception ex)
			{
				this.UnavailableReason = ex.ToString();
			}
			finally
			{
				((ManualResetEventSlim)startedSignal!).Set();
			}

			foreach (var work in this._work.GetConsumingEnumerable())
				work();

			this._engine?.Dispose();
		}

		/// <summary>
		/// Creates the engine with the recording module and no content, and runs its first frame, which starts it.
		/// </summary>
		/// <returns>The started engine.</returns>
		/// <exception cref="InvalidOperationException">Thrown when the engine has no graphics device after starting.</exception>
		private Engine.Engine StartEngine()
		{
			var settings = CreateSettings();
			var engine = new Engine.Engine(settings)
			{
				// Frames run as fast as they can, so tests and measurements never wait on the clock or the screen.
				IsFixedTimeStep = false,
				InactiveSleepTime = TimeSpan.Zero,
			};
			engine.Graphics.SynchronizeWithVerticalRetrace = false;
			var loadingInstructions = new LoadingInstructions
			{
				ContentManagers = [],
				Linkages = [],
			};
			engine.SetLoadingInstructions(loadingInstructions);
			engine.AddModule(this.Module);
			this.RunFrame(engine);

			if (engine.GraphicsDevice is null)
			{
				engine.Dispose();

				throw new InvalidOperationException("The engine started without a graphics device.");
			}

			return engine;
		}

		/// <summary>
		/// Creates the settings of the test engine: a small window, no quit or debug keys, no log file, and the test font as the
		/// debug font so the debug counters exist.
		/// </summary>
		/// <returns>The settings.</returns>
		private static EngineSettings CreateSettings()
		{
			var result = new EngineSettings
			{
				WindowWidth = WindowWidth,
				WindowHeight = WindowHeight,
				BackgroundColor = Color.Black,
				AllowWindowResizing = false,
				ShowSystemCursor = true,
				QuitKey = null,
				QuitButton = null,
				DebugToggleKey = null,
				StartInDebugMode = false,
				DebugSpriteFontName = IntegrationFont.Name,
				LogDirectory = null,
				MinimumLogLevel = LogLevel.Warn,
				// The worker, as RunFrame hands its graphics work to the main thread, so the tests cover the harder mode.
				AssetLoadingMode = AssetLoadingMode.WorkerThread,
				GameResolution = null,
				ResolutionScaling = ResolutionScaling.WholeNumber,
				CollisionRuleName = null,
			};

			return result;
		}

		/// <summary>
		/// Runs the work and hands its result, or its exception, to the completion.
		/// </summary>
		/// <typeparam name="T">The type of the work's result.</typeparam>
		/// <param name="engine">The engine.</param>
		/// <param name="work">The work.</param>
		/// <param name="completion">The completion the test thread waits on.</param>
		private static void RunWork<T>(Engine.Engine engine, Func<Engine.Engine, T> work, TaskCompletionSource<T> completion)
		{
			try
			{
				var result = work(engine);
				completion.SetResult(result);
			}
			catch (Exception ex)
			{
				completion.SetException(ex);
			}
		}
	}
}
