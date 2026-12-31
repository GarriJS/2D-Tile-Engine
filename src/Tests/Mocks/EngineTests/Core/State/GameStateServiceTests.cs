using Engine.Core.State;
using Engine.Debugging.Enums;
using Engine.Debugging.Services.Contracts;
using Moq;

namespace EngineTests.Core.State
{
	public class GameStateServiceTests
	{
		[Fact]
		public void ChangeGameStateFlagState_NotifiesEveryListener_WhenAListenerUnsubscribesWhileBeingNotified()
		{
			var service = new GameStateService(new Mock<ILoggingService>().Object);
			_ = service.CreateGameStateFlag("Paused", false);
			var notified = new List<string>();
			Action<bool>? first = null;
			first = value =>
			{
				notified.Add("first");
				service.UnsubscribeToFlag("Paused", first!);
			};
			service.SubscribeToFlag("Paused", first);
			service.SubscribeToFlag("Paused", value => notified.Add("second"));

			_ = service.ChangeGameStateFlagState("Paused", true);

			Assert.Equal(["first", "second"], notified);
		}

		[Fact]
		public void CreateGameStateFlag_ReturnsTrue_AndStoresTheInitialValue()
		{
			var service = new GameStateService(new Mock<ILoggingService>().Object);

			var created = service.CreateGameStateFlag("Paused", true);

			Assert.True(created);
			Assert.True(service.CheckGameStateFlagValue("Paused", out var value));
			Assert.True(value);
		}

		[Fact]
		public void CreateGameStateFlag_LogsAWarningNamingTheFlag_WhenTheFlagExists()
		{
			var loggingService = new Mock<ILoggingService>();
			var service = new GameStateService(loggingService.Object);
			_ = service.CreateGameStateFlag("Paused", true);

			_ = service.CreateGameStateFlag("Paused", false);

			loggingService.Verify(e => e.Log(LogLevel.Warn, nameof(GameStateService), It.Is<string>(message => message.Contains("'Paused'"))), Times.Once);
		}

		[Fact]
		public void CreateGameStateFlag_ReturnsFalse_AndKeepsTheValue_WhenTheFlagExists()
		{
			var service = new GameStateService(new Mock<ILoggingService>().Object);
			_ = service.CreateGameStateFlag("Paused", true);

			var created = service.CreateGameStateFlag("Paused", false);

			Assert.False(created);
			_ = service.CheckGameStateFlagValue("Paused", out var value);
			Assert.True(value);
		}

		[Fact]
		public void CheckGameStateFlagValue_ReturnsFalse_ForAnUnknownFlag()
		{
			var service = new GameStateService(new Mock<ILoggingService>().Object);

			var found = service.CheckGameStateFlagValue("Missing", out var value);

			Assert.False(found);
			Assert.False(value);
		}

		[Fact]
		public void FlagNames_AreNotCaseSensitive()
		{
			var service = new GameStateService(new Mock<ILoggingService>().Object);
			_ = service.CreateGameStateFlag("Paused", true);

			Assert.True(service.CheckGameStateFlagValue("PAUSED", out var value));
			Assert.True(value);
			Assert.False(service.CreateGameStateFlag("paused", false));
		}

		[Fact]
		public void ChangeGameStateFlagState_UpdatesTheValue()
		{
			var service = new GameStateService(new Mock<ILoggingService>().Object);
			_ = service.CreateGameStateFlag("Paused", false);

			var changed = service.ChangeGameStateFlagState("Paused", true);

			Assert.True(changed);
			_ = service.CheckGameStateFlagValue("Paused", out var value);
			Assert.True(value);
		}

		[Fact]
		public void ChangeGameStateFlagState_NotifiesSubscribers_WhenTheNameUsesDifferentCasing()
		{
			var service = new GameStateService(new Mock<ILoggingService>().Object);
			_ = service.CreateGameStateFlag("Paused", false);
			var count = 0;
			service.SubscribeToFlag("Paused", _ => count++);

			_ = service.ChangeGameStateFlagState("PAUSED", true);

			Assert.Equal(1, count);
		}

		[Fact]
		public void ChangeGameStateFlagState_ReturnsFalse_ForAnUnknownFlag()
		{
			var service = new GameStateService(new Mock<ILoggingService>().Object);

			Assert.False(service.ChangeGameStateFlagState("Missing", true));
		}

		[Fact]
		public void ChangeGameStateFlagState_ReturnsFalse_WhenTheValueIsUnchanged()
		{
			var service = new GameStateService(new Mock<ILoggingService>().Object);
			_ = service.CreateGameStateFlag("Paused", true);

			Assert.False(service.ChangeGameStateFlagState("Paused", true));
		}

		[Fact]
		public void ChangeGameStateFlagState_NotifiesSubscribersWithTheNewValue()
		{
			var service = new GameStateService(new Mock<ILoggingService>().Object);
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
			var service = new GameStateService(new Mock<ILoggingService>().Object);
			_ = service.CreateGameStateFlag("Paused", false);
			var received = new List<bool>();
			service.SubscribeToFlag("Paused", received.Add);

			_ = service.ChangeGameStateFlagState("Paused", false);

			Assert.Empty(received);
		}

		[Fact]
		public void ChangeGameStateFlagState_NotifiesEverySubscriber_ButNotOtherFlags()
		{
			var service = new GameStateService(new Mock<ILoggingService>().Object);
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
			var service = new GameStateService(new Mock<ILoggingService>().Object);
			_ = service.CreateGameStateFlag("Paused", false);
			var removedCount = 0;
			var keptCount = 0;
			void removed(bool _) => removedCount++;
			service.SubscribeToFlag("Paused", removed);
			service.SubscribeToFlag("Paused", _ => keptCount++);

			service.UnsubscribeToFlag("Paused", removed);
			_ = service.ChangeGameStateFlagState("Paused", true);

			Assert.Equal((0, 1), (removedCount, keptCount));
		}

		[Fact]
		public void UnsubscribeToFlag_DoesNothing_ForAFlagWithoutSubscribers()
		{
			var service = new GameStateService(new Mock<ILoggingService>().Object);

			var exception = Record.Exception(() => service.UnsubscribeToFlag("Missing", _ => { }));

			Assert.Null(exception);
		}

		[Fact]
		public void ClearSubscriptions_StopsNotifyingEverySubscriber()
		{
			var service = new GameStateService(new Mock<ILoggingService>().Object);
			_ = service.CreateGameStateFlag("Paused", false);
			var count = 0;
			service.SubscribeToFlag("Paused", _ => count++);
			service.SubscribeToFlag("Paused", _ => count++);

			service.ClearSubscriptions("Paused");
			_ = service.ChangeGameStateFlagState("Paused", true);

			Assert.Equal(0, count);
		}

		[Fact]
		public void ClearSubscriptions_DoesNothing_ForAFlagWithoutSubscribers()
		{
			var service = new GameStateService(new Mock<ILoggingService>().Object);

			var exception = Record.Exception(() => service.ClearSubscriptions("Missing"));

			Assert.Null(exception);
		}
	}
}
