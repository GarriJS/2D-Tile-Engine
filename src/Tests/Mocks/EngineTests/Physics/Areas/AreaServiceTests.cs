using Engine.DiskModels.Physics;
using Engine.DiskModels.Physics.Contracts;
using Engine.Physics.Areas.Models;
using Engine.Physics.Areas.Models.Contracts;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.Physics.Areas.Models.SubAreas.Abstract;
using Engine.Physics.Areas.Services;
using Engine.Physics.Positions.Models;
using Engine.Physics.Positions.Services;
using Microsoft.Xna.Framework;
using Moq;
using static EngineTests.Debugging.LoggingTestHelpers;

namespace EngineTests.Physics.Areas
{
	public sealed class AreaServiceTests
	{
		private static AreaService CreateService()
		{
			var result = new AreaService(new PositionService(), CreateLoggingService().Object);

			return result;
		}

		private static PositionModel CreatePositionModel()
		{
			var result = new PositionModel { X = 7, Y = 9 };

			return result;
		}

		[Fact]
		public void GetAreaFromModel_ReturnsASimpleArea_ForASimpleAreaModel()
		{
			var model = new SimpleAreaModel { Width = 30, Height = 40, Position = CreatePositionModel() };

			var result = CreateService().GetAreaFromModel(model);

			var area = Assert.IsType<SimpleArea>(result);
			Assert.Equal((30f, 40f), (area.Width, area.Height));
			Assert.Equal(new Vector2(7, 9), area.Position.Coordinates);
		}

		[Fact]
		public void GetAreaFromModel_ReturnsAnOffsetArea_ForAnOffsetAreaModel()
		{
			var model = new OffsetAreaModel { Width = 30, Height = 40, HorizontalOffset = 2, VerticalOffset = 3, Position = CreatePositionModel() };

			var result = CreateService().GetAreaFromModel(model);

			var area = Assert.IsType<OffsetArea>(result);
			Assert.Equal((30f, 40f, 2f, 3f), (area.Width, area.Height, area.HorizontalOffset, area.VerticalOffset));
		}

		[Fact]
		public void GetAreaFromModel_ReturnsAnAreaCollection_ForAnAreaCollectionModel()
		{
			var model = new AreaCollectionModel
			{
				Position = CreatePositionModel(),
				SubAreas =
				[
					new OffsetSubAreaModel { Width = 1, Height = 2, HorizontalOffset = 3, VerticalOffset = 4 },
					new OffsetSubAreaModel { Width = 5, Height = 6, HorizontalOffset = 7, VerticalOffset = 8 },
				],
			};

			var result = CreateService().GetAreaFromModel(model);

			var collection = Assert.IsType<AreaCollection>(result);
			Assert.Equal(2, collection.SubAreas.Length);
			Assert.Equal((5f, 6f, 7f, 8f), (collection.SubAreas[1].Width, collection.SubAreas[1].Height, collection.SubAreas[1].HorizontalOffset, collection.SubAreas[1].VerticalOffset));
		}

		[Fact]
		public void GetAreaFromModel_ReturnsAnEmptyAreaCollection_WhenTheModelHasNoSubAreas()
		{
			var model = new AreaCollectionModel { Position = CreatePositionModel(), SubAreas = null! };

			var result = CreateService().GetAreaFromModel(model);

			var collection = Assert.IsType<AreaCollection>(result);
			Assert.Empty(collection.SubAreas);
			Assert.Equal((0f, 0f), (collection.Width, collection.Height));
		}

		[Fact]
		public void GetAreaFromModel_SizesAnAreaCollection_ToCoverOnlyItsSubAreas()
		{
			var model = new AreaCollectionModel
			{
				Position = CreatePositionModel(),
				SubAreas =
				[
					new OffsetSubAreaModel { Width = 1, Height = 20, HorizontalOffset = 3, VerticalOffset = 4 },
					new OffsetSubAreaModel { Width = 5, Height = 6, HorizontalOffset = 7, VerticalOffset = 8 },
				],
			};

			var result = CreateService().GetAreaFromModel(model);

			var collection = Assert.IsType<AreaCollection>(result);
			Assert.Equal((9f, 20f), (collection.Width, collection.Height));
		}

		[Fact]
		public void GetAreaFromModel_Throws_WhenAnAreaCollectionHasAMissingSubArea()
		{
			var model = new AreaCollectionModel
			{
				Position = CreatePositionModel(),
				SubAreas = [new OffsetSubAreaModel { Width = 1, Height = 1 }, null!],
			};

			var exception = Assert.Throws<ArgumentException>(() => CreateService().GetAreaFromModel(model));

			Assert.Contains("missing sub area", exception.Message);
		}

		[Fact]
		public void GetAreaFromModelOfT_ReturnsTheRequestedType()
		{
			var model = new OffsetAreaModel { Width = 1, Height = 1, Position = CreatePositionModel() };

			var result = CreateService().GetAreaFromModel<OffsetArea>(model);

			Assert.NotNull(result);
		}

		[Fact]
		public void GetAreaFromModelOfT_Throws_WhenTheModelCannotBeTheRequestedType()
		{
			var model = new SimpleAreaModel { Width = 1, Height = 1, Position = CreatePositionModel() };

			var exception = Assert.Throws<InvalidCastException>(() => CreateService().GetAreaFromModel<OffsetArea>(model));

			Assert.Contains(nameof(SimpleAreaModel), exception.Message);
			Assert.Contains(nameof(OffsetArea), exception.Message);
		}

		[Fact]
		public void GetAreaFromModelOfT_Throws_NamingTheModel_WhenTheModelIsNotAKindTheServiceBuilds()
		{
			var model = new Mock<IAmAAreaModel>().Object;
			var position = new Position { Coordinates = Vector2.Zero };

			var exception = Assert.Throws<InvalidCastException>(() => CreateService().GetAreaFromModel<IAmAArea>(model, position));

			Assert.Contains(model.GetType().Name, exception.Message);
			Assert.Contains("No area can be built", exception.Message);
		}

		[Fact]
		public void GetAreaFromModelOfT_UsesTheGivenPosition_InsteadOfTheModelPosition()
		{
			var model = new SimpleAreaModel { Width = 1, Height = 1, Position = CreatePositionModel() };
			var position = new Position { Coordinates = new Vector2(100, 200) };

			var result = CreateService().GetAreaFromModel<SimpleArea>(model, position);

			Assert.Same(position, result.Position);
		}

		[Fact]
		public void GetSubAreaFromModel_CopiesTheSize()
		{
			var result = CreateService().GetSubAreaFromModel(new SubAreaModel { Width = 3, Height = 4 });

			Assert.Equal((3f, 4f), (result.Width, result.Height));
		}

		[Fact]
		public void GetOffsetSubAreaFromModel_CopiesTheSizeAndOffsets()
		{
			var model = new OffsetSubAreaModel { Width = 3, Height = 4, HorizontalOffset = 5, VerticalOffset = 6 };

			var result = CreateService().GetOffsetSubAreaFromModel(model);

			Assert.Equal((3f, 4f, 5f, 6f), (result.Width, result.Height, result.HorizontalOffset, result.VerticalOffset));
		}

		[Fact]
		public void GetSubAreaFromModelOfT_ReturnsASubArea_ForASubAreaModel()
		{
			var result = CreateService().GetSubAreaFromModel<SubAreaBase>(new SubAreaModel { Width = 3, Height = 4 });

			var subArea = Assert.IsType<SubArea>(result);
			Assert.Equal((3f, 4f), (subArea.Width, subArea.Height));
		}

		[Fact]
		public void GetSubAreaFromModelOfT_ReturnsAnOffsetSubArea_ForAnOffsetSubAreaModel()
		{
			var model = new OffsetSubAreaModel { Width = 3, Height = 4, HorizontalOffset = 5, VerticalOffset = 6 };

			var result = CreateService().GetSubAreaFromModel<SubAreaBase>(model);

			var offsetSubArea = Assert.IsType<OffsetSubArea>(result);
			Assert.Equal((5f, 6f), (offsetSubArea.HorizontalOffset, offsetSubArea.VerticalOffset));
		}

		[Fact]
		public void GetSubAreaFromModelOfT_Throws_WhenTheModelMakesAnotherType()
		{
			var exception = Assert.Throws<InvalidCastException>(() => CreateService().GetSubAreaFromModel<OffsetSubArea>(new SubAreaModel { Width = 3, Height = 4 }));

			Assert.Contains(nameof(SubAreaModel), exception.Message);
			Assert.Contains(nameof(OffsetSubArea), exception.Message);
		}

		[Fact]
		public void GetAreaFromModel_Throws_WhenTheModelIsNull()
		{
			_ = Assert.Throws<ArgumentNullException>(() => CreateService().GetAreaFromModel(null!));
		}

		[Fact]
		public void GetSubAreaFromModel_Throws_WhenTheModelIsNull()
		{
			_ = Assert.Throws<ArgumentNullException>(() => CreateService().GetSubAreaFromModel<SubAreaBase>(null!));
		}
	}
}
