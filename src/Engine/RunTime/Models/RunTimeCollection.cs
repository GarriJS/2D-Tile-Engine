using System;
using System.Collections.Generic;

namespace Engine.RunTime.Models
{
	/// <summary>
	/// Represents a run time collection.
	/// </summary>
	/// <typeparam name="T">The model type.</typeparam>
	public sealed class RunTimeCollection<T>
	{
		/// <summary>
		/// Gets the current key.
		/// </summary>
		public required int? CurrentKey { get; set; }

		/// <summary>
		/// Gets the active models.
		/// </summary>
		internal readonly SortedDictionary<int, List<T>> ActiveModels = [];

		/// <summary>
		/// Gets the pending list adds.
		/// </summary>
		internal readonly SortedDictionary<int, List<T>> PendingListAdds = [];

		/// <summary>
		/// Gets the pending list removals.
		/// </summary>
		internal readonly HashSet<int> PendingListRemovals = [];

		/// <summary>
		/// Gets the pending adds.
		/// </summary>
		internal readonly HashSet<T> PendingAdds = [];

		/// <summary>
		/// Gets the pending removals.
		/// </summary>
		internal readonly HashSet<T> PendingRemovals = [];

		/// <summary>
		/// Gets the key function.
		/// </summary>
		public required Func<T, int> KeyFunction { get; init; }

		/// <summary>
		/// Adds the model to the runtime collection.
		/// </summary>
		/// <param name="model">The model being added.</param>
		public void AddModel(T model)
		{
			if (true == this.PendingAdds.Contains(model))
				return;

			var key = this.KeyFunction(model);

			if (false == this.ActiveModels.TryGetValue(key, out var modelList))
			{
				if (false == this.CurrentKey.HasValue)
					this.ActiveModels[key] = [model];
				else if (true == this.PendingListAdds.TryGetValue(key, out var pendingModelList))
				{
					if (false == pendingModelList.Contains(model))
						pendingModelList.Add(model);
				}
				else
					this.PendingListAdds[key] = [model];

				return;
			}

			if (key == this.CurrentKey)
			{
				// A pending removal is still in the list, so cancelling the removal is enough.
				if ((false == this.PendingRemovals.Remove(model)) &&
					(false == modelList.Contains(model)))
					this.PendingAdds.Add(model);
			}
			else if (false == modelList.Contains(model))
			{
				modelList.Add(model);

				if (true == this.PendingListRemovals.Contains(key))
					this.PendingListRemovals.Remove(key);
			}
		}

		/// <summary>
		/// Removes the model.
		/// </summary>
		/// <param name="model">The model.</param>
		public void RemoveModel(T model)
		{
			if (true == this.PendingRemovals.Contains(model))
				return;

			var key = this.KeyFunction(model);

			if (false == this.ActiveModels.TryGetValue(key, out var modelList))
			{
				// The model may still be waiting for its layer to be created.
				if ((true == this.PendingListAdds.TryGetValue(key, out var pendingModelList)) &&
					(true == pendingModelList.Remove(model)) &&
					(0 == pendingModelList.Count))
					this.PendingListAdds.Remove(key);

				return;
			}

			if (key == this.CurrentKey)
			{
				// Only listed models are marked, otherwise a later add would be mistaken for cancelling the removal.
				if ((false == this.PendingAdds.Remove(model)) &&
					(true == modelList.Contains(model)))
					this.PendingRemovals.Add(model);
			}
			else if (true == modelList.Contains(model))
			{
				modelList.Remove(model);

				if (0 < modelList.Count)
					return;

				if (true == this.CurrentKey.HasValue)
					this.PendingListRemovals.Add(key);
				else
					this.ActiveModels.Remove(key);
			}
		}

		/// <summary>
		/// Performs the action on every active model in key order, resolving pending model changes after each key.
		/// </summary>
		/// <param name="action">The action to perform on each model.</param>
		public void ForEachActive(Action<T> action)
		{
			foreach (var kvp in this.ActiveModels)
			{
				this.CurrentKey = kvp.Key;

				foreach (var model in kvp.Value)
				{
					if (true == this.PendingRemovals.Contains(model))
						continue;

					action(model);
				}

				this.ResolvePendingModels();
				this.CurrentKey = null;
			}
		}

		/// <summary>
		/// Resolves the pending models.
		/// </summary>		
		public void ResolvePendingModels()
		{
			if ((false == this.CurrentKey.HasValue) ||
				(false == this.ActiveModels.TryGetValue(this.CurrentKey.Value, out var modelList)))
			{
				this.ClearPendingModels();

				return;
			}

			modelList.AddRange(this.PendingAdds);
			modelList.RemoveAll(this.PendingRemovals.Contains);

			if (modelList.Count == 0)
				this.PendingListRemovals.Add(this.CurrentKey.Value);

			this.ClearPendingModels();
		}

		/// <summary>
		/// /Resolves the pending lists.
		/// </summary>
		public void ResolvePendingLists()
		{
			if (true == this.CurrentKey.HasValue)
				this.ClearPendingLists();

			foreach (var kvp in this.PendingListAdds)
				this.ActiveModels[kvp.Key] = kvp.Value;

			foreach (var key in this.PendingListRemovals)
				this.ActiveModels.Remove(key);

			this.ClearPendingLists();
		}

		/// <summary>
		/// Clears the pending models.
		/// </summary>
		private void ClearPendingModels()
		{
			this.PendingAdds.Clear();
			this.PendingRemovals.Clear();
		}

		/// <summary>
		/// Clears the pending lists.
		/// </summary>
		private void ClearPendingLists()
		{
			this.PendingListAdds.Clear();
			this.PendingListRemovals.Clear();
		}
	}
}