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

		/// <inheritdoc />
		public bool IsDebugMode { get; private set; } = false;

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
			// One line of the font down, so the counters never overlap whatever the font's size.
			var tpsPositionModel = new PositionModel
			{
				X = fpsPositionModel.X,
				Y = fpsPositionModel.Y + spriteFont.LineSpacing,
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
