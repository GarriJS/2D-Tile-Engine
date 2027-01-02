using Engine.RunTime;

namespace EngineTests.RunTime
{
	public sealed class XorShiftRandomTests
	{
		[Fact]
		public void GetRandomInt_StaysWithinTheBounds_IncludingBoth()
		{
			var state = 1u;
			var results = new HashSet<int>();

			for (var i = 0; i < 1000; i++)
				_ = results.Add(XorShiftRandom.GetRandomInt(ref state, 3, 5));

			Assert.Equal([3, 4, 5], results.Order());
		}

		[Fact]
		public void GetRandomInt_GivesTheSameNumbers_ForTheSameState()
		{
			var first = 42u;
			var second = 42u;

			var firstResults = Enumerable.Range(0, 10).Select(e => XorShiftRandom.GetRandomInt(ref first, 0, 1000)).ToArray();
			var secondResults = Enumerable.Range(0, 10).Select(e => XorShiftRandom.GetRandomInt(ref second, 0, 1000)).ToArray();

			Assert.Equal(firstResults, secondResults);
			Assert.Equal(first, second);
		}

		[Fact]
		public void GetRandomInt_MovesTheStateOn_EvenFromZero()
		{
			var state = 0u;

			_ = XorShiftRandom.GetRandomInt(ref state, 0, 10);
			var afterFirst = state;
			_ = XorShiftRandom.GetRandomInt(ref state, 0, 10);

			Assert.NotEqual(0u, afterFirst);
			Assert.NotEqual(afterFirst, state);
		}

		[Fact]
		public void GetRandomInt_HandlesTheWholeIntRange()
		{
			var state = 7u;

			for (var i = 0; i < 100; i++)
				_ = XorShiftRandom.GetRandomInt(ref state, int.MinValue, int.MaxValue);

			Assert.Equal(int.MaxValue, XorShiftRandom.GetRandomInt(ref state, int.MaxValue, int.MaxValue));
		}

		[Fact]
		public void GetRandomInt_Throws_WhenTheLowerBoundIsAboveTheUpperBound()
		{
			var state = 1u;

			_ = Assert.Throws<ArgumentOutOfRangeException>(() => XorShiftRandom.GetRandomInt(ref state, 5, 4));
		}
	}
}
