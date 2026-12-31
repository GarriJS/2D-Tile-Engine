using Engine.Debugging.Enums;
using Engine.Debugging.Services.Contracts;
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Engine.Debugging.Services
{
	/// <summary>
	/// Represents a logging service, which writes each message to the debugger and, when given a folder, to a file for the
	/// run in that folder.
	/// </summary>
	/// <remarks>
	/// <see cref="Log"/> only queues the line for the file, and one background task writes the queue in order to a file it
	/// keeps open, so the game never waits on the disk. The queue is bounded: when it is full, messages are dropped and
	/// counted, and the count is written once the writer catches up. Dispose the service to write what is still queued.
	/// </remarks>
	/// <param name="logDirectory">The folder the log files go in, or null to log to the debugger only.</param>
	/// <param name="minimumLevel">The lowest level that is logged.</param>
	public sealed class LoggingService(string? logDirectory, LogLevel minimumLevel) : ILoggingService, IDisposable
	{
		private readonly string _logDirectory = logDirectory ?? string.Empty;
		private readonly LogLevel _minimumLevel = minimumLevel;

		/// <summary>
		/// The start of the name of every log file, which is also how old log files are found.
		/// </summary>
		private const string LogFilePrefix = "game-";

		/// <summary>
		/// The number of log files kept, counting the one for this run.
		/// </summary>
		private const int RetainedLogFileCount = 5;

		/// <summary>
		/// The most numbered names tried when the name of a new log file is taken.
		/// </summary>
		private const int MaxNameAttempts = 100;

		/// <summary>
		/// The most lines that can wait to be written before new ones are dropped.
		/// </summary>
		private const int QueueCapacity = 4096;

		/// <summary>
		/// The longest disposing waits for the queue to be written, so a stuck disk cannot stop the game from closing.
		/// </summary>
		private static readonly TimeSpan FlushTimeout = TimeSpan.FromSeconds(2);

		/// <summary>
		/// The lines waiting to be written to the file.
		/// </summary>
		private readonly Channel<string> _queue = Channel.CreateBounded<string>(new BoundedChannelOptions(QueueCapacity)
		{
			FullMode = BoundedChannelFullMode.Wait,
			SingleReader = true,
		});

		/// <summary>
		/// The lock that keeps two threads from starting the writer.
		/// </summary>
		private readonly object _writerStartLock = new();

		/// <summary>
		/// The task that writes the queue to the file, started by the first message.
		/// </summary>
		private Task? _writerTask;

		/// <summary>
		/// The number of messages dropped since the writer last reported them.
		/// </summary>
		private int _droppedCount;

		/// <summary>
		/// A value indicating whether the file could not be written, after which only the debugger gets the messages.
		/// </summary>
		private volatile bool _fileFailed;

		/// <summary>
		/// A value indicating whether the service has been disposed, which is 1 once it has.
		/// </summary>
		private int _disposed;

		/// <inheritdoc />
		public void Log(LogLevel level, string source, string message)
		{
			if (level < this._minimumLevel)
				return;

			var line = FormatLine(level, source, message);

			Debug.WriteLine(line);

			if ((true == string.IsNullOrEmpty(this._logDirectory)) ||
				(true == this._fileFailed))
				return;

			this.StartWriter();

			// Fails when the queue is full or the service is disposed, and a dropped line is better than a stalled game.
			if (false == this._queue.Writer.TryWrite(line))
				_ = Interlocked.Increment(ref this._droppedCount);
		}

		/// <inheritdoc />
		public TException LogAsError<TException>(string source, TException exception) where TException : Exception
		{
			this.Log(LogLevel.Error, source, exception.Message);

			return exception;
		}

		/// <inheritdoc />
		/// <remarks>
		/// Writes what is still queued and closes the file, waiting a short time at most. Logging after this only reaches the
		/// debugger. Calling it again does nothing.
		/// </remarks>
		public void Dispose()
		{
			if (1 == Interlocked.Exchange(ref this._disposed, 1))
				return;

			_ = this._queue.Writer.TryComplete();

			Task? writerTask;

			lock (this._writerStartLock)
				writerTask = this._writerTask;

			try
			{
				_ = writerTask?.Wait(FlushTimeout);
			}
			catch (AggregateException ex)
			{
				Debug.WriteLine($"The log writer failed while closing: {ex.InnerException?.Message}");
			}
		}

		/// <summary>
		/// Starts the writer, unless it is already running.
		/// </summary>
		private void StartWriter()
		{
			if (this._writerTask is not null)
				return;

			lock (this._writerStartLock)
				this._writerTask ??= Task.Run(this.WriteQueuedLinesAsync);
		}

		/// <summary>
		/// Writes the queued lines to the file of the run, in order, until the service is disposed.
		/// </summary>
		/// <returns>The task.</returns>
		private async Task WriteQueuedLinesAsync()
		{
			StreamWriter? writer = null;

			try
			{
				while (true == await this._queue.Reader.WaitToReadAsync().ConfigureAwait(false))
				{
					// The file is opened by the first line, so a run that logs nothing does not push out an older log.
					writer ??= this.OpenRunFile();
					this.WriteDroppedCount(writer);

					while (true == this._queue.Reader.TryRead(out var line))
						writer.WriteLine(line);

					writer.Flush();
				}

				if (writer is not null)
				{
					this.WriteDroppedCount(writer);
					writer.Flush();
				}
			}
			catch (Exception ex) when ((ex is IOException) ||
									   (ex is UnauthorizedAccessException))
			{
				this._fileFailed = true;

				Debug.WriteLine($"Logging to '{this._logDirectory}' stopped: {ex.Message}");
			}
			finally
			{
				writer?.Dispose();
			}
		}

		/// <summary>
		/// Writes how many messages were dropped since the last time, if any were.
		/// </summary>
		/// <param name="writer">The writer of the file.</param>
		private void WriteDroppedCount(StreamWriter writer)
		{
			var droppedCount = Interlocked.Exchange(ref this._droppedCount, 0);

			if (0 == droppedCount)
				return;

			var line = FormatLine(LogLevel.Warn, nameof(LoggingService), $"{droppedCount} messages were dropped because they were logged faster than they could be written.");
			writer.WriteLine(line);
		}

		/// <summary>
		/// Opens a new file for the run, after deleting the oldest files so that only the newest are kept.
		/// </summary>
		/// <remarks>
		/// The name holds the start time and the process id, so two copies of the game never write to the same file, and
		/// sorting the names sorts the files by age. Other programs can read the file while it is open.
		/// </remarks>
		/// <returns>The writer of the file.</returns>
		private StreamWriter OpenRunFile()
		{
			_ = Directory.CreateDirectory(this._logDirectory);
			this.DeleteOldRunFiles();

			var timestamp = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff", CultureInfo.InvariantCulture);
			var baseName = $"{LogFilePrefix}{timestamp}-{Environment.ProcessId}";
			var stream = this.CreateNewFile(baseName);
			var result = new StreamWriter(stream);

			return result;
		}

		/// <summary>
		/// Creates a file with the name, or with a numbered name after it when the name is taken, as it is when two services
		/// start in the same millisecond.
		/// </summary>
		/// <param name="baseName">The name of the file, without the extension.</param>
		/// <returns>The stream of the new file.</returns>
		/// <exception cref="IOException">Thrown when the file cannot be created for another reason.</exception>
		private FileStream CreateNewFile(string baseName)
		{
			for (var attempt = 0; ; attempt++)
			{
				var name = (0 == attempt) ? baseName : $"{baseName}-{attempt}";
				var path = Path.Combine(this._logDirectory, $"{name}.log");

				try
				{
					var result = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.Read);

					return result;
				}
				catch (IOException) when ((true == File.Exists(path)) &&
										  (MaxNameAttempts > attempt))
				{
					continue;
				}
			}
		}

		/// <summary>
		/// Deletes all but the newest log files, leaving room for the file of this run.
		/// </summary>
		private void DeleteOldRunFiles()
		{
			var oldFiles = Directory.GetFiles(this._logDirectory, $"{LogFilePrefix}*.log")
									.OrderByDescending(e => e, StringComparer.Ordinal)
									.Skip(RetainedLogFileCount - 1)
									.ToArray();

			foreach (var oldFile in oldFiles)
			{
				try
				{
					File.Delete(oldFile);
				}
				catch (Exception ex) when ((ex is IOException) ||
										   (ex is UnauthorizedAccessException))
				{
					// Another copy of the game may still be writing it, and it can go next time.
				}
			}
		}

		/// <summary>
		/// Formats a log line.
		/// </summary>
		/// <param name="level">The log level.</param>
		/// <param name="source">The source of the message.</param>
		/// <param name="message">The message.</param>
		/// <returns>The line.</returns>
		private static string FormatLine(LogLevel level, string source, string message)
		{
			var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
			var result = $"{timestamp} [{level}] {source}: {message}";

			return result;
		}
	}
}
