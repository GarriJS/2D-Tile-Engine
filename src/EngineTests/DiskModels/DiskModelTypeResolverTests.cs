using Engine.DiskModels;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.DiskModels.Monogame.Converters;
using Engine.DiskModels.Physics;
using Microsoft.Xna.Framework;
using System.Text.Json;

namespace EngineTests.DiskModels
{
	public class DiskModelTypeResolverTests
	{
		private static JsonSerializerOptions CreateOptions(DiskModelTypeResolver resolver)
		{
			var result = new JsonSerializerOptions
			{
				TypeInfoResolver = resolver,
				Converters = { new RectangleJsonConverter() },
			};

			return result;
		}

		private static SimpleImageModel CreateImage()
		{
			var result = new SimpleImageModel
			{
				TextureName = "grass",
				TextureRegion = new TextureRegionModel
				{
					TextureBox = new Rectangle(1, 2, 3, 4),
					DisplayArea = new SubAreaModel { Width = 5, Height = 6 },
				},
			};

			return result;
		}

		[Fact]
		public void Serialize_WritesTheTypeName_ForARegisteredDerivedType()
		{
			var resolver = new DiskModelTypeResolver();
			resolver.RegisterType<SimpleImageModel>();

			var json = JsonSerializer.Serialize<GraphicBaseModel>(CreateImage(), CreateOptions(resolver));

			Assert.Contains("\"Type\":\"SimpleImageModel\"", json);
		}

		[Fact]
		public void Deserialize_ReturnsTheRegisteredDerivedType()
		{
			var resolver = new DiskModelTypeResolver();
			resolver.RegisterType<SimpleImageModel>();
			var options = CreateOptions(resolver);
			var json = JsonSerializer.Serialize<GraphicBaseModel>(CreateImage(), options);

			var result = JsonSerializer.Deserialize<GraphicBaseModel>(json, options);

			var image = Assert.IsType<SimpleImageModel>(result);
			Assert.Equal("grass", image.TextureName);
			Assert.Equal(new Rectangle(1, 2, 3, 4), image.TextureRegion!.TextureBox);
			Assert.Equal((5f, 6f), (image.TextureRegion.DisplayArea!.Width, image.TextureRegion.DisplayArea.Height));
		}

		[Fact]
		public void RegisterAssembly_RegistersEveryConcreteDiskModel()
		{
			var resolver = new DiskModelTypeResolver();
			resolver.RegisterAssembly(typeof(BaseDiskModel).Assembly);
			var options = CreateOptions(resolver);
			var json = JsonSerializer.Serialize<GraphicBaseModel>(CreateImage(), options);

			var result = JsonSerializer.Deserialize<GraphicBaseModel>(json, options);

			Assert.IsType<SimpleImageModel>(result);
		}

		[Fact]
		public void Deserialize_Throws_ForATypeThatWasNeverRegistered()
		{
			var registered = new DiskModelTypeResolver();
			registered.RegisterType<SimpleImageModel>();
			var json = JsonSerializer.Serialize<GraphicBaseModel>(CreateImage(), CreateOptions(registered));
			var unregistered = new DiskModelTypeResolver();
			unregistered.RegisterType<CompositeImageModel>();

			Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<GraphicBaseModel>(json, CreateOptions(unregistered)));
		}

		[Fact]
		public void Serialize_DoesNotWriteATypeName_ForAConcreteModel()
		{
			var resolver = new DiskModelTypeResolver();
			resolver.RegisterAssembly(typeof(BaseDiskModel).Assembly);

			var json = JsonSerializer.Serialize(new PositionModel { X = 1, Y = 2 }, CreateOptions(resolver));

			Assert.DoesNotContain("Type", json);
		}

		[Fact]
		public void RegisterType_Throws_WhenADifferentTypeHasTheSameName()
		{
			var resolver = new DiskModelTypeResolver();
			resolver.RegisterType<SimpleImageModel>();

			var exception = Assert.Throws<InvalidOperationException>(resolver.RegisterType<Clashing.SimpleImageModel>);

			Assert.Contains("'SimpleImageModel'", exception.Message);
		}

		[Fact]
		public void RegisterType_DoesNothing_WhenTheSameTypeIsRegisteredAgain()
		{
			var resolver = new DiskModelTypeResolver();
			resolver.RegisterAssembly(typeof(BaseDiskModel).Assembly);

			resolver.RegisterType<SimpleImageModel>();
			resolver.RegisterAssembly(typeof(BaseDiskModel).Assembly);
		}
	}
}

namespace EngineTests.DiskModels.Clashing
{
	/// <summary>
	/// A disk model with the same name as one of the engine's.
	/// </summary>
	internal sealed class SimpleImageModel : BaseDiskModel;
}
