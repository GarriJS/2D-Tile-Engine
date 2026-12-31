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
	/// Keeps the model processors by the exact type of model each takes, and refuses a second processor for the same type.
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

			if (false == this._modelProcessingMappings.TryAdd(processor.ModelType, processor))
				throw new ArgumentException($"A processor for the model {processor.ModelType.Name} is already added. Each model type can have one processor, across modules.", nameof(processor));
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
		public TResult InvokeModel<TResult>(object model)
		{
			ArgumentNullException.ThrowIfNull(model);

			var modelTypeName = model.GetType().Name;

			if (false == this.TryInvokeModel(model, out var typelessResult))
				throw this._loggingService.LogAsError(nameof(ModelProcessingService), new InvalidOperationException($"No processor is added for the model {modelTypeName}."));

			if (typelessResult is not TResult result)
			{
				var resultTypeName = typelessResult?.GetType().Name ?? "null";

				throw this._loggingService.LogAsError(nameof(ModelProcessingService), new InvalidOperationException($"The model {modelTypeName} produced {resultTypeName}, but a {typeof(TResult).Name} was expected."));
			}

			return result;
		}

		/// <inheritdoc />
		public ModelProcessor? GetModelProcessorForType(Type type)
		{
			_ = this._modelProcessingMappings.TryGetValue(type, out var result);

			return result;
		}
	}
}
