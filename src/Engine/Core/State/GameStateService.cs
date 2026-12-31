using Engine.Core.State.Contracts;
using Engine.Debugging.Enums;
using Engine.Debugging.Services.Contracts;
using System;
using System.Collections.Generic;

namespace Engine.Core.State
{
	/// <summary>
	/// Keeps the game state flags and their subscribers in memory, logging misuse such as creating a flag twice.
	/// </summary>
	/// <param name="loggingService">The logging service.</param>
	public sealed class GameStateService(ILoggingService loggingService) : IGameStateService
	{
		private readonly ILoggingService _loggingService = loggingService;

		/// <summary>
		/// The game state flags.
		/// </summary>
		private readonly Dictionary<string, bool> _gameStateFlags = new(StringComparer.OrdinalIgnoreCase);

		/// <summary>
		/// The flag listeners.
		/// </summary>
		private readonly Dictionary<string, List<Action<bool>>> _flagListeners = new(StringComparer.OrdinalIgnoreCase);

		/// <inheritdoc />
		public bool CreateGameStateFlag(string flagName, bool initialValue)
		{
			if (true == this._gameStateFlags.ContainsKey(flagName))
			{
				this._loggingService.Log(LogLevel.Warn, nameof(GameStateService), $"The flag '{flagName}' already exists, so it was not created again.");

				return false;
			}

			this._gameStateFlags[flagName] = initialValue;

			return true;
		}

		/// <inheritdoc />
		public bool CheckGameStateFlagValue(string flagName, out bool value)
		{
			var result = this._gameStateFlags.TryGetValue(flagName, out value);

			return result;
		}

		/// <inheritdoc />
		public bool ChangeGameStateFlagState(string flagName, bool newValue)
		{
			if (false == this._gameStateFlags.ContainsKey(flagName))
				return false;
			else if (this._gameStateFlags[flagName] == newValue)
			{
				this._loggingService.Log(LogLevel.Debug, nameof(GameStateService), $"The flag '{flagName}' is already {newValue}, so nothing changed.");

				return false;
			}

			this._gameStateFlags[flagName] = newValue;

			if (false == this._flagListeners.TryGetValue(flagName, out var listeners))
				return true;

			// Notified from a copy, so a listener can subscribe or unsubscribe while being notified.
			var listenersToNotify = listeners.ToArray();

			foreach (var listener in listenersToNotify)
				listener.Invoke(newValue);

			return true;
		}

		/// <inheritdoc />
		public void SubscribeToFlag(string flagName, Action<bool> callback)
		{
			if (false == this._flagListeners.ContainsKey(flagName))
				this._flagListeners[flagName] = [];

			this._flagListeners[flagName].Add(callback);
		}

		/// <inheritdoc />
		public void UnsubscribeToFlag(string flagName, Action<bool> callback)
		{
			if (false == this._flagListeners.ContainsKey(flagName))
				return;

			_ = this._flagListeners[flagName].Remove(callback);

			if (0 == this._flagListeners[flagName].Count)
				_ = this._flagListeners.Remove(flagName);
		}

		/// <inheritdoc />
		public void ClearSubscriptions(string flagName)
		{
			if (false == this._flagListeners.ContainsKey(flagName))
				return;

			this._flagListeners[flagName].Clear();
			_ = this._flagListeners.Remove(flagName);
		}
	}
}
