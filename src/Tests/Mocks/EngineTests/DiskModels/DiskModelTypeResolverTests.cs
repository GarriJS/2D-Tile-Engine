using Engine.DiskModels;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.DiskModels.Physics;
using Engine.DiskModels.Physics.Abstract;
using Microsoft.Xna.Framework;
using System.Text.Json;

namespace EngineTests.DiskModels
{
	public sealed class DiskModelTypeResolverTests
	{
		private static JsonSerializerOptions CreateOptions(DiskModelTypeResolver resolver)
		{
			var result = resolver.SerializerOptions;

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
		public void SerializerOptions_UseTheResolverAndSaveRectanglesWithTheirPositionAndSize()
		{
			var resolver = new DiskModelTypeResolver();

			var json = JsonSerializer.Serialize(new Rectangle(1, 2, 3, 4), resolver.SerializerOptions);

			Assert.Same(resolver, resolver.SerializerOptions.TypeInfoResolver);
			Assert.Equal("{\"x\":1,\"y\":2,\"width\":3,\"height\":4}", json);
		}

		[Fact]
		public void TextureRegionModel_KeepsItsTextureBox_WithOptionsThatHaveNoRectangleConverter()
		{
			var model = new TextureRegionModel { TextureBox = new Rectangle(1, 2, 3, 4) };

			var json = JsonSerializer.Serialize(model);
			var result = JsonSerializer.Deserialize<TextureRegionModel>(json);

			Assert.Equal(new Rectangle(1, 2, 3, 4), result!.TextureBox);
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

		[Fact]
		public void Serialize_WritesNoTypeName_ForASimpleAreaModelDeclaredAsItself()
		{
			var resolver = new DiskModelTypeResolver();
			resolver.RegisterAssembly(typeof(SimpleAreaModel).Assembly);

			var json = JsonSerializer.Serialize(new SimpleAreaModel { Width = 1, Height = 2, Position = new PositionModel() }, CreateOptions(resolver));

			Assert.DoesNotContain("\"Type\"", json);
		}

		[Fact]
		public void SimpleAreaBaseModel_KeepsItsActualType_ThroughSerialization()
		{
			var resolver = new DiskModelTypeResolver();
			resolver.RegisterAssembly(typeof(SimpleAreaModel).Assembly);
			var options = CreateOptions(resolver);
			SimpleAreaBaseModel[] models =
			[
				new SimpleAreaModel { Width = 1, Height = 2, Position = new PositionModel { X = 3, Y = 4 } },
				new OffsetAreaModel { Width = 1, Height = 2, HorizontalOffset = 5, VerticalOffset = 6, Position = new PositionModel { X = 3, Y = 4 } },
			];

			var json = JsonSerializer.Serialize(models, options);
			var result = JsonSerializer.Deserialize<SimpleAreaBaseModel[]>(json, options)!;

			Assert.IsType<SimpleAreaModel>(result[0]);
			var offsetAreaModel = Assert.IsType<OffsetAreaModel>(result[1]);
			Assert.Equal((5f, 6f, 3f), (offsetAreaModel.HorizontalOffset, offsetAreaModel.VerticalOffset, offsetAreaModel.Position.X));
		}

		[Fact]
		public void Serialize_WritesNoTypeName_ForATextureRegionsDisplayArea()
		{
			var resolver = new DiskModelTypeResolver();
			resolver.RegisterAssembly(typeof(SubAreaModel).Assembly);

			var json = JsonSerializer.Serialize(CreateImage().TextureRegion, CreateOptions(resolver));

			Assert.Contains("\"displayArea\"", json);
			Assert.DoesNotContain("\"Type\"", json);
		}

		[Fact]
		public void SubAreaBaseModel_KeepsItsActualType_ThroughSerialization()
		{
			var resolver = new DiskModelTypeResolver();
			resolver.RegisterAssembly(typeof(SubAreaModel).Assembly);
			var options = CreateOptions(resolver);
			SubAreaBaseModel[] models =
			[
				new SubAreaModel { Width = 1, Height = 2 },
				new OffsetSubAreaModel { Width = 1, Height = 2, HorizontalOffset = 5, VerticalOffset = 6 },
			];

			var json = JsonSerializer.Serialize(models, options);
			var result = JsonSerializer.Deserialize<SubAreaBaseModel[]>(json, options)!;

			Assert.IsType<SubAreaModel>(result[0]);
			var offsetSubAreaModel = Assert.IsType<OffsetSubAreaModel>(result[1]);
			Assert.Equal((5f, 6f), (offsetSubAreaModel.HorizontalOffset, offsetSubAreaModel.VerticalOffset));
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
