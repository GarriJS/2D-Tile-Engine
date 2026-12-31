using Engine.Cameras.Services.Contracts;
using Engine.Core.State.Contracts;
using Engine.Debugging.Constants;
using Engine.Debugging.Services.Contracts;
using Engine.Monogame;
using Engine.RunTime.Models;
using Engine.RunTime.Services.Contracts;
using EngineIntegrationTests.Hosting;
using Microsoft.Xna.Framework;
using static EngineIntegrationTests.Hosting.IntegrationTestHelpers;

namespace EngineIntegrationTests.Debugging
{
	[Collection(EngineCollection.Name)]
	public sealed class DebugModeTests(EngineHost engineHost)
	{
		/// <summary>
		/// Turns debug mode on or off through the debug flag. Run it on the engine thread.
		/// </summary>
		/// <param name="engine">The engine.</param>
		/// <param name="isOn">A value indicating whether debug mode is turned on.</param>
		private static void SetDebugMode(Engine.Engine engine, bool isOn)
		{
			var gameStateService = engine.Services.GetRequiredService<IGameStateService>();
			_ = gameStateService.ChangeGameStateFlagState(DebugConstants.DEBUG_FLAG_NAME, isOn);
		}

		[SkippableFact]
		public void DebugMode_DrawsDebugDrawables_OnlyWhileTheDebugFlagIsOn()
		{
			engineHost.SkipIfUnavailable();
			var drawable = new DrawableRectangle
			{
				DrawLayer = 0,
				Rectangle = new Rectangle(3000, 3000, 10, 10),
				DebugColor = Color.Magenta,
			};

			var (imageWhileOn, imageWhileOff) = engineHost.Invoke(e =>
			{
				var debugService = e.Services.GetRequiredService<IDebugService>();
				var worldDrawService = (IDrawable)e.Services.GetRequiredService<IRuntimeWorldDrawService>();
				var camera = e.Services.GetRequiredService<ICameraService>().Camera;
				var previousCenter = camera.Position.Coordinates;
				camera.Position.Coordinates = new Vector2(3000, 3000);
				debugService.DebugDrawRuntime.AddDrawable(drawable);

				try
				{
					SetDebugMode(e, true);
					var whileOn = Render(e, "DebugMode_DrawsDebugDrawables_WhileOn", () => worldDrawService.Draw(new GameTime()));
					SetDebugMode(e, false);
					var whileOff = Render(e, "DebugMode_DrawsDebugDrawables_WhileOff", () => worldDrawService.Draw(new GameTime()));

					return (whileOn, whileOff);
				}
				finally
				{
					SetDebugMode(e, false);
					debugService.DebugDrawRuntime.RemoveDrawable(drawable);
					camera.Position.Coordinates = previousCenter;
				}
			});

			var screenCenterX = EngineHost.WindowWidth / 2;
			var screenCenterY = EngineHost.WindowHeight / 2;
			Assert.Equal(Color.Magenta, imageWhileOn.GetPixel(screenCenterX, screenCenterY));
			Assert.Equal(Background, imageWhileOff.GetPixel(screenCenterX, screenCenterY));
		}

		[SkippableFact]
		public void DebugMode_UpdatesDebugUpdateables_OnlyWhileTheDebugFlagIsOn()
		{
			engineHost.SkipIfUnavailable();
			var updateable = new CountingDebugUpdateable();

			var (updatesWhileOn, updatesAfterOff) = engineHost.Invoke(e =>
			{
				var debugService = e.Services.GetRequiredService<IDebugService>();
				debugService.DebugUpdateRuntime.AddUpdateable(updateable);

				try
				{
					SetDebugMode(e, true);

					for (var frame = 0; frame < 3; frame++)
						engineHost.RunFrame(e);

					var whileOn = updateable.Updates;
					SetDebugMode(e, false);

					for (var frame = 0; frame < 2; frame++)
						engineHost.RunFrame(e);

					var afterOff = updateable.Updates;

					return (whileOn, afterOff);
				}
				finally
				{
					SetDebugMode(e, false);
					debugService.DebugUpdateRuntime.RemoveUpdateable(updateable);
				}
			});

			Assert.Equal(3, updatesWhileOn);
			Assert.Equal(3, updatesAfterOff);
		}
	}
}
