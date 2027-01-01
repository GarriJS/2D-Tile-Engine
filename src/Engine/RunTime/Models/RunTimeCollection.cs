using System;
using System.Collections.Generic;

namespace Engine.RunTime.Models
{
	/// <summary>
	/// Represents models grouped by a key, such as a draw layer or update order, and visited in key order.
	/// </summary>
	/// <remarks>
	/// Models can be added and removed while the collection is being visited, for example by the models themselves. Changes to
	/// the key being visited wait until that key is done, and new keys wait until the whole visit is done, so a visit never
	/// sees a list change under it. A model added during a visit is visited from the next one, unless it joins a key the
	/// visit has not reached yet.
	/// </remarks>
	/// <typeparam name="T">The model type.</typeparam>
	public sealed class RunTimeCollection<T> where T : notnull
	{
		/// <summary>
		/// The models of each key.
		/// </summary>
		private readonly Dictionary<int, List<T>> _activeModels = [];

		/// <summary>
		/// The keys of <see cref="_activeModels"/>, in order. Visits walk this list by index, as walking a sorted dictionary
		/// allocates an enumerator with its own stack every time. Keys are only added and removed outside a visit.
		/// </summary>
		private readonly List<int> _sortedKeys = [];

		/// <summary>
		/// The models waiting for their key to be created once the visit is done.
		/// </summary>
		private readonly Dictionary<int, List<T>> _pendingListAdds = [];

		/// <summary>
		/// The keys to remove once the visit is done, because their last model was removed.
		/// </summary>
		private readonly HashSet<int> _pendingListRemovals = [];

		/// <summary>
		/// The models to add to the key being visited once it is done.
		/// </summary>
		private readonly HashSet<T> _pendingAdds = [];

		/// <summary>
		/// The models to remove from the key being visited once it is done. They are skipped until then.
		/// </summary>
		private readonly HashSet<T> _pendingRemovals = [];

		/// <summary>
		/// The key each model was added under. Removal uses it rather than the model's current key, which can have been
		/// changed since, so a model can always be removed.
		/// </summary>
		private readonly Dictionary<T, int> _keys = [];

		/// <summary>
		/// The key being visited, or null when no visit is under way.
		/// </summary>
		private int? _currentKey;

		/// <summary>
		/// Gets the function that gives the key of a model.
		/// </summary>
		public required Func<T, int> KeyFunction { get; init; }

		/// <summary>
		/// Adds the model under its key. A model that is already added is ignored.
		/// </summary>
		/// <param name="model">The model being added.</param>
		public void AddModel(T model)
		{
			var key = this.KeyFunction(model);

			// A model whose key changed since it was added is moved, so it is never listed under two keys. This includes a model
			// still waiting to join the key being visited.
			if ((true == this._keys.TryGetValue(model, out var addedKey)) &&
				(addedKey != key))
				this.RemoveModel(model);

			this._keys[model] = key;

			if (false == this._activeModels.TryGetValue(key, out var modelList))
			{
				if (false == this._currentKey.HasValue)
					this.AddKey(key, [model]);
				else if (true == this._pendingListAdds.TryGetValue(key, out var pendingModelList))
				{
					if (false == pendingModelList.Contains(model))
						pendingModelList.Add(model);
				}
				else
					this._pendingListAdds[key] = [model];

				return;
			}

			if (key == this._currentKey)
			{
				// A pending removal is still in the list, so cancelling the removal is enough.
				if ((false == this._pendingRemovals.Remove(model)) &&
					(false == modelList.Contains(model)))
					this._pendingAdds.Add(model);
			}
			else if (false == modelList.Contains(model))
			{
				modelList.Add(model);
				_ = this._pendingListRemovals.Remove(key);
			}
		}

		/// <summary>
		/// Removes the model from its key. A model that is not added is ignored.
		/// </summary>
		/// <param name="model">The model.</param>
		public void RemoveModel(T model)
		{
			if (true == this._pendingRemovals.Contains(model))
				return;

			if (false == this._keys.Remove(model, out var key))
				return;

			if (false == this._activeModels.TryGetValue(key, out var modelList))
			{
				// The model may still be waiting for its key to be created.
				if ((true == this._pendingListAdds.TryGetValue(key, out var pendingModelList)) &&
					(true == pendingModelList.Remove(model)) &&
					(0 == pendingModelList.Count))
					_ = this._pendingListAdds.Remove(key);

				return;
			}

			if (key == this._currentKey)
			{
				// Only listed models are marked, otherwise a later add would be mistaken for cancelling the removal.
				if ((false == this._pendingAdds.Remove(model)) &&
					(true == modelList.Contains(model)))
					this._pendingRemovals.Add(model);
			}
			else if (true == modelList.Remove(model))
			{
				if (0 < modelList.Count)
					return;

				if (true == this._currentKey.HasValue)
					this._pendingListRemovals.Add(key);
				else
					this.RemoveKey(key);
			}
		}

		/// <summary>
		/// Performs the action on every model in key order, then applies the changes made while visiting.
		/// </summary>
		/// <remarks>
		/// The changes are applied even when the action throws, so the collection is never left mid-visit.
		/// </remarks>
		/// <param name="action">The action to perform on each model.</param>
		/// <exception cref="InvalidOperationException">Thrown when called from inside a visit of the same collection.</exception>
		public void ForEachActive(Action<T> action)
		{
			ArgumentNullException.ThrowIfNull(action);

			this.ForEachActive(static (model, modelAction) => modelAction(model), action);
		}

		/// <summary>
		/// Performs the action on every model in key order, passing it the state, then applies the changes made while visiting.
		/// </summary>
		/// <remarks>
		/// Passing what the action needs as state lets it be a static lambda, so a visit made every frame doesn't allocate a
		/// closure. The changes are applied even when the action throws, so the collection is never left mid-visit.
		/// </remarks>
		/// <typeparam name="TState">The type of the state.</typeparam>
		/// <param name="action">The action to perform on each model, given the model and the state.</param>
		/// <param name="state">The state passed to every call of the action.</param>
		/// <exception cref="InvalidOperationException">Thrown when called from inside a visit of the same collection.</exception>
		public void ForEachActive<TState>(Action<T, TState> action, TState state)
		{
			ArgumentNullException.ThrowIfNull(action);

			if (true == this._currentKey.HasValue)
				throw new InvalidOperationException("The collection is already being visited, so it cannot be visited again from inside the visit.");

			try
			{
				// Keys are not added or removed during a visit, so the list can be walked by index.
				for (var i = 0; i < this._sortedKeys.Count; i++)
				{
					var key = this._sortedKeys[i];
					this._currentKey = key;

					foreach (var model in this._activeModels[key])
					{
						if (true == this._pendingRemovals.Contains(model))
							continue;

						action(model, state);
					}

					this.ResolvePendingModels();
				}
			}
			finally
			{
				// After a normal visit nothing is pending here, but after a throw the interrupted key still has its changes.
				this.ResolvePendingModels();
				this._currentKey = null;
				this.ResolvePendingLists();
			}
		}

		/// <summary>
		/// Applies the adds and removals made to the key being visited.
		/// </summary>
		private void ResolvePendingModels()
		{
			if ((true == this._currentKey.HasValue) &&
				(true == this._activeModels.TryGetValue(this._currentKey.Value, out var modelList)))
			{
				// Checked first, as the method group passed to RemoveAll would allocate a delegate on every key of every visit.
				if (0 < this._pendingAdds.Count)
					modelList.AddRange(this._pendingAdds);

				if (0 < this._pendingRemovals.Count)
					_ = modelList.RemoveAll(this._pendingRemovals.Contains);

				if (0 == modelList.Count)
					this._pendingListRemovals.Add(this._currentKey.Value);
			}

			this._pendingAdds.Clear();
			this._pendingRemovals.Clear();
		}

		/// <summary>
		/// Creates the keys that models were waiting for and removes the keys that lost their last model.
		/// </summary>
		private void ResolvePendingLists()
		{
			foreach (var kvp in this._pendingListAdds)
				this.AddKey(kvp.Key, kvp.Value);

			foreach (var key in this._pendingListRemovals)
			{
				// A key can lose its last model and gain a new one in the same visit.
				if ((true == this._activeModels.TryGetValue(key, out var modelList)) &&
					(0 == modelList.Count))
					this.RemoveKey(key);
			}

			this._pendingListAdds.Clear();
			this._pendingListRemovals.Clear();
		}

		/// <summary>
		/// Adds the key with its models, keeping the keys in order. A key that is already added has its models replaced.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <param name="models">The models of the key.</param>
		private void AddKey(int key, List<T> models)
		{
			var index = this._sortedKeys.BinarySearch(key);

			// A negative index is the complement of where the key belongs.
			if (0 > index)
				this._sortedKeys.Insert(~index, key);

			this._activeModels[key] = models;
		}

		/// <summary>
		/// Removes the key and its models.
		/// </summary>
		/// <param name="key">The key.</param>
		private void RemoveKey(int key)
		{
			if (false == this._activeModels.Remove(key))
				return;

			var index = this._sortedKeys.BinarySearch(key);

			if (0 <= index)
				this._sortedKeys.RemoveAt(index);
		}
	}
}
