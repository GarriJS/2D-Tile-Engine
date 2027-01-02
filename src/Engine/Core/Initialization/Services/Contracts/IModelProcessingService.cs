using Engine.Core.Initialization.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Engine.Core.Initialization.Services.Contracts
{
	/// <summary>
	/// Turns disk models into live objects, through one registered processor per model type. It is how loaded data becomes
	/// part of the game, and how one model builds the models nested inside it without knowing their exact types.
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
		/// Tries to build the live object from the model with the processor for the model's type (see
		/// <see cref="GetModelProcessorForType"/>). An exception the processor throws is not caught.
		/// </summary>
		/// <param name="model">The model.</param>
		/// <param name="result">The object the processor built, or null when it was not run.</param>
		/// <returns>A value indicating whether a processor was run, which it is not when the model is null or no processor is added for its type.</returns>
		public bool TryInvokeModel(object model, out object? result);

		/// <summary>
		/// Tries to build a live object of the type from the model. An exception the processor throws is not caught.
		/// </summary>
		/// <typeparam name="TResult">The desired result type.</typeparam>
		/// <param name="model">The model.</param>
		/// <param name="result">The object the processor built, or the default when the call returns false.</param>
		/// <returns>
		/// A value indicating whether a processor built a <typeparamref name="TResult"/>. It is false when the model is null,
		/// no processor is added for its type, or the processor built something else; in the last case the processor still ran.
		/// </returns>
		public bool TryInvokeModel<TResult>(object model, [MaybeNullWhen(false)] out TResult result);

		/// <summary>
		/// Invokes the model, where a model that cannot produce the type is a mistake. An exception the processor throws is not
		/// caught.
		/// </summary>
		/// <typeparam name="TResult">The desired result type.</typeparam>
		/// <param name="model">The model.</param>
		/// <returns>The result of invoking the model.</returns>
		/// <exception cref="ArgumentException">Thrown, and logged, when no processor is added for the model's type.</exception>
		/// <exception cref="InvalidCastException">Thrown, and logged, when the processor's result is not a <typeparamref name="TResult"/>.</exception>
		public TResult InvokeModel<TResult>(object model);

		/// <summary>
		/// Gets the model processor for models of the type: the one added for the type itself, or else the one added for its
		/// nearest base type. A subclass of a model therefore needs no processor of its own, unless it builds something else.
		/// </summary>
		/// <param name="type">The model type.</param>
		/// <returns>The processor, or null when neither the type nor any of its base types has one.</returns>
		public ModelProcessor? GetModelProcessorForType(Type type);
	}
}
