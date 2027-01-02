using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.DiskModels.Drawing.Comparers;
using Engine.Graphics.Enums;
using Microsoft.Xna.Framework;

namespace EngineTests.DiskModels
{
	public sealed class ImageModelComparerTests
	{
		private readonly ImageModelComparer _comparer = new();

		private static SimpleImageModel CreateSimpleImageModel(string textureName, int x = 0)
		{
			var result = new SimpleImageModel
			{
				TextureName = textureName,
				TextureRegion = new TextureRegionModel
				{
					TextureRegionMode = TextureRegionMode.Simple,
					TextureBox = new Rectangle(x, 0, 16, 16),
				},
			};

			return result;
		}

		[Fact]
		public void Equals_IsTrue_ForSimpleImagesWithTheSameTextureAndRegion()
		{
			var result = this._comparer.Equals(CreateSimpleImageModel("hero"), CreateSimpleImageModel("hero"));

			Assert.True(result);
		}

		[Fact]
		public void Equals_IsFalse_ForSimpleImagesWithDifferentRegions()
		{
			var result = this._comparer.Equals(CreateSimpleImageModel("hero"), CreateSimpleImageModel("hero", x: 16));

			Assert.False(result);
		}

		[Fact]
		public void Equals_IsFalse_ForSimpleImagesWithDifferentTextures()
		{
			var result = this._comparer.Equals(CreateSimpleImageModel("hero"), CreateSimpleImageModel("villain"));

			Assert.False(result);
		}

		[Theory]
		[InlineData(true, true, true)]
		[InlineData(true, false, false)]
		[InlineData(false, true, false)]
		public void Equals_HandlesNulls(bool firstIsNull, bool secondIsNull, bool expected)
		{
			var first = true == firstIsNull ? null : CreateSimpleImageModel("hero");
			var second = true == secondIsNull ? null : CreateSimpleImageModel("hero");

			var result = this._comparer.Equals(first, second);

			Assert.Equal(expected, result);
		}

		[Fact]
		public void Equals_DoesNotThrow_WhenATextureNameIsNull()
		{
			var result = this._comparer.Equals(CreateSimpleImageModel(null!), CreateSimpleImageModel("hero"));

			Assert.False(result);
		}

		[Fact]
		public void GetHashCode_IsTheSame_ForImagesThatAreEqual_EvenWhenTheTextureNamesDifferInCase()
		{
			var first = CreateSimpleImageModel("Hero");
			var second = CreateSimpleImageModel("hero");

			Assert.True(this._comparer.Equals(first, second));
			Assert.Equal(this._comparer.GetHashCode(first), this._comparer.GetHashCode(second));
		}

		[Fact]
		public void Dictionary_KeepsOneEntry_ForEqualImagesWhoseTextureNamesDifferInCase()
		{
			var images = new Dictionary<ImageBaseModel, int>(this._comparer);

			images[CreateSimpleImageModel("Hero")] = 1;
			images[CreateSimpleImageModel("hero")] = 2;

			Assert.Equal(2, Assert.Single(images).Value);
		}

		[Fact]
		public void Equals_ComparesCompositeImagesByReference()
		{
			var first = new CompositeImageModel { TextureName = "hero", TextureRegions = [] };
			var second = new CompositeImageModel { TextureName = "hero", TextureRegions = [] };

			Assert.True(this._comparer.Equals(first, first));
			Assert.False(this._comparer.Equals(first, second));
		}
	}
}
