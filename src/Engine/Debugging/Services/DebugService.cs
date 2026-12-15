using Engine.Core.Fonts.Services.Contracts;
using Engine.Core.State.Contracts;
using Engine.Debugging.Constants;
using Engine.Debugging.Models;
using Engine.Debugging.Services.Contracts;
using Engine.DiskModels.Physics;
using Engine.Physics.Services.Contracts;
using Engine.RunTime.Services.Contracts;

namespace Engine.Debugging.Services
{
	/// <summary>
	/// Represents a debug service.
	/// </summary>
	/// <param name="runtimeDrawService">The runtime draw service.</param>
	/// <param name="runtimeOverlaidDrawService">The runtime overlaid draw service.</param>
	/// <param name="runtimeUpdateService">The runtime update service.</param>
	/// <param name="gameStateService">The game state service.</param>
	/// <param name="fontService">The font service.</param>
	/// <param name="positionService">The position service.</param>
	/// <param name="startInDebugMode">A value indicating whether debug mode is on when the game starts.</param>
	public sealed class DebugService(IRuntimeDrawService runtimeDrawService, IRuntimeOverlaidDrawService runtimeOverlaidDrawService, IRuntimeUpdateService runtimeUpdateService, IGameStateService gameStateService, IFontService fontService, IPositionService positionService, bool startInDebugMode) : IDebugService
	{
		private readonly IRuntimeDrawService _runtimeDrawService = runtimeDrawService;
		private readonly IRuntimeOverlaidDrawService _runtimeOverlaidDrawService = runtimeOverlaidDrawService;
		private readonly IRuntimeUpdateService _runtimeUpdateService = runtimeUpdateService;
		private readonly IGameStateService _gameStateService = gameStateService;
		private readonly IFontService _fontService = fontService;
		private readonly IPositionService _positionService = positionService;
		private readonly bool _startInDebugMode = startInDebugMode;

		/// <summary>
		/// Gets or sets a value indicating whether the performance counters are active.
		/// </summary>
		private bool PerformanceCountersActive { get; set; } = false;

		/// <summary>
		/// Gets or sets the FPS counter;
		/// </summary>
		private FpsCounter FpsCounter { get; set; }

		/// <summary>
		/// Gets or sets TPS counter.
		/// </summary>
		private TpsCounter TpsCounter { get; set; }

		/// <summary>
		/// Gets or sets the debug draw runtime.
		/// </summary>
		public DebugDrawRuntime DebugDrawRuntime { get; private set; }

		/// <summary>
		/// Gets or sets the debug overlaid draw runtime.
		/// </summary>
		public DebugOverlaidDrawRuntime DebugOverlaidDrawRuntime { get; private set; }

		/// <summary>
		/// Gets or sets the debug update runtime.
		/// </summary>
		public DebugUpdateRuntime DebugUpdateRuntime { get; private set; }

		/// <summary>
		/// Creates the debug flag with its starting value and adds the debug runtimes.
		/// </summary>
		/// <remarks>
		/// The flag is created while configuring, so it exists before any content loads or module starts and anything that reads
		/// it sees the starting value.
		/// </remarks>
		public void ConfigureService()
		{
			_ = this._gameStateService.CreateGameStateFlag(DebugConstants.DEBUG_FLAG_NAME, this._startInDebugMode);

			this.DebugDrawRuntime = new DebugDrawRuntime
			{
				DrawLayer = DebugConstants.DEBUG_DRAW_LAYER
			};
			this.DebugOverlaidDrawRuntime = new DebugOverlaidDrawRuntime
			{
				DrawLayer = DebugConstants.DEBUG_DRAW_LAYER
			};
			this.DebugUpdateRuntime = new DebugUpdateRuntime
			{
				UpdateOrder = DebugConstants.DEBUG_UPDATE_ORDER
			};
			this._runtimeDrawService.AddDrawable(this.DebugDrawRuntime);
			this._runtimeOverlaidDrawService.AddDrawable(this.DebugOverlaidDrawRuntime);
			this._runtimeUpdateService.AddUpdateable(this.DebugUpdateRuntime);
			this._gameStateService.SubscribeToFlag(DebugConstants.DEBUG_FLAG_NAME, this.DebugFlagSubscription);
		}

		/// <summary>
		/// Does the post load initialization.
		/// </summary>
		public void PostLoadInitialize()
		{
			var spriteFont = this._fontService.DebugSpriteFont;

			if (spriteFont is null)
				return;

			var fpsPositionModel = new PositionModel
			{
				X = 5,
				Y = 0,
			};
			var fpsPosition = this._positionService.GetPositionFromModel(fpsPositionModel);
			this.FpsCounter = new FpsCounter
			{
				DrawLayer = DebugConstants.DEBUG_DRAW_LAYER,
				LastFrameTime = null,
				Font = spriteFont,
				Position = fpsPosition
			};
			var tpsPositionModel = new PositionModel
			{
				X = 5,
				Y = 0,
			};
			var tpsPosition = this._positionService.GetPositionFromModel(tpsPositionModel);
			this.TpsCounter = new TpsCounter
			{
				DrawLayer = DebugConstants.DEBUG_DRAW_LAYER,
				UpdateOrder = DebugConstants.DEBUG_UPDATE_ORDER,
				Font = spriteFont,
				LastTickTime = null,
				Position = tpsPosition
			};

			if (true == this._gameStateService.CheckGameStateFlagValue(DebugConstants.DEBUG_FLAG_NAME, out var debugModeActive))
				this.SetPerformanceRateCounterEnabled(debugModeActive);
		}

		/// <summary>
		/// The debug flag subscription.
		/// </summary>
		/// <param name="flagValue">The flag value.</param>
		private void DebugFlagSubscription(bool flagValue)
		{
			this.SetPerformanceRateCounterEnabled(flagValue);
		}

		/// <summary>
		/// Sets the performance rate counter activity.
		/// </summary>
		/// <param name="enable">A value indicating whether to enable the performance counters.</param>
		public void SetPerformanceRateCounterEnabled(bool enable)
		{
			if (enable == this.PerformanceCountersActive)
				return;

			if (false == this.PerformanceCountersActive)
			{
				this.DebugOverlaidDrawRuntime.AddDrawable(this.FpsCounter);
				this.DebugOverlaidDrawRuntime.AddDrawable(this.TpsCounter);
				this.DebugUpdateRuntime.AddUpdateable(this.TpsCounter);
			}
			else
			{
				this.DebugOverlaidDrawRuntime.RemoveDrawable(this.FpsCounter);
				this.DebugOverlaidDrawRuntime.RemoveDrawable(this.TpsCounter);
				this.DebugUpdateRuntime.RemoveUpdateable(this.TpsCounter);
			}

			this.PerformanceCountersActive = enable;
		}
	}
}
