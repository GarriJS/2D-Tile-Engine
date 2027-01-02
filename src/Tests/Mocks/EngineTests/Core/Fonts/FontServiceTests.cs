using Engine.Core.Assets.Models.BuiltIn;
using Engine.Core.Assets.Services;
using Engine.Core.Assets.Services.Contracts;
using Engine.Core.Fonts.Services;
using Engine.Debugging.Enums;
using Engine.Debugging.Services.Contracts;
using Microsoft.Xna.Framework.Graphics;
using Moq;
using static EngineTests.Graphics.TextTestHelpers;

namespace EngineTests.Core.Fonts
{
	public sealed class FontServiceTests
	{
		private readonly Mock<ILoggingService> _loggingService = new();
		private readonly Dictionary<string, SpriteFont> _fonts = new()
		{
			["regular"] = CreateFont(),
			["bold"] = CreateFont(),
		};

		private FontService CreateLoadedService(string? debugSpriteFontName = null)
		{
			var assetService = new AssetService(this._loggingService.Object, new Mock<IAssetLoadingService>().Object);
			_ = assetService.AddAssetType<SpriteFontAsset>();

			foreach (var (name, font) in this._fonts)
				_ = assetService.Register(name, () => new SpriteFontAsset { SpriteFont = font }, _ => { });

			var result = new FontService(assetService, this._loggingService.Object, debugSpriteFontName);
			result.LoadContent();

			return result;
		}

		[Fact]
		public void LoadContent_LoadsEveryRegisteredFont_SoEachIsFoundByName()
		{
			var fontService = this.CreateLoadedService();

			Assert.Same(this._fonts["regular"], fontService.GetSpriteFont("regular"));
			Assert.Same(this._fonts["bold"], fontService.GetSpriteFont("bold"));
		}

		[Fact]
		public void LoadContent_SetsTheDebugFont_ByItsName()
		{
			var fontService = this.CreateLoadedService("bold");

			Assert.Same(this._fonts["bold"], fontService.DebugSpriteFont);
		}

		[Fact]
		public void LoadContent_LeavesTheDebugFontNull_WithoutWarning_WhenThereIsNoDebugFontName()
		{
			var fontService = this.CreateLoadedService();

			Assert.Null(fontService.DebugSpriteFont);
			this._loggingService.Verify(e => e.Log(It.IsAny<LogLevel>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
		}

		[Fact]
		public void GetSpriteFont_ReturnsNull_AndWarnsNamingTheFont_WhenNoFontHasTheName()
		{
			var fontService = this.CreateLoadedService();

			var result = fontService.GetSpriteFont("missing");

			Assert.Null(result);
			this._loggingService.Verify(e => e.Log(LogLevel.Warn, nameof(FontService), It.Is<string>(message => message.Contains("'missing'"))), Times.Once);
		}
	}
}
