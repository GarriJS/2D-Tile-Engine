using Engine.Core.Fonts.Services.Contracts;
using Engine.Core.State.Contracts;
using Engine.Debugging.Models;
using Engine.Debugging.Services.Contracts;
using Engine.DiskModels.Physics;
using Engine.Physics.Services.Contracts;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;

namespace Engine.Debugging.Services
{
	/// <summary>
	/// Represents a debug service.
	/// </summary>
	/// <remarks>
	/// Initializes a new instance of the debug service.
	/// </remarks>
	/// <param name="runtimeDrawService">The runtime draw service.</param>
	/// <param name="runtimeOverlaidDrawService">The runtime overlaid draw service.</param>
	/// <param name="runtimeUpdateService">The runtime update service.</param>
	/// <param name="gameStateService">The game state service.</param>
	/// <param name="fontService">The font service.</param>
	/// <param name="positionService">The position service.</param>
	sealed public class DebugService(IRuntimeDrawService runtimeDrawService, IRuntimeOverlaidDrawService runtimeOverlaidDrawService, IRuntimeUpdateService runtimeUpdateService, IGameStateService gameStateService, IFontService fontService, IPositionService positionService) : IDebugService
	{
		readonly private IRuntimeDrawService _runtimeDrawService = runtimeDrawService;
		readonly private IRuntimeOverlaidDrawService _runtimeOverlaidDrawService = runtimeOverlaidDrawService;
		readonly private IRuntimeUpdateService _runtimeUpdateService = runtimeUpdateService;
		readonly private IGameStateService _gameStateService = gameStateService;
		readonly private IFontService _fontService = fontService;
		readonly private IPositionService _positionService = positionService;

		/// <summary>
		/// The debug flag name. TODO find a proper place.
		/// </summary>
		static readonly public string DebugFlagName = "DebugModeActive";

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
		/// Configures the service.
		/// </summary>
		public void ConfigureService()
		{
			this.DebugDrawRuntime = new DebugDrawRuntime 
			{
				DrawLayer = IDebugService.DebugDrawLayer
			};
			this.DebugOverlaidDrawRuntime = new DebugOverlaidDrawRuntime
			{
				DrawLayer = IDebugService.DebugDrawLayer
			};
			this.DebugUpdateRuntime = new DebugUpdateRuntime
			{
				UpdateOrder = IDebugService.DebugUpdateOrder
			};
			this._runtimeDrawService.AddDrawable(this.DebugDrawRuntime);
			this._runtimeOverlaidDrawService.AddDrawable(this.DebugOverlaidDrawRuntime);
			this._runtimeUpdateService.AddUpdateable(this.DebugUpdateRuntime);
			this._gameStateService.SubscribeToFlag(DebugFlagName, this.DebugFlagSubscription);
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
				DrawLayer = IDebugService.DebugDrawLayer,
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
				DrawLayer = IDebugService.DebugDrawLayer,
				UpdateOrder = IDebugService.DebugUpdateOrder,
				Font = spriteFont,
				LastTickTime = null,
				Position = tpsPosition
			};

			if (true == this._gameStateService.CheckGameStateFlagValue(DebugService.DebugFlagName, out var debugModeActive))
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
