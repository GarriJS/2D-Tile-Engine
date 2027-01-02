using Engine.RunTime.Models;

namespace EngineTests.RunTime
{
	public sealed class RunTimeCollectionTests
	{
		private static RunTimeCollection<Item> CreateCollection(params Item[] items)
		{
			var result = new RunTimeCollection<Item>
			{
				KeyFunction = item => item.Key
			};

			foreach (var item in items)
				result.AddModel(item);

			return result;
		}

		/// <summary>
		/// Visits the collection once and returns what was visited, running the step on each item first.
		/// </summary>
		private static List<Item> Visit(RunTimeCollection<Item> collection, Action<Item>? step = null)
		{
			var visited = new List<Item>();
			collection.ForEachActive(item =>
			{
				visited.Add(item);
				step?.Invoke(item);
			});

			return visited;
		}

		[Fact]
		public void ForEachActive_AllocatesNothing_WithAStaticActionAndState()
		{
			var collection = CreateCollection(new Item("a", 1), new Item("b", 2), new Item("c", 2), new Item("d", 5));
			var counter = new int[1];
			Action<Item, int[]> count = static (item, state) => state[0]++;
			collection.ForEachActive(count, counter);

			var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
			collection.ForEachActive(count, counter);
			var allocated = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;

			Assert.Equal(0, allocated);
			Assert.Equal(8, counter[0]);
		}

		[Fact]
		public void ForEachActive_VisitsKeysInOrder_AfterKeysAreAddedAndRemoved()
		{
			var collection = CreateCollection(new Item("five", 5), new Item("one", 1));
			var removed = new Item("three", 3);
			collection.AddModel(removed);
			collection.AddModel(new Item("minus", -2));
			collection.RemoveModel(removed);
			collection.AddModel(new Item("four", 4));

			var visited = Visit(collection);

			Assert.Equal(["minus", "one", "four", "five"], visited.Select(e => e.Name));
		}

		[Fact]
		public void RemoveModel_RemovesTheModel_WhenItsKeyChangedSinceItWasAdded()
		{
			var item = new Item("item", 1);
			var collection = CreateCollection(item);
			item.Key = 5;

			collection.RemoveModel(item);

			Assert.Empty(Visit(collection));
		}

		[Fact]
		public void AddModel_MovesTheModel_WhenItsKeyChangedSinceItWasAdded()
		{
			var item = new Item("item", 1);
			var other = new Item("other", 3);
			var collection = CreateCollection(item, other);
			item.Key = 5;

			collection.AddModel(item);

			Assert.Equal([other, item], Visit(collection));
		}

		[Fact]
		public void RemoveModel_RemovesTheModel_WhenItsKeyChangedDuringTheVisit()
		{
			var item = new Item("item", 1);
			var collection = CreateCollection(item);

			_ = Visit(collection, e =>
			{
				e.Key = 5;
				collection.RemoveModel(e);
			});

			Assert.Empty(Visit(collection));
		}

		[Fact]
		public void ForEachActive_VisitsModelsInKeyOrder()
		{
			var first = new Item("first", 1);
			var second = new Item("second", 2);
			var collection = CreateCollection(second, first);

			var visited = Visit(collection);

			Assert.Equal([first, second], visited);
		}

		[Fact]
		public void ForEachActive_PassesTheStateToEveryModel_InKeyOrder()
		{
			var first = new Item("first", 1);
			var second = new Item("second", 2);
			var collection = CreateCollection(second, first);
			var visited = new List<(Item Item, string State)>();

			collection.ForEachActive(static (item, state) => state.Visited.Add((item, state.Label)), (Visited: visited, Label: "state"));

			Assert.Equal([(first, "state"), (second, "state")], visited);
		}

		[Fact]
		public void ForEachActive_AppliesChangesMadeDuringTheVisit_WhenGivenState()
		{
			var first = new Item("first", 1);
			var added = new Item("added", 2);
			var collection = CreateCollection(first);

			collection.ForEachActive(static (item, state) => state.AddModel(state.Added), (Added: added, AddModel: (Action<Item>)collection.AddModel));
			var visited = Visit(collection);

			Assert.Equal([first, added], visited);
		}

		[Fact]
		public void ForEachActive_VisitsModelsOfOneKeyInTheOrderTheyWereAdded()
		{
			var a = new Item("a", 1);
			var b = new Item("b", 1);
			var collection = CreateCollection(b, a);

			var visited = Visit(collection);

			Assert.Equal([b, a], visited);
		}

		[Fact]
		public void AddModel_IgnoresAModelThatIsAlreadyAdded()
		{
			var item = new Item("item", 1);
			var collection = CreateCollection(item, item);

			var visited = Visit(collection);

			Assert.Equal([item], visited);
		}

		[Fact]
		public void RemoveModel_StopsTheModelBeingVisited()
		{
			var kept = new Item("kept", 1);
			var removed = new Item("removed", 1);
			var collection = CreateCollection(kept, removed);

			collection.RemoveModel(removed);

			Assert.Equal([kept], Visit(collection));
		}

		[Fact]
		public void RemoveModel_IgnoresAModelThatWasNeverAdded()
		{
			var item = new Item("item", 1);
			var collection = CreateCollection(item);

			collection.RemoveModel(new Item("stranger", 1));
			collection.RemoveModel(new Item("stranger on another key", 2));

			Assert.Equal([item], Visit(collection));
		}

		[Fact]
		public void AddModel_DuringAVisit_OnTheKeyBeingVisited_IsVisitedFromTheNextVisit()
		{
			var adder = new Item("adder", 1);
			var added = new Item("added", 1);
			var collection = CreateCollection(adder);

			var firstVisit = Visit(collection, e => collection.AddModel(added));

			Assert.Equal([adder], firstVisit);
			Assert.Equal([adder, added], Visit(collection));
		}

		[Fact]
		public void AddModel_DuringAVisit_OnANewKey_IsVisitedFromTheNextVisit()
		{
			var adder = new Item("adder", 1);
			var added = new Item("added", 2);
			var collection = CreateCollection(adder);

			var firstVisit = Visit(collection, e => collection.AddModel(added));

			Assert.Equal([adder], firstVisit);
			Assert.Equal([adder, added], Visit(collection));
		}

		[Fact]
		public void AddModel_DuringAVisit_OnAnExistingKeyNotReachedYet_IsVisitedInTheSameVisit()
		{
			var adder = new Item("adder", 1);
			var later = new Item("later", 2);
			var added = new Item("added", 2);
			var collection = CreateCollection(adder, later);

			var visited = Visit(collection, e =>
			{
				if (e == adder)
					collection.AddModel(added);
			});

			Assert.Equal([adder, later, added], visited);
		}

		[Fact]
		public void AddModel_DuringAVisit_DoesNotDuplicate_WhenTheModelIsAlreadyOnTheKeyBeingVisited()
		{
			var item = new Item("item", 1);
			var collection = CreateCollection(item);

			_ = Visit(collection, e => collection.AddModel(item));

			Assert.Equal([item], Visit(collection));
		}

		[Fact]
		public void AddModel_DuringAVisit_AddsTheModel_AfterRemovingItWhenItWasNotThereYet()
		{
			var existing = new Item("existing", 1);
			var item = new Item("item", 1);
			var collection = CreateCollection(existing);

			_ = Visit(collection, e =>
			{
				collection.RemoveModel(item);
				collection.AddModel(item);
			});

			Assert.Equal([existing, item], Visit(collection));
		}

		[Fact]
		public void RemoveModel_DuringAVisit_SkipsAModelOfTheSameKeyNotVisitedYet()
		{
			var remover = new Item("remover", 1);
			var removed = new Item("removed", 1);
			var collection = CreateCollection(remover, removed);

			var firstVisit = Visit(collection, e =>
			{
				if (e == remover)
					collection.RemoveModel(removed);
			});

			Assert.Equal([remover], firstVisit);
			Assert.Equal([remover], Visit(collection));
		}

		[Fact]
		public void RemoveModel_DuringAVisit_SkipsAModelOfAKeyNotReachedYet()
		{
			var remover = new Item("remover", 1);
			var removed = new Item("removed", 2);
			var collection = CreateCollection(remover, removed);

			var firstVisit = Visit(collection, e =>
			{
				if (e == remover)
					collection.RemoveModel(removed);
			});

			Assert.Equal([remover], firstVisit);
			Assert.Equal([remover], Visit(collection));
		}

		[Fact]
		public void RemoveModel_DuringAVisit_ThenAddModel_KeepsTheModel()
		{
			var item = new Item("item", 1);
			var collection = CreateCollection(item);

			_ = Visit(collection, e =>
			{
				collection.RemoveModel(item);
				collection.AddModel(item);
			});

			Assert.Equal([item], Visit(collection));
		}

		[Fact]
		public void RemoveModel_DuringAVisit_CancelsAnAddToANewKey()
		{
			var adder = new Item("adder", 1);
			var item = new Item("item", 2);
			var collection = CreateCollection(adder);

			_ = Visit(collection, e =>
			{
				collection.AddModel(item);
				collection.RemoveModel(item);
			});

			Assert.Equal([adder], Visit(collection));
		}

		[Fact]
		public void RemoveModel_DuringAVisit_KeepsOtherModelsWaitingForANewKey()
		{
			var adder = new Item("adder", 1);
			var removed = new Item("removed", 2);
			var kept = new Item("kept", 2);
			var collection = CreateCollection(adder);

			_ = Visit(collection, e =>
			{
				collection.AddModel(removed);
				collection.AddModel(kept);
				collection.RemoveModel(removed);
			});

			Assert.Equal([adder, kept], Visit(collection));
		}

		[Fact]
		public void RemoveModel_DuringAVisit_OfTheLastModelOfAKey_StillLetsTheKeyBeUsedAgain()
		{
			var item = new Item("item", 1);
			var collection = CreateCollection(item);

			_ = Visit(collection, e => collection.RemoveModel(item));

			Assert.Empty(Visit(collection));

			collection.AddModel(item);

			Assert.Equal([item], Visit(collection));
		}

		[Fact]
		public void RemoveModel_DuringAVisit_OfTheLastModelOfAKey_ThenAddingToIt_KeepsTheKey()
		{
			var remover = new Item("remover", 1);
			var item = new Item("item", 2);
			var replacement = new Item("replacement", 2);
			var collection = CreateCollection(remover, item);

			_ = Visit(collection, e =>
			{
				if (e != remover)
					return;

				collection.RemoveModel(item);
				collection.AddModel(replacement);
			});

			Assert.Equal([remover, replacement], Visit(collection));
		}

		[Fact]
		public void MovingAModelToAnotherKey_DuringAVisit_TakesEffectFromTheNextVisit()
		{
			var mover = new Item("mover", 1);
			var other = new Item("other", 2);
			var collection = CreateCollection(mover, other);

			var firstVisit = Visit(collection, e =>
			{
				if (e != mover)
					return;

				collection.RemoveModel(mover);
				mover.Key = 3;
				collection.AddModel(mover);
			});

			Assert.Equal([mover, other], firstVisit);
			Assert.Equal([other, mover], Visit(collection));
		}

		[Fact]
		public void AddModel_DuringAVisit_MovesAModelJustAddedToTheKeyBeingVisited_WhenItsKeyChanged()
		{
			var adder = new Item("adder", 1);
			var other = new Item("other", 2);
			var added = new Item("added", 1);
			var collection = CreateCollection(adder, other);

			_ = Visit(collection, e =>
			{
				if (e != adder)
					return;

				collection.AddModel(added);
				added.Key = 3;
				collection.AddModel(added);
			});

			Assert.Equal([adder, other, added], Visit(collection));
		}

		[Fact]
		public void RemoveModel_DuringAVisit_RemovesAModelJustAddedAndMoved()
		{
			var adder = new Item("adder", 1);
			var added = new Item("added", 1);
			var collection = CreateCollection(adder);

			_ = Visit(collection, e =>
			{
				collection.AddModel(added);
				added.Key = 3;
				collection.AddModel(added);
				collection.RemoveModel(added);
			});

			Assert.Equal([adder], Visit(collection));
		}

		[Fact]
		public void ForEachActive_Throws_WhenCalledFromInsideItsOwnVisit()
		{
			var collection = CreateCollection(new Item("item", 1));

			var exception = Assert.Throws<InvalidOperationException>(() => Visit(collection, e => Visit(collection)));

			Assert.Contains("already being visited", exception.Message);
		}

		[Fact]
		public void ForEachActive_FinishesItsBookkeeping_WhenTheActionThrows()
		{
			var thrower = new Item("thrower", 1);
			var addedBeforeThrow = new Item("added before the throw", 1);
			var collection = CreateCollection(thrower);

			_ = Assert.Throws<InvalidOperationException>(() => Visit(collection, e =>
			{
				collection.AddModel(addedBeforeThrow);

				throw new InvalidOperationException("Boom");
			}));

			// The visit is over, so a new key is added straight away rather than waiting for a visit that never ends.
			var addedAfterThrow = new Item("added after the throw", 2);
			collection.AddModel(addedAfterThrow);

			Assert.Equal([thrower, addedBeforeThrow, addedAfterThrow], Visit(collection));
		}

		[Fact]
		public void ForEachActive_Throws_WhenThereIsNoAction()
		{
			var collection = CreateCollection();

			Assert.Throws<ArgumentNullException>(() => collection.ForEachActive(null!));
		}
	}
}
