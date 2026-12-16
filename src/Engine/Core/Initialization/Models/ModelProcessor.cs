using System;

namespace Engine.Core.Initialization.Models
{
	/// <summary>
	/// Represents the processor that turns models of one type into something else, such as a disk model into the live object.
	/// </summary>
	public sealed class ModelProcessor
	{
		/// <summary>
		/// The function that processes a model of <see cref="ModelType"/>.
		/// </summary>
		private readonly Func<object, object?> _processor;

		/// <summary>
		/// Creates the processor, which <see cref="For{TModel, TResult}"/> does with the types of a function kept.
		/// </summary>
		/// <param name="modelType">The type of the models the processor processes.</param>
		/// <param name="processor">The function that processes a model of that type.</param>
		private ModelProcessor(Type modelType, Func<object, object?> processor)
		{
			this.ModelType = modelType;
			this._processor = processor;
		}

		/// <summary>
		/// Gets the type of the models the processor processes. Only models of exactly this type are matched.
		/// </summary>
		public Type ModelType { get; }

		/// <summary>
		/// Creates a processor from a function. The function keeps its types, and is called directly when a model is
		/// processed, with no reflection.
		/// </summary>
		/// <remarks>
		/// The type arguments are given by the caller, as they cannot be worked out from a method group. A method with optional
		/// parameters needs a lambda that calls it, as a method group does not use the defaults.
		/// </remarks>
		/// <typeparam name="TModel">The type of the models the function processes.</typeparam>
		/// <typeparam name="TResult">The type of the result.</typeparam>
		/// <param name="processor">The function that processes a model.</param>
		/// <returns>The processor.</returns>
		public static ModelProcessor For<TModel, TResult>(Func<TModel, TResult> processor)
			where TModel : class
		{
			ArgumentNullException.ThrowIfNull(processor);

			Func<object, object?> untypedProcessor = model => processor((TModel)model);
			var modelType = typeof(TModel);
			var result = new ModelProcessor(modelType, untypedProcessor);

			return result;
		}

		/// <summary>
		/// Processes the model.
		/// </summary>
		/// <param name="model">The model, which must be of <see cref="ModelType"/>.</param>
		/// <returns>The result, which is null when the processor returns nothing.</returns>
		/// <exception cref="InvalidCastException">Thrown when the model is not of <see cref="ModelType"/>.</exception>
		public object? Process(object model)
		{
			var result = this._processor(model);

			return result;
		}
	}
}
