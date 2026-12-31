using Engine.Core.Assets.Models.BuiltIn;
using Engine.Core.Assets.Services.Contracts;
using Engine.Monogame;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EngineIntegrationTests.Hosting
{
	/// <summary>
	/// Provides the helpers the integration tests share: where their output goes, offscreen rendering, and textures built in
	/// code so the tests need no content.
	/// </summary>
	public static class IntegrationTestHelpers
	{
		/// <summary>
		/// Gets the color an offscreen image starts as. It is opaque and dark, so white and light colors still show in the
		/// screenshots.
		/// </summary>
		public static Color Background { get; } = new Color(40, 40, 40);

		/// <summary>
		/// Gets the folder the integration tests write screenshots and reports to: <c>TestResults/EngineIntegrationTests</c> at
		/// the repository root, which git ignores. Outside the repository it falls back to the test output folder.
		/// </summary>
		/// <returns>The folder, created if it did not exist.</returns>
		public static string GetResultsDirectory()
		{
			var directory = new DirectoryInfo(AppContext.BaseDirectory);

			while ((directory is not null) &&
				   (false == File.Exists(Path.Combine(directory.FullName, "src", "Game.sln"))))
				directory = directory.Parent;

			var root = directory?.FullName ?? AppContext.BaseDirectory;
			var result = Path.Combine(root, "TestResults", "EngineIntegrationTests");
			_ = Directory.CreateDirectory(result);

			return result;
		}

		/// <summary>
		/// Draws into an offscreen image the size of the window, saves it as a PNG under <c>Screenshots</c> in the results folder,
		/// and returns its pixels. Run it on the engine thread, from work given to <see cref="EngineHost.Invoke{T}"/>.
		/// </summary>
		/// <param name="engine">The engine.</param>
		/// <param name="screenshotName">The screenshot's file name, without extension.</param>
		/// <param name="draw">The drawing, which starts and ends its own draws. The image starts as <see cref="Background"/>.</param>
		/// <returns>The rendered image.</returns>
		public static RenderedImage Render(Engine.Engine engine, string screenshotName, Action draw)
		{
			var graphicsDevice = engine.GraphicsDevice;
			using var renderTarget = new RenderTarget2D(graphicsDevice, EngineHost.WindowWidth, EngineHost.WindowHeight);
			graphicsDevice.SetRenderTarget(renderTarget);
			graphicsDevice.Clear(Background);

			try
			{
				draw();
			}
			finally
			{
				graphicsDevice.SetRenderTarget(null);
			}

			var pixels = new Color[EngineHost.WindowWidth * EngineHost.WindowHeight];
			renderTarget.GetData(pixels);
			var screenshotDirectory = Path.Combine(GetResultsDirectory(), "Screenshots");
			_ = Directory.CreateDirectory(screenshotDirectory);
			var screenshotPath = Path.Combine(screenshotDirectory, $"{screenshotName}.png");

			using (var stream = File.Create(screenshotPath))
				renderTarget.SaveAsPng(stream, EngineHost.WindowWidth, EngineHost.WindowHeight);

			var result = new RenderedImage
			{
				Width = EngineHost.WindowWidth,
				Height = EngineHost.WindowHeight,
				Pixels = pixels,
				ScreenshotPath = screenshotPath,
			};

			return result;
		}

		/// <summary>
		/// Registers a texture built from the colors with the asset service, unless one is already registered under the name.
		/// Run it on the engine thread.
		/// </summary>
		/// <param name="engine">The engine.</param>
		/// <param name="textureName">The name to register the texture under.</param>
		/// <param name="width">The texture's width, in pixels.</param>
		/// <param name="colors">The texture's pixels, row by row from the top left.</param>
		public static void RegisterTexture(Engine.Engine engine, string textureName, int width, Color[] colors)
		{
			var assetService = engine.Services.GetRequiredService<IAssetService>();

			if (true == assetService.GetAssetNames<TextureAsset>().Contains(textureName))
				return;

			var graphicsDevice = engine.GraphicsDevice;
			var height = colors.Length / width;
			_ = assetService.Register(textureName, Load, Unload);

			TextureAsset Load()
			{
				var texture = new Texture2D(graphicsDevice, width, height);
				texture.SetData(colors);
				var asset = new TextureAsset
				{
					Texture = texture,
				};

				return asset;
			}

			static void Unload(TextureAsset asset)
			{
				asset.Texture.Dispose();
			}
		}
	}
}
