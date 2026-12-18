using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Services;
using Engine.Debugging.Enums;
using Engine.Debugging.Services.Contracts;
using Moq;

namespace EngineTests.Core.Initialization
{
	public class ModelProcessingServiceTests
	{
		private sealed record Input(int Value);

		private sealed record Unmapped;

		private static ModelProcessingService CreateService()
		{
			var result = new ModelProcessingService(new Mock<ILoggingService>().Object);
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

			var exception = Assert.Throws<InvalidOperationException>(() => service.InvokeModel<string>(new Unmapped()));

			Assert.Contains(nameof(Unmapped), exception.Message);
		}

		[Fact]
		public void InvokeModel_Throws_WhenTheResultHasAnotherType()
		{
			var service = CreateService();

			var exception = Assert.Throws<InvalidOperationException>(() => service.InvokeModel<int>(new Input(2)));

			Assert.Contains(nameof(String), exception.Message);
			Assert.Contains(nameof(Int32), exception.Message);
		}

		[Fact]
		public void ProcessInitialModels_ProcessesMappedModels_AndSkipsTheRest()
		{
			var processed = new List<int>();
			var service = new ModelProcessingService(new Mock<ILoggingService>().Object);
			service.AddModelProcessor(ModelProcessor.For<Input, Input>(e => { processed.Add(e.Value); return e; }));

			service.ProcessInitialModels([new Input(1), null!, new Unmapped(), new Input(2)]);

			Assert.Equal([1, 2], processed);
		}

		[Fact]
		public void ProcessInitialModels_LogsAWarning_ForAModelWithNoProcessor()
		{
			var loggingService = new Mock<ILoggingService>();
			var service = new ModelProcessingService(loggingService.Object);

			service.ProcessInitialModels([new Unmapped()]);

			loggingService.Verify(e => e.Log(LogLevel.Warn, nameof(ModelProcessingService), It.Is<string>(message => message.Contains(nameof(Unmapped)))), Times.Once);
		}

		[Fact]
		public void TryInvokeModel_RethrowsTheProcessorsException_WithoutWrappingIt()
		{
			var service = new ModelProcessingService(new Mock<ILoggingService>().Object);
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
