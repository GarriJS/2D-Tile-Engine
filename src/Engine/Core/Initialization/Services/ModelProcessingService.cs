using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Services.Contracts;
using Engine.Debugging.Enums;
using Engine.Debugging.Services.Contracts;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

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
		private readonly Dictionary<Type, ModelProcessor> _modelProcessingMappings = [];

		/// <inheritdoc />
		public void AddModelProcessor(ModelProcessor processor)
		{
			ArgumentNullException.ThrowIfNull(processor);

			this._modelProcessingMappings.Add(processor.ModelType, processor);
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

				_ = processor.Process(model);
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

			var modelProcessor = this.GetModelProcessorForType(model.GetType());

			if (modelProcessor is null)
			{
				result = null;

				return false;
			}

			result = modelProcessor.Process(model);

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
		public ModelProcessor? GetModelProcessorForType(Type type)
		{
			_ = this._modelProcessingMappings.TryGetValue(type, out var result);

			return result;
		}
	}
}
