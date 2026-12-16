using Engine.Core.Initialization.Services.Contracts;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Collections.Generic;
using System.Linq;

namespace Engine.Core.Initialization.Services
{
	/// <summary>
	/// Represents a model processing service.
	/// </summary>
	public sealed class ModelProcessingService : IModelProcessingService
	{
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

				if (false == this._modelProcessingMappings.TryGetValue(model.GetType(), out var func))
					continue;

				_ = func.DynamicInvoke(model);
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

			result = modelProcessor.DynamicInvoke(model);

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
			var result = this._modelProcessingMappings.FirstOrDefault(e => e.Key == type);

			return result.Value;
		}
	}
}
