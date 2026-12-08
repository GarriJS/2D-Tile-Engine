using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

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
		/// Processes the initial models.
		/// </summary>
		/// <param name="initialModelsProvider">The initial models provider.</param>
		/// <param name="gameService">The game services.</param>
		public void ProcessInitialModels(Func<GameServiceContainer, IList<object>> initialModelsProvider, GameServiceContainer gameService);

		/// <summary>
		/// Tries to invokes the model.
		/// </summary>
		/// <param name="model">The initial model.</param>
		/// <param name="result">The result of invoking the model.</param>
		/// <returns>A value indicating whether the model processor was found for the provided model.</returns>
		public bool TryInvokeModel(object model, out object result);

		/// <summary>
		/// Tries to invoke the model to the explicit type.
		/// </summary>
		/// <typeparam name="Tresult">The desired result type.</typeparam>
		/// <param name="model">The initial model.</param>
		/// <param name="result">The result of invoking the model..</param>
		/// <returns>A value indicating whether the model processor was found for the provided model to the desired type.</returns>
		public bool TryInvokeModel<Tresult>(object model, out Tresult result);

		/// <summary>
		/// Tries to invoke the model to the explicit type or throws.
		/// </summary>
		/// <typeparam name="Tresult">The desired result type.</typeparam>
		/// <param name="model">The initial model.</param>
		/// <param name="result">The result of invoking the model..</param>
		/// <returns>A value indicating whether the model processor was found for the provided model to the desired type.</returns>
		/// <exception cref="Exception">Thrown when the desired result type can't be produced from the provided model.</exception>
		public bool TryInvokeModelOrThrow<Tresult>(object model, out Tresult result);

		/// <summary>
		/// Gets the model processors for the given type.
		/// </summary>
		/// <param name="type">The type.</param>
		/// <returns>A dictionary of the processors for the type.</returns>
		public Delegate GetModelProcessorsForType(Type type);
	}
}
