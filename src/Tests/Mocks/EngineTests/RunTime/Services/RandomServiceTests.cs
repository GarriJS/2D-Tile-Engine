using Engine.RunTime.Services;

namespace EngineTests.RunTime.Services
{
	public sealed class RandomServiceTests
	{
		[Theory]
		[InlineData(5)]
		[InlineData(int.MaxValue)]
		[InlineData(int.MinValue)]
		public void GetRandomInt_ReturnsTheBound_WhenBothBoundsAreTheSame(int bound)
		{
			var service = new RandomService();

			var result = service.GetRandomInt(bound, bound);

			Assert.Equal(bound, result);
		}

		[Fact]
		public void GetRandomInt_StaysWithinTheBounds_WhenTheUpperBoundIsTheLargestInt()
		{
			var service = new RandomService();

			for (var i = 0; i < 100; i++)
			{
				var result = service.GetRandomInt(int.MaxValue - 1, int.MaxValue);

				Assert.InRange(result, int.MaxValue - 1, int.MaxValue);
			}
		}

		[Fact]
		public void GetRandomInt_CanReturnBothBounds()
		{
			var service = new RandomService();
			var seen = new HashSet<int>();

			for (var i = 0; i < 1000; i++)
				_ = seen.Add(service.GetRandomInt(0, 1));

			Assert.Equal([0, 1], seen.Order());
		}

		[Fact]
		public void GetRandomInt_Throws_WhenTheLowerBoundIsAboveTheUpperBound()
		{
			var service = new RandomService();

			_ = Assert.Throws<ArgumentOutOfRangeException>(() => service.GetRandomInt(2, 1));
		}

		[Fact]
		public void GetRandomState_GivesDifferentStates_AcrossCalls()
		{
			var service = new RandomService();
			var states = new HashSet<uint>();

			for (var i = 0; i < 20; i++)
				_ = states.Add(service.GetRandomState());

			Assert.True(1 < states.Count);
		}
	}
}
