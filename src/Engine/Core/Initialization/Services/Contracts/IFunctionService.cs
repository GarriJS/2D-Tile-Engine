using System;

namespace Engine.Core.Initialization.Services.Contracts
{
	/// <summary>
	/// Represents a function service.
	/// </summary>
	public interface IFunctionService
	{
		/// <summary>
		/// Tries to add the function.
		/// </summary>
		/// <param name="functionName">The function name.</param>
		/// <param name="function">The function.</param>
		/// <returns>A value indicating whether the function was added, which it is not when the name is taken.</returns>
		/// <exception cref="ArgumentException">Thrown when the name is null or empty.</exception>
		/// <exception cref="ArgumentNullException">Thrown when the function is null.</exception>
		internal bool TryAddFunction(string functionName, Delegate function);

		/// <summary>
		/// Adds the function.
		/// </summary>
		/// <param name="functionName">The function name.</param>
		/// <param name="function">The function.</param>
		/// <exception cref="InvalidOperationException">A function is already registered under the name.</exception>
		/// <exception cref="ArgumentException">Thrown when the name is null or empty.</exception>
		/// <exception cref="ArgumentNullException">Thrown when the function is null.</exception>
		internal void AddFunction(string functionName, Delegate function);

		/// <summary>
		/// Tries to get the function.
		/// </summary>
		/// <param name="functionName">The function name.</param>
		/// <param name="function">The function.</param>
		/// <returns>A value indicating whether the function was found.</returns>
		public bool TryGetFunction(string functionName, out Delegate function);

		/// <summary>
		/// Tries to get the typed function.
		/// </summary>
		/// <typeparam name="T">The type of the function.</typeparam>
		/// <param name="functionName">The function name.</param>
		/// <param name="typedFunction">The typed function .</param>
		/// <returns>A value indicating whether the typed function was found.</returns>
		public bool TryGetFunction<T>(string functionName, out T typedFunction) where T : Delegate;

		/// <summary>
		/// Gets the function, which must be registered under the name with the type.
		/// </summary>
		/// <typeparam name="T">The type the function must have.</typeparam>
		/// <param name="functionName">The function name.</param>
		/// <returns>The function.</returns>
		/// <exception cref="InvalidOperationException">Thrown when no function has the name, or the function has another type.</exception>
		public T GetFunction<T>(string functionName) where T : Delegate;
	}
}
