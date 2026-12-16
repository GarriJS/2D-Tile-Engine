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
			result.AddModelProcessor(typeof(Input), (Input e) => $"processed {e.Value}");

			return result;
		}

		[Fact]
		public void AddModelProcessor_Throws_WhenTheTypeIsAlreadyMapped()
		{
			var service = CreateService();

			Assert.Throws<ArgumentException>(() => service.AddModelProcessor(typeof(Input), (Input e) => e.Value));
		}

		[Fact]
		public void GetModelProcessorsForType_ReturnsTheProcessor_ForAMappedType()
		{
			var service = CreateService();

			var result = service.GetModelProcessorsForType(typeof(Input));

			Assert.Equal("processed 4", result!.DynamicInvoke(new Input(4)));
		}

		[Fact]
		public void GetModelProcessorsForType_ReturnsNull_ForAnUnmappedType()
		{
			var service = CreateService();

			Assert.Null(service.GetModelProcessorsForType(typeof(Unmapped)));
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
		public void TryInvokeModelOrThrow_ReturnsTheTypedResult()
		{
			var service = CreateService();

			var invoked = service.TryInvokeModelOrThrow<string>(new Input(2), out var result);

			Assert.True(invoked);
			Assert.Equal("processed 2", result);
		}

		[Fact]
		public void TryInvokeModelOrThrow_Throws_WhenTheModelIsUnmapped()
		{
			var service = CreateService();

			Assert.Throws<Exception>(() => service.TryInvokeModelOrThrow<string>(new Unmapped(), out _));
		}

		[Fact]
		public void TryInvokeModelOrThrow_Throws_WhenTheResultHasAnotherType()
		{
			var service = CreateService();

			Assert.Throws<Exception>(() => service.TryInvokeModelOrThrow<int>(new Input(2), out _));
		}

		[Fact]
		public void ProcessInitialModels_ProcessesMappedModels_AndSkipsTheRest()
		{
			var processed = new List<int>();
			var service = new ModelProcessingService(new Mock<ILoggingService>().Object);
			service.AddModelProcessor(typeof(Input), (Input e) => { processed.Add(e.Value); return e; });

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
			service.AddModelProcessor(typeof(Input), new Func<Input, int>(e => throw new ArgumentException("bad input")));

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
