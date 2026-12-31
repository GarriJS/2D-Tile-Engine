using System;

namespace Engine.Core.State.Contracts
{
	/// <summary>
	/// Holds the game's named on/off flags, such as the debug flag, and tells subscribers when one changes. Flag names ignore
	/// case.
	/// </summary>
	public interface IGameStateService
	{
		/// <summary>
		/// Creates the flag with its starting value. A flag that already exists keeps its value, and the attempt is logged as a
		/// warning.
		/// </summary>
		/// <param name="flagName">The flag name.</param>
		/// <param name="initialValue">The starting value.</param>
		/// <returns>
		/// A value indicating whether the flag was created, which it is not when a flag by the name already exists.
		/// </returns>
		public bool CreateGameStateFlag(string flagName, bool initialValue);

		/// <summary>
		/// Gets the flag's current value.
		/// </summary>
		/// <param name="flagName">The flag name.</param>
		/// <param name="value">The flag's value, or <see langword="false" /> when the flag does not exist.</param>
		/// <returns>A value indicating whether the flag exists.</returns>
		public bool CheckGameStateFlagValue(string flagName, out bool value);

		/// <summary>
		/// Sets the flag's value, then calls each of its subscribers with the new value if it changed. Subscribers are called in
		/// the order they subscribed, and may subscribe or unsubscribe while being called.
		/// </summary>
		/// <param name="flagName">The flag name.</param>
		/// <param name="newValue">The new value.</param>
		/// <returns>
		/// A value indicating whether the value changed. It is <see langword="false" />, and no subscriber is called, when the
		/// flag does not exist or already has the value.
		/// </returns>
		public bool ChangeGameStateFlagState(string flagName, bool newValue);

		/// <summary>
		/// Subscribes the callback to the flag, so it is called with the new value each time the flag changes. A flag can be
		/// subscribed to before it is created, and the same callback subscribed twice is called twice.
		/// </summary>
		/// <param name="flagName">The flag name.</param>
		/// <param name="callback">The callback, given the flag's new value.</param>
		public void SubscribeToFlag(string flagName, Action<bool> callback);

		/// <summary>
		/// Unsubscribes the callback from the flag. Does nothing when the callback is not subscribed.
		/// </summary>
		/// <param name="flagName">The flag name.</param>
		/// <param name="callback">The callback.</param>
		public void UnsubscribeToFlag(string flagName, Action<bool> callback);

		/// <summary>
		/// Unsubscribes every callback from the flag. The flag and its value are kept.
		/// </summary>
		/// <param name="flagName">The flag name.</param>
		public void ClearSubscriptions(string flagName);
	}
}
