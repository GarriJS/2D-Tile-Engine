using Engine.Core.Fonts.Services.Contracts;
using Engine.Core.State.Contracts;
using Engine.Debugging.Constants;
using Engine.Debugging.Models;
using Engine.Debugging.Services.Contracts;
using Engine.DiskModels.Physics;
using Engine.Physics.Positions.Services.Contracts;
using Engine.RunTime.Services.Contracts;

namespace Engine.Debugging.Services
{
	/// <summary>
	/// Represents a debug service.
	/// </summary>
	/// <param name="runtimeWorldDrawService">The runtime world draw service.</param>
	/// <param name="runtimeOverlaidDrawService">The runtime overlaid draw service.</param>
	/// <param name="runtimeUpdateService">The runtime update service.</param>
	/// <param name="gameStateService">The game state service.</param>
	/// <param name="fontService">The font service.</param>
	/// <param name="positionService">The position service.</param>
	/// <param name="startInDebugMode">A value indicating whether debug mode is on when the game starts.</param>
	public sealed class DebugService(IRuntimeWorldDrawService runtimeWorldDrawService, IRuntimeOverlaidDrawService runtimeOverlaidDrawService, IRuntimeUpdateService runtimeUpdateService, IGameStateService gameStateService, IFontService fontService, IPositionService positionService, bool startInDebugMode) : IDebugService
	{
		private readonly IRuntimeWorldDrawService _runtimeWorldDrawService = runtimeWorldDrawService;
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
		/// Gets or sets the FPS counter, or null when there is no debug font.
		/// </summary>
		private FpsCounter? FpsCounter { get; set; }

		/// <summary>
		/// Gets or sets the TPS counter, or null when there is no debug font.
		/// </summary>
		private TpsCounter? TpsCounter { get; set; }

		/// <inheritdoc />
		public DebugDrawRuntime DebugDrawRuntime { get; private set; } = null!;

		/// <inheritdoc />
		public DebugDrawRuntime DebugOverlaidDrawRuntime { get; private set; } = null!;

		/// <inheritdoc />
		public DebugUpdateRuntime DebugUpdateRuntime { get; private set; } = null!;

		/// <inheritdoc />
		/// <remarks>
		/// Creates the debug flag with its starting value and adds the debug runtimes. The flag is created while configuring, so
		/// it exists before any content loads or module starts and anything that reads it sees the starting value.
		/// </remarks>
		public void ConfigureService()
		{
			_ = this._gameStateService.CreateGameStateFlag(DebugConstants.DEBUG_FLAG_NAME, this._startInDebugMode);

			this.DebugDrawRuntime = new DebugDrawRuntime
			{
				DrawLayer = DebugConstants.DEBUG_DRAW_LAYER
			};
			this.DebugOverlaidDrawRuntime = new DebugDrawRuntime
			{
				DrawLayer = DebugConstants.DEBUG_DRAW_LAYER
			};
			this.DebugUpdateRuntime = new DebugUpdateRuntime
			{
				UpdateOrder = DebugConstants.DEBUG_UPDATE_ORDER
			};
			this._runtimeWorldDrawService.AddDrawable(this.DebugDrawRuntime);
			this._runtimeOverlaidDrawService.AddDrawable(this.DebugOverlaidDrawRuntime);
			this._runtimeUpdateService.AddUpdateable(this.DebugUpdateRuntime);
			this._gameStateService.SubscribeToFlag(DebugConstants.DEBUG_FLAG_NAME, this.DebugFlagSubscription);
		}

		/// <inheritdoc />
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
				RateMeter = new RateMeter
				{
					GetMilliseconds = RateMeter.GetRealMilliseconds,
				},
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
				RateMeter = new RateMeter
				{
					GetMilliseconds = RateMeter.GetRealMilliseconds,
				},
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

		/// <inheritdoc />
		public void SetPerformanceRateCounterEnabled(bool enable)
		{
			if (enable == this.PerformanceCountersActive)
				return;

			// Without a debug font there are no counters to show.
			if ((this.FpsCounter is null) ||
				(this.TpsCounter is null))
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
