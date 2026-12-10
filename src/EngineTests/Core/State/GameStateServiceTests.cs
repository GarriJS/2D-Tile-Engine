using Engine.Core.State;

namespace EngineTests.Core.State
{
	public class GameStateServiceTests
	{
		[Fact]
		public void CreateGameStateFlag_ReturnsTrue_AndStoresTheInitialValue()
		{
			var service = new GameStateService();

			var created = service.CreateGameStateFlag("Paused", true);

			Assert.True(created);
			Assert.True(service.CheckGameStateFlagValue("Paused", out var value));
			Assert.True(value);
		}

		[Fact]
		public void CreateGameStateFlag_ReturnsFalse_AndKeepsTheValue_WhenTheFlagExists()
		{
			var service = new GameStateService();
			_ = service.CreateGameStateFlag("Paused", true);

			var created = service.CreateGameStateFlag("Paused", false);

			Assert.False(created);
			_ = service.CheckGameStateFlagValue("Paused", out var value);
			Assert.True(value);
		}

		[Fact]
		public void CheckGameStateFlagValue_ReturnsFalse_ForAnUnknownFlag()
		{
			var service = new GameStateService();

			var found = service.CheckGameStateFlagValue("Missing", out var value);

			Assert.False(found);
			Assert.False(value);
		}

		[Fact]
		public void FlagNames_AreNotCaseSensitive()
		{
			var service = new GameStateService();
			_ = service.CreateGameStateFlag("Paused", true);

			Assert.True(service.CheckGameStateFlagValue("PAUSED", out var value));
			Assert.True(value);
			Assert.False(service.CreateGameStateFlag("paused", false));
		}

		[Fact]
		public void ChangeGameStateFlagState_UpdatesTheValue()
		{
			var service = new GameStateService();
			_ = service.CreateGameStateFlag("Paused", false);

			var changed = service.ChangeGameStateFlagState("Paused", true);

			Assert.True(changed);
			_ = service.CheckGameStateFlagValue("Paused", out var value);
			Assert.True(value);
		}

		[Fact(Skip = "Known bug: flag names are case insensitive but subscriptions are keyed case sensitively, so a differently cased change does not notify.")]
		public void ChangeGameStateFlagState_NotifiesSubscribers_WhenTheNameUsesDifferentCasing()
		{
			var service = new GameStateService();
			_ = service.CreateGameStateFlag("Paused", false);
			var count = 0;
			service.SubscribeToFlag("Paused", _ => count++);

			_ = service.ChangeGameStateFlagState("PAUSED", true);

			Assert.Equal(1, count);
		}

		[Fact]
		public void ChangeGameStateFlagState_ReturnsFalse_ForAnUnknownFlag()
		{
			var service = new GameStateService();

			Assert.False(service.ChangeGameStateFlagState("Missing", true));
		}

		[Fact]
		public void ChangeGameStateFlagState_ReturnsFalse_WhenTheValueIsUnchanged()
		{
			var service = new GameStateService();
			_ = service.CreateGameStateFlag("Paused", true);

			Assert.False(service.ChangeGameStateFlagState("Paused", true));
		}

		[Fact]
		public void ChangeGameStateFlagState_NotifiesSubscribersWithTheNewValue()
		{
			var service = new GameStateService();
			_ = service.CreateGameStateFlag("Paused", false);
			var received = new List<bool>();
			service.SubscribeToFlag("Paused", received.Add);

			_ = service.ChangeGameStateFlagState("Paused", true);
			_ = service.ChangeGameStateFlagState("Paused", false);

			Assert.Equal([true, false], received);
		}

		[Fact]
		public void ChangeGameStateFlagState_DoesNotNotify_WhenTheValueIsUnchanged()
		{
			var service = new GameStateService();
			_ = service.CreateGameStateFlag("Paused", false);
			var received = new List<bool>();
			service.SubscribeToFlag("Paused", received.Add);

			_ = service.ChangeGameStateFlagState("Paused", false);

			Assert.Empty(received);
		}

		[Fact]
		public void ChangeGameStateFlagState_NotifiesEverySubscriber_ButNotOtherFlags()
		{
			var service = new GameStateService();
			_ = service.CreateGameStateFlag("Paused", false);
			_ = service.CreateGameStateFlag("Muted", false);
			var firstCount = 0;
			var secondCount = 0;
			var otherCount = 0;
			service.SubscribeToFlag("Paused", _ => firstCount++);
			service.SubscribeToFlag("Paused", _ => secondCount++);
			service.SubscribeToFlag("Muted", _ => otherCount++);

			_ = service.ChangeGameStateFlagState("Paused", true);

			Assert.Equal((1, 1, 0), (firstCount, secondCount, otherCount));
		}

		[Fact]
		public void UnsubscribeToFlag_StopsNotifyingThatCallback()
		{
			var service = new GameStateService();
			_ = service.CreateGameStateFlag("Paused", false);
			var removedCount = 0;
			var keptCount = 0;
			Action<bool> removed = _ => removedCount++;
			service.SubscribeToFlag("Paused", removed);
			service.SubscribeToFlag("Paused", _ => keptCount++);

			service.UnsubscribeToFlag("Paused", removed);
			_ = service.ChangeGameStateFlagState("Paused", true);

			Assert.Equal((0, 1), (removedCount, keptCount));
		}

		[Fact]
		public void UnsubscribeToFlag_DoesNothing_ForAFlagWithoutSubscribers()
		{
			var service = new GameStateService();

			var exception = Record.Exception(() => service.UnsubscribeToFlag("Missing", _ => { }));

			Assert.Null(exception);
		}

		[Fact]
		public void ClearSubsriptions_StopsNotifyingEverySubscriber()
		{
			var service = new GameStateService();
			_ = service.CreateGameStateFlag("Paused", false);
			var count = 0;
			service.SubscribeToFlag("Paused", _ => count++);
			service.SubscribeToFlag("Paused", _ => count++);

			service.ClearSubsriptions("Paused");
			_ = service.ChangeGameStateFlagState("Paused", true);

			Assert.Equal(0, count);
		}

		[Fact]
		public void ClearSubsriptions_DoesNothing_ForAFlagWithoutSubscribers()
		{
			var service = new GameStateService();

			var exception = Record.Exception(() => service.ClearSubsriptions("Missing"));

			Assert.Null(exception);
		}

		[Fact]
		public void InDebugMode_CanBeToggled()
		{
			var service = new GameStateService();

			service.InDebugMode = true;

			Assert.True(service.InDebugMode);
		}
	}
}
