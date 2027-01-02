using Engine.Core.Assets.Models.BuiltIn;
using Engine.Core.Assets.Services.Contracts;
using Engine.Monogame;
using Engine.RunTime.Services.Contracts;
using EngineIntegrationTests.Hosting;
using Microsoft.Xna.Framework;
using System.Diagnostics;
using static EngineIntegrationTests.Hosting.IntegrationTestHelpers;

namespace EngineIntegrationTests.Assets
{
	[Collection(EngineCollection.Name)]
	public sealed class BackgroundLoadingTests(EngineHost engineHost)
	{
		private static readonly TimeSpan LoadTimeout = TimeSpan.FromSeconds(10);

		[SkippableFact]
		public void WorkerThread_LoadsARealTexture_ThatDrawsOnceTheLoadIsDone()
		{
			engineHost.SkipIfUnavailable();
			const string textureName = "integration_background_load";
			Color[] quadrants = [Color.Red, Color.Lime, Color.Blue, Color.White];

			var (load, wasLoadingOnWorker, image) = engineHost.Invoke(e =>
			{
				var assetService = e.Services.GetRequiredService<IAssetService>();
				var assetLoadingService = e.Services.GetRequiredService<IAssetLoadingService>();
				RegisterTexture(e, textureName, 2, quadrants);
				var scope = assetService.CreateScope(nameof(WorkerThread_LoadsARealTexture_ThatDrawsOnceTheLoadIsDone));
				_ = assetService.AddToScope<TextureAsset>(textureName, scope);

				try
				{
					var scopeLoad = assetLoadingService.LoadScope(scope);
					var isLoadingOnWorker = assetLoadingService.IsLoadingOnWorkerThread;
					var stopwatch = Stopwatch.StartNew();

					while ((false == scopeLoad.IsDone) &&
						   (stopwatch.Elapsed < LoadTimeout))
						engineHost.RunFrame(e);

					var holder = new object();
					_ = assetService.TryCheckout<TextureAsset>(textureName, holder, out var asset);
					var rendered = Render(e, nameof(WorkerThread_LoadsARealTexture_ThatDrawsOnceTheLoadIsDone), () =>
					{
						var drawingService = e.Services.GetRequiredService<IDrawingService>();
						drawingService.BeginDraw();
						drawingService.Draw(asset!.Texture, Vector2.Zero, new Rectangle(0, 0, 2, 2), new Vector2(20, 20), Color.White);
						drawingService.EndDraw();
					});

					return (scopeLoad, isLoadingOnWorker, rendered);
				}
				finally
				{
					assetService.DestroyScope(scope);
				}
			});

			Assert.True(wasLoadingOnWorker);
			Assert.True(load.IsDone);
			Assert.Empty(load.FailedAssetNames);
			Assert.Equal(1, load.LoadedCount);
			Assert.Equal(Color.Red, image.GetPixel(2, 2));
			Assert.Equal(Color.Lime, image.GetPixel(12, 2));
			Assert.Equal(Color.Blue, image.GetPixel(2, 12));
			Assert.Equal(Color.White, image.GetPixel(12, 12));
		}
	}
}
