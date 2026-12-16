using Engine.Core.Initialization.Services.Contracts;
using Engine.Debugging.Enums;
using Engine.Debugging.Services.Contracts;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.ExceptionServices;

namespace Engine.Core.Initialization.Services
{
	/// <summary>
	/// Represents a model processing service.
	/// </summary>
	/// <param name="loggingService">The logging service.</param>
	public sealed class ModelProcessingService(ILoggingService loggingService) : IModelProcessingService
	{
		private readonly ILoggingService _loggingService = loggingService;

		/// <summary>
		/// The model processing mappings.
		/// </summary>
		private readonly Dictionary<Type, Delegate> _modelProcessingMappings = [];

		/// <inheritdoc />
		public void AddModelProcessor(Type type, Delegate processor)
		{
			this._modelProcessingMappings.Add(type, processor);
		}

		/// <inheritdoc />
		public void ProcessInitialModels(IList<object>? initialModels)
		{
			foreach (var model in initialModels ?? [])
			{
				if (model is null)
					continue;

				if (false == this._modelProcessingMappings.TryGetValue(model.GetType(), out var processor))
				{
					this._loggingService.Log(LogLevel.Warn, nameof(ModelProcessingService), $"No processor is registered for the initial model {model.GetType().Name}, so it was skipped.");

					continue;
				}

				_ = Invoke(processor, model);
			}
		}

		/// <inheritdoc />
		public bool TryInvokeModel(object model, out object? result)
		{
			if (model is null)
			{
				result = null;

				return false;
			}

			var modelProcessor = this.GetModelProcessorsForType(model.GetType());

			if (modelProcessor is null)
			{
				result = null;

				return false;
			}

			result = Invoke(modelProcessor, model);

			return true;
		}

		/// <inheritdoc />
		public bool TryInvokeModel<TResult>(object model, [MaybeNullWhen(false)] out TResult result)
		{
			if ((true == this.TryInvokeModel(model, out var typelessResult)) &&
				(typelessResult is TResult typedResult))
			{
				result = typedResult;

				return true;
			}

			result = default!;

			return false;
		}

		/// <inheritdoc />
		public bool TryInvokeModelOrThrow<TResult>(object model, out TResult result)
		{
			if ((true == this.TryInvokeModel(model, out var typelessResult)) &&
				(typelessResult is TResult typedResult))
			{
				result = typedResult;

				return true;
			}

			throw new Exception("Could not produced desired type from the provided model.");
		}

		/// <inheritdoc />
		public Delegate? GetModelProcessorsForType(Type type)
		{
			_ = this._modelProcessingMappings.TryGetValue(type, out var result);

			return result;
		}

		/// <summary>
		/// Invokes the processor with the model.
		/// </summary>
		/// <remarks>
		/// <see cref="Delegate.DynamicInvoke"/> wraps whatever the processor throws in a <see cref="TargetInvocationException"/>,
		/// so the processor's own exception is rethrown instead, with its stack trace kept.
		/// </remarks>
		/// <param name="processor">The processor.</param>
		/// <param name="model">The model.</param>
		/// <returns>The processor's result.</returns>
		private static object? Invoke(Delegate processor, object model)
		{
			try
			{
				var result = processor.DynamicInvoke(model);

				return result;
			}
			catch (TargetInvocationException exception) when (exception.InnerException is not null)
			{
				ExceptionDispatchInfo.Capture(exception.InnerException).Throw();

				throw;
			}
		}
	}
}
