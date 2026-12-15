using Engine.Core.State.Contracts;
using System;
using System.Collections.Generic;

namespace Engine.Core.State
{
	/// <summary>
	/// Represents a game state service.
	/// </summary>
	public sealed class GameStateService : IGameStateService
	{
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
				// LOGGING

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
				// LOGGING

				return false;
			}

			this._gameStateFlags[flagName] = newValue;

			if (true == this._flagListeners.TryGetValue(flagName, out var listeners))
				foreach (var listener in listeners ?? [])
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

			this._flagListeners[flagName].Remove(callback);

			if (0 == this._flagListeners[flagName].Count)
				this._flagListeners.Remove(flagName);
		}

		/// <inheritdoc />
		public void ClearSubscriptions(string flagName)
		{
			if (false == this._flagListeners.ContainsKey(flagName))
				return;

			this._flagListeners[flagName].Clear();
			this._flagListeners.Remove(flagName);
		}
	}
}
