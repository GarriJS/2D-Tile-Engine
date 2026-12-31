using Engine.Core.Assets.Models.BuiltIn;
using Engine.Core.Assets.Services.Contracts;
using Microsoft.Xna.Framework.Graphics;

namespace EngineIntegrationTests.Hosting
{
	/// <summary>
	/// Provides the <see cref="IntegrationFont"/> to the asset service, building it on the graphics device when it is loaded.
	/// The test module registers it before content loads, so the font service and the debug counters find it at start-up.
	/// </summary>
	/// <param name="graphicsDeviceService">The graphics device service, whose device the font is built on.</param>
	public sealed class IntegrationFontProvider(IGraphicsDeviceService graphicsDeviceService) : IAssetProvider<SpriteFontAsset>
	{
		private readonly IGraphicsDeviceService _graphicsDeviceService = graphicsDeviceService;

		/// <inheritdoc />
		public IList<string> GetAssetNames()
		{
			IList<string> result = [IntegrationFont.Name];

			return result;
		}

		/// <inheritdoc />
		public SpriteFontAsset Load(string assetName)
		{
			var spriteFont = IntegrationFont.Create(this._graphicsDeviceService.GraphicsDevice);
			var result = new SpriteFontAsset
			{
				SpriteFont = spriteFont,
			};

			return result;
		}

		/// <inheritdoc />
		public void Unload(string assetName, SpriteFontAsset asset)
		{
			asset.SpriteFont.Texture.Dispose();
		}
	}
}
