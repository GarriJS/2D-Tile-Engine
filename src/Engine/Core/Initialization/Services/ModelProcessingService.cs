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
	/// Keeps the model processors by the type of model each takes, and refuses a second processor for the same type. A model
	/// whose type has no processor of its own uses the processor of its nearest base type that has one.
	/// </summary>
	/// <param name="loggingService">The logging service.</param>
	public sealed class ModelProcessingService(ILoggingService loggingService) : IModelProcessingService
	{
		private readonly ILoggingService _loggingService = loggingService;

		/// <summary>
		/// The model processing mappings.
		/// </summary>
		private readonly Dictionary<Type, ModelProcessor> _modelProcessingMappings = [];

		/// <summary>
		/// The processor found for each model type looked up so far, including a base type's or none, so each type's base types
		/// are walked once. Cleared whenever a processor is added, as it can change what a type resolves to.
		/// </summary>
		private readonly Dictionary<Type, ModelProcessor?> _resolvedProcessors = [];

		/// <inheritdoc />
		public void AddModelProcessor(ModelProcessor processor)
		{
			ArgumentNullException.ThrowIfNull(processor);

			if (false == this._modelProcessingMappings.TryAdd(processor.ModelType, processor))
				throw new ArgumentException($"A processor for the model {processor.ModelType.Name} is already added. Each model type can have one processor, across modules.", nameof(processor));

			this._resolvedProcessors.Clear();
		}

		/// <inheritdoc />
		public void ProcessInitialModels(IList<object>? initialModels)
		{
			foreach (var model in initialModels ?? [])
			{
				if (model is null)
					continue;

				var processor = this.GetModelProcessorForType(model.GetType());

				if (processor is null)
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
		public TResult InvokeModel<TResult>(object model)
		{
			ArgumentNullException.ThrowIfNull(model);

			var modelTypeName = model.GetType().Name;

			if (false == this.TryInvokeModel(model, out var typelessResult))
				throw this._loggingService.LogAsError(nameof(ModelProcessingService), new ArgumentException($"No processor is added for the model {modelTypeName}.", nameof(model)));

			if (typelessResult is not TResult result)
			{
				var resultTypeName = typelessResult?.GetType().Name ?? "null";

				throw this._loggingService.LogAsError(nameof(ModelProcessingService), new InvalidCastException($"The model {modelTypeName} produced {resultTypeName}, but a {typeof(TResult).Name} was expected."));
			}

			return result;
		}

		/// <inheritdoc />
		public ModelProcessor? GetModelProcessorForType(Type type)
		{
			ArgumentNullException.ThrowIfNull(type);

			if (true == this._resolvedProcessors.TryGetValue(type, out var result))
				return result;

			for (var candidate = type; candidate is not null; candidate = candidate.BaseType)
				if (true == this._modelProcessingMappings.TryGetValue(candidate, out result))
					break;

			this._resolvedProcessors[type] = result;

			return result;
		}
	}
}
