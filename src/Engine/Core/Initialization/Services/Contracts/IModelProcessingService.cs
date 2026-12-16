using Engine.Core.Initialization.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Engine.Core.Initialization.Services.Contracts
{
	/// <summary>
	/// Represents a model processing service.
	/// </summary>
	public interface IModelProcessingService
	{
		/// <summary>
		/// Adds the model processor, for the type of models it processes.
		/// </summary>
		/// <param name="processor">The model processor.</param>
		/// <exception cref="ArgumentException">Thrown when a processor is already added for the type.</exception>
		public void AddModelProcessor(ModelProcessor processor);

		/// <summary>
		/// Processes the initial models. A model with no processor is skipped and logged.
		/// </summary>
		/// <param name="initialModels">The initial models.</param>
		public void ProcessInitialModels(IList<object>? initialModels);

		/// <summary>
		/// Tries to invoke the model. An exception the processor throws is not caught.
		/// </summary>
		/// <param name="model">The initial model.</param>
		/// <param name="result">The result of invoking the model.</param>
		/// <returns>A value indicating whether the model processor was found for the provided model.</returns>
		public bool TryInvokeModel(object model, out object? result);

		/// <summary>
		/// Tries to invoke the model to the explicit type.
		/// </summary>
		/// <typeparam name="TResult">The desired result type.</typeparam>
		/// <param name="model">The initial model.</param>
		/// <param name="result">The result of invoking the model..</param>
		/// <returns>A value indicating whether the model processor was found for the provided model to the desired type.</returns>
		public bool TryInvokeModel<TResult>(object model, [MaybeNullWhen(false)] out TResult result);

		/// <summary>
		/// Tries to invoke the model to the explicit type or throws.
		/// </summary>
		/// <typeparam name="TResult">The desired result type.</typeparam>
		/// <param name="model">The initial model.</param>
		/// <param name="result">The result of invoking the model..</param>
		/// <returns>A value indicating whether the model processor was found for the provided model to the desired type.</returns>
		/// <exception cref="Exception">Thrown when the desired result type can't be produced from the provided model.</exception>
		public bool TryInvokeModelOrThrow<TResult>(object model, out TResult result);

		/// <summary>
		/// Gets the model processor for models of the type.
		/// </summary>
		/// <param name="type">The model type.</param>
		/// <returns>The processor, or null when there is none for the type.</returns>
		public ModelProcessor? GetModelProcessorForType(Type type);
	}
}
