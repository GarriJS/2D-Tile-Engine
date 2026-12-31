using Engine.Core.State.Contracts;
using Engine.Debugging.Constants;
using Engine.Debugging.Services.Contracts;
using Engine.Monogame;
using Engine.RunTime.Services.Contracts;
using EngineIntegrationTests.Hosting;
using Microsoft.Xna.Framework;
using System.Diagnostics;
using static EngineIntegrationTests.Hosting.IntegrationTestHelpers;

namespace EngineIntegrationTests.Debugging
{
	[Collection(EngineCollection.Name)]
	public sealed class DebugCountersTests(EngineHost engineHost)
	{
		/// <summary>
		/// How long frames run before the counters are drawn. Each counter shows a rate only once a second of real time has
		/// passed, so this is a little over a second.
		/// </summary>
		private static readonly TimeSpan RateWarmUp = TimeSpan.FromMilliseconds(1200);

		/// <summary>
		/// Where the FPS counter writes: its glyphs start 5 pixels from the left edge, at the top.
		/// </summary>
		private static readonly Point FpsGlyph = new(5, 0);

		/// <summary>
		/// Where the TPS counter writes: one line of the font below the FPS counter.
		/// </summary>
		private static readonly Point TpsGlyph = new(5, IntegrationFont.LineSpacing);

		[SkippableFact]
		public void DebugCounters_WriteTheFpsAndTps_InDebugMode_UntilTheyAreTurnedOff()
		{
			engineHost.SkipIfUnavailable();

			var (imageWithCounters, imageWithoutCounters) = engineHost.Invoke(e =>
			{
				var gameStateService = e.Services.GetRequiredService<IGameStateService>();
				var debugService = e.Services.GetRequiredService<IDebugService>();
				var overlaidDrawService = (IDrawable)e.Services.GetRequiredService<IRuntimeOverlaidDrawService>();
				_ = gameStateService.ChangeGameStateFlagState(DebugConstants.DEBUG_FLAG_NAME, true);

				try
				{
					// The FPS counter counts draws and the TPS counter counts updates, so whole frames are run.
					var stopwatch = Stopwatch.StartNew();

					while (stopwatch.Elapsed < RateWarmUp)
						engineHost.RunFrame(e);

					var withCounters = Render(e, "DebugCounters_On", () => overlaidDrawService.Draw(new GameTime()));
					debugService.SetPerformanceRateCounterEnabled(false);
					var withoutCounters = Render(e, "DebugCounters_TurnedOff", () => overlaidDrawService.Draw(new GameTime()));

					return (withCounters, withoutCounters);
				}
				finally
				{
					debugService.SetPerformanceRateCounterEnabled(true);
					_ = gameStateService.ChangeGameStateFlagState(DebugConstants.DEBUG_FLAG_NAME, false);
				}
			});

			Assert.Equal(Color.MonoGameOrange, imageWithCounters.GetPixel(FpsGlyph.X, FpsGlyph.Y));
			Assert.Equal(Color.MonoGameOrange, imageWithCounters.GetPixel(TpsGlyph.X, TpsGlyph.Y));
			Assert.Equal(Background, imageWithoutCounters.GetPixel(FpsGlyph.X, FpsGlyph.Y));
			Assert.Equal(Background, imageWithoutCounters.GetPixel(TpsGlyph.X, TpsGlyph.Y));
		}
	}
}
