using Engine.Core.Assets.Models;
using Engine.Core.Assets.Services;
using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Services;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using System.Text;

namespace EngineTests.Core.Assets
{
	public sealed class ContentAssetProviderTests : IDisposable
	{
		private const string ContentManagerName = "Game";

		private const string ContentFolder = "Images";

		private sealed class FakeAsset : AssetType;

		private sealed class TextAsset : AssetType
		{
			public required string Text { get; set; }
		}

		private readonly string _rootDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

		public void Dispose()
		{
			if (true == Directory.Exists(this._rootDirectory))
				Directory.Delete(this._rootDirectory, recursive: true);
		}

		private static ContentManagerLinkage Link(string contentManagerName, string contentName)
		{
			var result = new ContentManagerLinkage
			{
				ContentManagerName = contentManagerName,
				ContentName = contentName,
			};

			return result;
		}

		private static ContentAssetProvider<FakeAsset, object> CreateProvider()
		{
			var instructions = new LoadingInstructions
			{
				ContentManagers = new Dictionary<string, ContentManager>
				{
					["Game"] = new ContentManager(new GameServiceContainer()),
					["Editor"] = new ContentManager(new GameServiceContainer()),
				},
				ControlLinkages = [],
				FontLinkages = [],
				TilesetLinkages = [],
				ImageLinkages = [Link("Game", "Hero"), Link("Editor", "Cursor"), Link("Editor", "Hero")],
			};
			var loadingInstructionsService = new LoadingInstructionsService(instructions);
			var result = new ContentAssetProvider<FakeAsset, object>(loadingInstructionsService, loadingInstructionsService.GetImageNamesForContentManager, "Images", _ => new FakeAsset());

			return result;
		}

		/// <summary>
		/// Writes a compiled content file holding a string, which loads without a graphics device.
		/// </summary>
		private static void WriteStringContent(string path, string text)
		{
			using var body = new MemoryStream();

			using (var bodyWriter = new BinaryWriter(body, Encoding.UTF8, leaveOpen: true))
			{
				bodyWriter.Write((byte)1);
				bodyWriter.Write("Microsoft.Xna.Framework.Content.StringReader");
				bodyWriter.Write(0);
				bodyWriter.Write((byte)0);
				bodyWriter.Write((byte)1);
				bodyWriter.Write(text);
			}

			var bodyBytes = body.ToArray();
			_ = Directory.CreateDirectory(Path.GetDirectoryName(path)!);
			using var file = File.Create(path);
			using var fileWriter = new BinaryWriter(file);
			fileWriter.Write("XNBw"u8.ToArray());
			fileWriter.Write((byte)5);
			fileWriter.Write((byte)0);
			fileWriter.Write(bodyBytes.Length + 10);
			fileWriter.Write(bodyBytes);
		}

		private ContentAssetProvider<TextAsset, string> CreateContentProvider(string assetName, string text)
		{
			var contentManager = new ContentManager(new GameServiceContainer(), this._rootDirectory);
			WriteStringContent(Path.Combine(this._rootDirectory, ContentManagerName, ContentFolder, $"{assetName}.xnb"), text);
			var instructions = new LoadingInstructions
			{
				ContentManagers = new Dictionary<string, ContentManager> { [ContentManagerName] = contentManager },
				ControlLinkages = [],
				FontLinkages = [],
				TilesetLinkages = [],
				ImageLinkages = [Link(ContentManagerName, assetName)],
			};
			var loadingInstructionsService = new LoadingInstructionsService(instructions);
			var result = new ContentAssetProvider<TextAsset, string>(loadingInstructionsService, loadingInstructionsService.GetImageNamesForContentManager, ContentFolder, text => new TextAsset { Text = text });

			return result;
		}

		[Fact]
		public void GetAssetNames_ReturnsTheAssetsOfEveryContentManager_WithoutDuplicates()
		{
			var provider = CreateProvider();

			var result = provider.GetAssetNames();

			Assert.Equal(["Hero", "Cursor"], result.OrderByDescending(e => e));
		}

		[Fact]
		public void GetConflictingAssetNames_ReturnsTheAssetsMoreThanOneContentManagerHas()
		{
			var provider = CreateProvider();

			var result = provider.GetConflictingAssetNames();

			Assert.Equal(["Hero"], result);
		}

		[Fact]
		public void Load_Throws_ForAnAssetNoContentManagerHas()
		{
			var provider = CreateProvider();

			Assert.Throws<KeyNotFoundException>(() => provider.Load("Missing"));
		}

		[Fact]
		public void Load_ReadsTheContentThroughTheContentManager_AndWrapsIt()
		{
			var provider = this.CreateContentProvider("hero", "hello");

			var result = provider.Load("hero");

			Assert.Equal("hello", result.Text);
		}

		[Fact]
		public void Load_ReturnsTheCachedContent_UntilTheAssetIsUnloaded()
		{
			var provider = this.CreateContentProvider("hero", "hello");

			var first = provider.Load("hero");
			var second = provider.Load("hero");

			Assert.Same(first.Text, second.Text);
		}

		[Fact]
		public void Unload_RemovesTheContentFromTheContentManager_SoItIsReadAgain()
		{
			var provider = this.CreateContentProvider("hero", "hello");
			var first = provider.Load("hero");

			provider.Unload("hero", first);
			var second = provider.Load("hero");

			Assert.Equal("hello", second.Text);
			Assert.NotSame(first.Text, second.Text);
		}
	}
}
