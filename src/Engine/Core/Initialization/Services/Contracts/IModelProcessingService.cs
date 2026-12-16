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
		/// Adds the model processor for the type.
		/// </summary>
		/// <param name="type">The model type.</param>
		/// <param name="processor">The model processor.</param>
		public void AddModelProcessor(Type type, Delegate processor);

		/// <summary>
		/// Processes the initial models. A model with no processor is skipped and logged.
		/// </summary>
		/// <param name="initialModels">The initial models.</param>
		public void ProcessInitialModels(IList<object>? initialModels);

		/// <summary>
		/// Tries to invokes the model.
		/// </summary>
		/// <param name="model">The initial model.</param>
		/// <param name="result">The result of invoking the model.</param>
		/// <returns>A value indicating whether the model processor was found for the provided model.</returns>
		/// <remarks>An exception the processor throws is rethrown as it is, not wrapped.</remarks>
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
		/// Gets the model processors for the given type.
		/// </summary>
		/// <param name="type">The type.</param>
		/// <returns>A dictionary of the processors for the type.</returns>
		public Delegate? GetModelProcessorsForType(Type type);
	}
}
