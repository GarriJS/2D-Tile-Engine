using Engine.Core.Assets.Constants;
using Engine.Core.Assets.Enums;
using Engine.Core.Assets.Models;
using Engine.Core.Assets.Models.Contracts;
using Engine.Core.Assets.Services.Contracts;
using Engine.Debugging.Enums;
using Engine.Debugging.Services.Contracts;
using Engine.RunTime.Constants;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;

namespace Engine.Core.Assets.Managers
{
	/// <summary>
	/// Loads scopes' assets in the background, on the main thread a slice of each frame at a time or on one worker thread.
	/// </summary>
	/// <remarks>
	/// The worker only runs each asset's load function. Everything else, from keeping the loaded asset to counting progress,
	/// happens on the main thread in <see cref="Update"/>, so no other state is shared between threads. One worker is enough:
	/// MonoGame's content managers load one asset at a time, and graphics content is handed to the main thread anyway.
	/// </remarks>
	/// <param name="game">The game.</param>
	/// <param name="loggingService">The logging service, which explains why an asset failed to load.</param>
	/// <param name="loadingMode">Where the loads run.</param>
	public sealed class AssetLoadingManager(Game game, ILoggingService loggingService, AssetLoadingMode loadingMode) : GameComponent(game), IAssetLoadingService
	{
		private readonly ILoggingService _loggingService = loggingService;
		private readonly AssetLoadingMode _loadingMode = loadingMode;

		/// <summary>
		/// How long the worker thread is given to finish when the manager is disposed.
		/// </summary>
		private static readonly TimeSpan WorkerStopTimeout = TimeSpan.FromSeconds(2);

		/// <summary>
		/// The loads waiting to run on the main thread.
		/// </summary>
		private readonly Queue<(AssetEntry Entry, AssetScopeLoad Load)> _mainThreadRequests = new();

		/// <summary>
		/// The loads waiting for the worker thread.
		/// </summary>
		private readonly BlockingCollection<(AssetEntry Entry, AssetScopeLoad Load)> _workerRequests = [];

		/// <summary>
		/// The loads the worker thread finished, with the asset or the reason it failed, waiting to be kept on the main thread.
		/// </summary>
		private readonly ConcurrentQueue<(AssetEntry Entry, AssetScopeLoad Load, IAmAAsset? Asset, Exception? Error)> _workerResults = new();

		/// <summary>
		/// The worker thread, or null before the first load that needs it.
		/// </summary>
		private Thread? _workerThread;

		/// <summary>
		/// The number of loads given to the worker thread whose results haven't been kept yet. Only the main thread uses it.
		/// </summary>
		private int _pendingWorkerCount;

		/// <inheritdoc />
		/// <remarks>It stays true until the worker's last result is kept, at the start of a frame.</remarks>
		public bool IsLoadingOnWorkerThread { get => 0 < this._pendingWorkerCount; }

		/// <inheritdoc />
		public override void Initialize()
		{
			this.UpdateOrder = ManagerOrderConstants.ASSET_LOADING_MANAGER_UPDATE_ORDER;
			base.Initialize();
		}

		/// <inheritdoc />
		/// <remarks>
		/// An asset that is in two scopes loaded at once is loaded for each, and the second load is ignored once the first is
		/// kept.
		/// </remarks>
		public AssetScopeLoad LoadScope(AssetScope scope)
		{
			ArgumentNullException.ThrowIfNull(scope);

			if (true == scope.IsDestroyed)
				throw new ArgumentException($"The scope '{scope.Name}' has been destroyed, so its assets can't be loaded.", nameof(scope));

			var entries = new List<AssetEntry>();

			foreach (var entry in scope.PersistedEntries)
				if (false == entry.IsLoaded)
					entries.Add(entry);

			var result = new AssetScopeLoad(scope, entries.Count);

			foreach (var entry in entries)
				this.Enqueue(entry, result);

			return result;
		}

		/// <inheritdoc />
		/// <remarks>Keeps the assets the worker thread finished, then runs main thread loads until the frame's budget is spent.</remarks>
		public override void Update(GameTime gameTime)
		{
			this.KeepWorkerResults();
			this.LoadOnMainThread();
			base.Update(gameTime);
		}

		/// <inheritdoc />
		/// <remarks>
		/// Stops the worker thread, waiting a short while for it. A worker still waiting for the main thread to take graphics
		/// content is left to end with the process, as the main thread is the one disposing.
		/// </remarks>
		protected override void Dispose(bool disposing)
		{
			if (true == disposing)
			{
				this._workerRequests.CompleteAdding();

				if ((this._workerThread is null) ||
					(true == this._workerThread.Join(WorkerStopTimeout)))
					this._workerRequests.Dispose();
			}

			base.Dispose(disposing);
		}

		/// <summary>
		/// Queues the entry's load where the loading mode says.
		/// </summary>
		/// <param name="entry">The entry.</param>
		/// <param name="load">The load it counts towards.</param>
		private void Enqueue(AssetEntry entry, AssetScopeLoad load)
		{
			if (AssetLoadingMode.MainThread == this._loadingMode)
			{
				this._mainThreadRequests.Enqueue((entry, load));

				return;
			}

			this.StartWorker();
			this._pendingWorkerCount++;
			this._workerRequests.Add((entry, load));
		}

		/// <summary>
		/// Starts the worker thread if it isn't running.
		/// </summary>
		private void StartWorker()
		{
			if (this._workerThread is not null)
				return;

			this._workerThread = new Thread(this.RunWorker)
			{
				IsBackground = true,
				Name = "Asset loading",
			};
			this._workerThread.Start();
		}

		/// <summary>
		/// Runs each load the worker is given, and queues its asset or the reason it failed for the main thread.
		/// </summary>
		private void RunWorker()
		{
			foreach (var (entry, load) in this._workerRequests.GetConsumingEnumerable())
			{
				try
				{
					var asset = entry.Load() ?? throw new InvalidOperationException($"Loading the asset {entry.Name} produced nothing.");
					this._workerResults.Enqueue((entry, load, asset, null));
				}
				catch (Exception ex)
				{
					// Queued rather than thrown, as nothing on this thread could handle it, and the load still has to be counted.
					this._workerResults.Enqueue((entry, load, null, ex));
				}
			}
		}

		/// <summary>
		/// Keeps the assets the worker thread finished and counts them.
		/// </summary>
		private void KeepWorkerResults()
		{
			while (true == this._workerResults.TryDequeue(out var workerResult))
			{
				var (entry, load, asset, error) = workerResult;
				this._pendingWorkerCount--;

				if (asset is not null)
				{
					entry.SetLoadedAsset(asset);
					load.AddLoaded();

					continue;
				}

				this.CountFailure(entry, load, error);
			}
		}

		/// <summary>
		/// Runs main thread loads until the frame's budget is spent, always running at least one when any are waiting.
		/// </summary>
		private void LoadOnMainThread()
		{
			if (0 == this._mainThreadRequests.Count)
				return;

			// Timestamps rather than a stopwatch, so the check allocates nothing.
			var budgetTicks = (long)(AssetLoadingConstants.MAIN_THREAD_FRAME_BUDGET_MILLISECONDS * Stopwatch.Frequency / 1000);
			var startTicks = Stopwatch.GetTimestamp();

			while (true == this._mainThreadRequests.TryDequeue(out var request))
			{
				this.LoadNow(request.Entry, request.Load);

				if (budgetTicks <= Stopwatch.GetTimestamp() - startTicks)
					break;
			}
		}

		/// <summary>
		/// Loads the entry on the main thread, unless something loaded it first, and counts it.
		/// </summary>
		/// <param name="entry">The entry.</param>
		/// <param name="load">The load it counts towards.</param>
		private void LoadNow(AssetEntry entry, AssetScopeLoad load)
		{
			try
			{
				_ = entry.EnsureLoaded();
				load.AddLoaded();
			}
			catch (Exception ex)
			{
				// Counted rather than thrown, so one bad asset doesn't stop the rest or the loading screen waiting on them.
				this.CountFailure(entry, load, ex);
			}
		}

		/// <summary>
		/// Counts the entry as failed and logs why.
		/// </summary>
		/// <param name="entry">The entry.</param>
		/// <param name="load">The load it counts towards.</param>
		/// <param name="error">The reason it failed.</param>
		private void CountFailure(AssetEntry entry, AssetScopeLoad load, Exception? error)
		{
			load.AddFailed(entry.Name);
			this._loggingService.Log(LogLevel.Error, nameof(AssetLoadingManager), $"The asset '{entry.Name}' of the scope '{load.Scope.Name}' failed to load in the background: {error?.Message}");
		}
	}
}
