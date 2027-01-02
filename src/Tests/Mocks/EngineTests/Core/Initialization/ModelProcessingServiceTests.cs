using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Services;
using Engine.Debugging.Enums;
using Moq;
using static EngineTests.Debugging.LoggingTestHelpers;

namespace EngineTests.Core.Initialization
{
	public sealed class ModelProcessingServiceTests
	{
		private static ModelProcessingService CreateService()
		{
			var result = new ModelProcessingService(CreateLoggingService().Object);
			result.AddModelProcessor(ModelProcessor.For<Input, string>(e => $"processed {e.Value}"));

			return result;
		}

		[Fact]
		public void ModelProcessorFor_Throws_WhenThereIsNoFunction()
		{
			Assert.Throws<ArgumentNullException>(() => ModelProcessor.For<Input, string>(null!));
		}

		[Fact]
		public void ModelProcessorProcess_Throws_WhenTheModelIsOfAnotherType()
		{
			var processor = ModelProcessor.For<Input, string>(e => $"processed {e.Value}");

			Assert.Throws<InvalidCastException>(() => processor.Process(new Unmapped()));
		}

		[Fact]
		public void AddModelProcessor_Throws_WhenTheTypeIsAlreadyMapped()
		{
			var service = CreateService();

			var exception = Assert.Throws<ArgumentException>(() => service.AddModelProcessor(ModelProcessor.For<Input, int>(e => e.Value)));

			Assert.Contains(nameof(Input), exception.Message);
		}

		[Fact]
		public void GetModelProcessorForType_ReturnsTheProcessor_ForAMappedType()
		{
			var service = CreateService();

			var result = service.GetModelProcessorForType(typeof(Input));

			Assert.Equal(typeof(Input), result!.ModelType);
			Assert.Equal("processed 4", result.Process(new Input(4)));
		}

		[Fact]
		public void GetModelProcessorForType_UsesTheBaseTypesProcessor_WhenTheTypeHasNone()
		{
			var service = CreateService();
			var baseProcessor = ModelProcessor.For<BaseTestModel, string>(e => "base");
			service.AddModelProcessor(baseProcessor);

			var result = service.GetModelProcessorForType(typeof(FurtherDerivedTestModel));

			Assert.Same(baseProcessor, result);
		}

		[Fact]
		public void GetModelProcessorForType_UsesTheNearestBaseTypesProcessor()
		{
			var service = CreateService();
			service.AddModelProcessor(ModelProcessor.For<BaseTestModel, string>(e => "base"));
			var derivedProcessor = ModelProcessor.For<DerivedTestModel, string>(e => "derived");
			service.AddModelProcessor(derivedProcessor);

			var result = service.GetModelProcessorForType(typeof(FurtherDerivedTestModel));

			Assert.Same(derivedProcessor, result);
		}

		[Fact]
		public void GetModelProcessorForType_PrefersTheTypesOwnProcessor()
		{
			var service = CreateService();
			service.AddModelProcessor(ModelProcessor.For<BaseTestModel, string>(e => "base"));
			var ownProcessor = ModelProcessor.For<FurtherDerivedTestModel, string>(e => "own");
			service.AddModelProcessor(ownProcessor);

			var result = service.GetModelProcessorForType(typeof(FurtherDerivedTestModel));

			Assert.Same(ownProcessor, result);
		}

		[Fact]
		public void GetModelProcessorForType_FindsAProcessorAddedAfterAnEarlierLookup()
		{
			var service = CreateService();
			service.AddModelProcessor(ModelProcessor.For<BaseTestModel, string>(e => "base"));
			_ = service.GetModelProcessorForType(typeof(FurtherDerivedTestModel));
			var derivedProcessor = ModelProcessor.For<DerivedTestModel, string>(e => "derived");
			service.AddModelProcessor(derivedProcessor);

			var result = service.GetModelProcessorForType(typeof(FurtherDerivedTestModel));

			Assert.Same(derivedProcessor, result);
		}

		[Fact]
		public void InvokeModel_BuildsADerivedModel_WithTheBaseTypesProcessor()
		{
			var service = CreateService();
			service.AddModelProcessor(ModelProcessor.For<BaseTestModel, string>(e => $"base {e.Value}"));

			var result = service.InvokeModel<string>(new DerivedTestModel { Value = 3 });

			Assert.Equal("base 3", result);
		}

		[Fact]
		public void GetModelProcessorForType_ReturnsNull_ForAnUnmappedType()
		{
			var service = CreateService();

			Assert.Null(service.GetModelProcessorForType(typeof(Unmapped)));
		}

		[Fact]
		public void TryInvokeModel_ReturnsTheProcessorResult()
		{
			var service = CreateService();

			var invoked = service.TryInvokeModel(new Input(2), out var result);

			Assert.True(invoked);
			Assert.Equal("processed 2", result);
		}

		[Fact]
		public void TryInvokeModel_ReturnsFalse_ForAnUnmappedModel()
		{
			var service = CreateService();

			var invoked = service.TryInvokeModel(new Unmapped(), out var result);

			Assert.False(invoked);
			Assert.Null(result);
		}

		[Fact]
		public void TryInvokeModel_ReturnsFalse_ForANullModel()
		{
			var service = CreateService();

			var invoked = service.TryInvokeModel(null!, out var result);

			Assert.False(invoked);
			Assert.Null(result);
		}

		[Fact]
		public void TryInvokeModelOfT_ReturnsTheTypedResult()
		{
			var service = CreateService();

			var invoked = service.TryInvokeModel<string>(new Input(2), out var result);

			Assert.True(invoked);
			Assert.Equal("processed 2", result);
		}

		[Fact]
		public void TryInvokeModelOfT_ReturnsFalse_WhenTheResultHasAnotherType()
		{
			var service = CreateService();

			var invoked = service.TryInvokeModel<int>(new Input(2), out var result);

			Assert.False(invoked);
			Assert.Equal(0, result);
		}

		[Fact]
		public void InvokeModel_ReturnsTheTypedResult()
		{
			var service = CreateService();

			var result = service.InvokeModel<string>(new Input(2));

			Assert.Equal("processed 2", result);
		}

		[Fact]
		public void InvokeModel_Throws_WhenTheModelIsUnmapped()
		{
			var service = CreateService();

			var exception = Assert.Throws<ArgumentException>(() => service.InvokeModel<string>(new Unmapped()));

			Assert.Contains(nameof(Unmapped), exception.Message);
		}

		[Fact]
		public void InvokeModel_Throws_WhenTheResultHasAnotherType()
		{
			var service = CreateService();

			var exception = Assert.Throws<InvalidCastException>(() => service.InvokeModel<int>(new Input(2)));

			Assert.Contains(nameof(String), exception.Message);
			Assert.Contains(nameof(Int32), exception.Message);
		}

		[Fact]
		public void ProcessInitialModels_ProcessesMappedModels_AndSkipsTheRest()
		{
			var processed = new List<int>();
			var service = new ModelProcessingService(CreateLoggingService().Object);
			service.AddModelProcessor(ModelProcessor.For<Input, Input>(e => { processed.Add(e.Value); return e; }));

			service.ProcessInitialModels([new Input(1), null!, new Unmapped(), new Input(2)]);

			Assert.Equal([1, 2], processed);
		}

		[Fact]
		public void ProcessInitialModels_LogsAWarning_ForAModelWithNoProcessor()
		{
			var loggingService = CreateLoggingService();
			var service = new ModelProcessingService(loggingService.Object);

			service.ProcessInitialModels([new Unmapped()]);

			loggingService.Verify(e => e.Log(LogLevel.Warn, nameof(ModelProcessingService), It.Is<string>(message => message.Contains(nameof(Unmapped)))), Times.Once);
		}

		[Fact]
		public void TryInvokeModel_RethrowsTheProcessorsException_WithoutWrappingIt()
		{
			var service = new ModelProcessingService(CreateLoggingService().Object);
			service.AddModelProcessor(ModelProcessor.For<Input, int>(e => throw new ArgumentException("bad input")));

			var exception = Assert.Throws<ArgumentException>(() => service.TryInvokeModel(new Input(1), out _));

			Assert.Equal("bad input", exception.Message);
		}

		[Fact]
		public void ProcessInitialModels_DoesNothing_WhenThereAreNoModels()
		{
			var service = CreateService();

			var exception = Record.Exception(() => service.ProcessInitialModels(null!));

			Assert.Null(exception);
		}
	}
}
