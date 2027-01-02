using Engine.Core.Assets.Models.BuiltIn;
using Engine.Core.Assets.Services;
using Engine.Core.Assets.Services.Contracts;
using Engine.Core.Textures.Services;
using Engine.Debugging.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Moq;
using System.Runtime.CompilerServices;

namespace EngineTests.Core.Textures
{
	public sealed class TextureServiceTests
	{
		private static Texture2D CreateTexture()
		{
			// A texture needs a graphics device to be created, which these tests do not have, and they never draw it.
			var result = (Texture2D)RuntimeHelpers.GetUninitializedObject(typeof(Texture2D));

			return result;
		}

		private static (TextureService service, AssetService assetService) CreateService()
		{
			var assetService = new AssetService(new Mock<ILoggingService>().Object, new Mock<IAssetLoadingService>().Object);
			_ = assetService.AddAssetType<TextureAsset>();
			var service = new TextureService(assetService);

			return (service, assetService);
		}

		[MethodImpl(MethodImplOptions.NoInlining)]
		private static void CheckoutAndDrop(TextureService service, string textureName)
		{
			var holder = new object();
			_ = service.TryCheckoutTexture(textureName, holder, out _);
		}

		[Fact]
		public void TryCheckoutTexture_ReturnsTheTexture()
		{
			var (service, assetService) = CreateService();
			var texture = CreateTexture();
			_ = assetService.Register("hero", () => new TextureAsset { Texture = texture }, _ => { });
			var holder = new object();

			var found = service.TryCheckoutTexture("hero", holder, out var result);

			Assert.True(found);
			Assert.Same(texture, result);
			GC.KeepAlive(holder);
		}

		[Fact]
		public void TryCheckoutTexture_ReturnsFalse_ForAnUnknownTexture()
		{
			var (service, _) = CreateService();

			var found = service.TryCheckoutTexture("missing", new object(), out var result);

			Assert.False(found);
			Assert.Null(result);
		}

		[Fact]
		public void TryCheckoutTexture_KeepsTheTextureLoadedOnlyWhileTheHolderLives()
		{
			var (service, assetService) = CreateService();
			_ = assetService.Register("hero", () => new TextureAsset { Texture = CreateTexture() }, _ => { });
			var holder = new object();
			_ = service.TryCheckoutTexture("hero", holder, out _);

			assetService.CollectAndSweep();

			Assert.True(assetService.IsLoaded<TextureAsset>("hero"));
			GC.KeepAlive(holder);
		}

		[Fact]
		public void TryCheckoutTexture_LetsTheTextureUnload_OnceTheHolderIsGone()
		{
			var (service, assetService) = CreateService();
			_ = assetService.Register("hero", () => new TextureAsset { Texture = CreateTexture() }, _ => { });
			CheckoutAndDrop(service, "hero");

			assetService.CollectAndSweep();

			Assert.False(assetService.IsLoaded<TextureAsset>("hero"));
		}

		[Fact]
		public void GetTextureName_BuildsTheNameFromTheSpritesheetAndBox()
		{
			var (service, _) = CreateService();

			var result = service.GetTextureName("grass", new Rectangle(32, 64, 16, 8));

			Assert.Equal("grass_32_64_16_8", result);
		}
	}
}
