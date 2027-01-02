using Engine.Core.Fonts.Services.Contracts;
using Engine.Debugging.Constants;
using Engine.Debugging.Models;
using Engine.Debugging.Services.Contracts;
using Engine.DiskModels.Physics;
using Engine.Physics.Positions.Services.Contracts;
using Engine.RunTime.Services.Contracts;

namespace Engine.Debugging.Services
{
	/// <summary>
	/// Adds the debug runtimes to the draw and update loops while debug mode is on, and removes them when it goes off.
	/// </summary>
	/// <param name="runtimeWorldDrawService">The runtime world draw service.</param>
	/// <param name="runtimeOverlaidDrawService">The runtime overlaid draw service.</param>
	/// <param name="runtimeUpdateService">The runtime update service.</param>
	/// <param name="fontService">The font service.</param>
	/// <param name="positionService">The position service.</param>
	/// <param name="startInDebugMode">A value indicating whether debug mode is on when the game starts.</param>
	public sealed class DebugService(IRuntimeWorldDrawService runtimeWorldDrawService, IRuntimeOverlaidDrawService runtimeOverlaidDrawService, IRuntimeUpdateService runtimeUpdateService, IFontService fontService, IPositionService positionService, bool startInDebugMode) : IDebugService
	{
		private readonly IRuntimeWorldDrawService _runtimeWorldDrawService = runtimeWorldDrawService;
		private readonly IRuntimeOverlaidDrawService _runtimeOverlaidDrawService = runtimeOverlaidDrawService;
		private readonly IRuntimeUpdateService _runtimeUpdateService = runtimeUpdateService;
		private readonly IFontService _fontService = fontService;
		private readonly IPositionService _positionService = positionService;
		private readonly bool _startInDebugMode = startInDebugMode;

		/// <summary>
		/// A value indicating whether the performance counters are active.
		/// </summary>
		private bool _performanceCountersActive;

		/// <summary>
		/// The FPS counter, or null when there is no debug font.
		/// </summary>
		private FpsCounter? _fpsCounter;

		/// <summary>
		/// The TPS counter, or null when there is no debug font.
		/// </summary>
		private TpsCounter? _tpsCounter;

		/// <inheritdoc />
		public bool IsDebugMode { get; private set; }

		/// <inheritdoc />
		public DebugDrawRuntime DebugDrawRuntime { get; private set; } = null!;

		/// <inheritdoc />
		public DebugDrawRuntime DebugOverlaidDrawRuntime { get; private set; } = null!;

		/// <inheritdoc />
		public DebugUpdateRuntime DebugUpdateRuntime { get; private set; } = null!;

		/// <inheritdoc />
		/// <remarks>
		/// Creates the debug runtimes and sets the starting debug mode, adding them only if debug mode starts on. This happens
		/// while configuring, so debug mode has its starting value before any content loads or module starts.
		/// </remarks>
		public void Configure()
		{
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
			this.SetDebugMode(this._startInDebugMode);
		}

		/// <inheritdoc />
		public void Prepare()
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
			this._fpsCounter = new FpsCounter
			{
				DrawLayer = DebugConstants.DEBUG_DRAW_LAYER,
				RateMeter = new RateMeter
				{
					GetMilliseconds = RateMeter.GetRealMilliseconds,
				},
				Font = spriteFont,
				Position = fpsPosition
			};
			// One line of the font down, so the counters never overlap whatever the font's size.
			var tpsPositionModel = new PositionModel
			{
				X = fpsPositionModel.X,
				Y = fpsPositionModel.Y + spriteFont.LineSpacing,
			};
			var tpsPosition = this._positionService.GetPositionFromModel(tpsPositionModel);
			this._tpsCounter = new TpsCounter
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

			this.SetPerformanceRateCounterEnabled(true);
		}

		/// <inheritdoc />
		/// <remarks>Adds the debug runtimes to the draw and update services, or removes them.</remarks>
		public void SetDebugMode(bool isDebugMode)
		{
			if (isDebugMode == this.IsDebugMode)
				return;

			if (true == isDebugMode)
			{
				this._runtimeWorldDrawService.AddDrawable(this.DebugDrawRuntime);
				this._runtimeOverlaidDrawService.AddDrawable(this.DebugOverlaidDrawRuntime);
				this._runtimeUpdateService.AddUpdateable(this.DebugUpdateRuntime);
			}
			else
			{
				this._runtimeWorldDrawService.RemoveDrawable(this.DebugDrawRuntime);
				this._runtimeOverlaidDrawService.RemoveDrawable(this.DebugOverlaidDrawRuntime);
				this._runtimeUpdateService.RemoveUpdateable(this.DebugUpdateRuntime);
			}

			this.IsDebugMode = isDebugMode;
		}

		/// <inheritdoc />
		public void SetPerformanceRateCounterEnabled(bool enable)
		{
			if (enable == this._performanceCountersActive)
				return;

			// Without a debug font there are no counters to show.
			if ((this._fpsCounter is null) ||
				(this._tpsCounter is null))
				return;

			if (false == this._performanceCountersActive)
			{
				this.DebugOverlaidDrawRuntime.AddDrawable(this._fpsCounter);
				this.DebugOverlaidDrawRuntime.AddDrawable(this._tpsCounter);
				this.DebugUpdateRuntime.AddUpdateable(this._tpsCounter);
			}
			else
			{
				this.DebugOverlaidDrawRuntime.RemoveDrawable(this._fpsCounter);
				this.DebugOverlaidDrawRuntime.RemoveDrawable(this._tpsCounter);
				this.DebugUpdateRuntime.RemoveUpdateable(this._tpsCounter);
			}

			this._performanceCountersActive = enable;
		}
	}
}
