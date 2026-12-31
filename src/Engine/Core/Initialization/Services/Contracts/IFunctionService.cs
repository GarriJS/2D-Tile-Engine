using Engine.Core.Initialization.Models.Contracts;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Engine.Core.Initialization.Services.Contracts
{
	/// <summary>
	/// Represents a function service, which holds the functions content refers to by name.
	/// </summary>
	/// <remarks>
	/// A function is found by its name together with its delegate type, so a name only has to be unique among functions
	/// of the same type.
	/// </remarks>
	public interface IFunctionService
	{
		/// <summary>
		/// Tries to add the function.
		/// </summary>
		/// <typeparam name="T">The delegate type of the function.</typeparam>
		/// <param name="functionName">The function name.</param>
		/// <param name="function">The function.</param>
		/// <returns>
		/// A value indicating whether the function was added, which it is not when a function of the same type has the name.
		/// </returns>
		/// <exception cref="ArgumentException">Thrown when the name is null or empty.</exception>
		/// <exception cref="ArgumentNullException">Thrown when the function is null.</exception>
		internal bool TryAddFunction<T>(string functionName, T function) where T : Delegate;

		/// <summary>
		/// Adds the function.
		/// </summary>
		/// <typeparam name="T">The delegate type of the function.</typeparam>
		/// <param name="functionName">The function name.</param>
		/// <param name="function">The function.</param>
		/// <exception cref="InvalidOperationException">Thrown when a function of the same type has the name.</exception>
		/// <exception cref="ArgumentException">Thrown when the name is null or empty.</exception>
		/// <exception cref="ArgumentNullException">Thrown when the function is null.</exception>
		internal void AddFunction<T>(string functionName, T function) where T : Delegate;

		/// <summary>
		/// Adds every function in the group, under the group's delegate type.
		/// </summary>
		/// <param name="functions">The functions.</param>
		/// <exception cref="InvalidOperationException">Thrown when a function of the same type has one of the names.</exception>
		/// <exception cref="ArgumentNullException">Thrown when the group is null.</exception>
		internal void AddFunctions(IFunctionGroup functions);

		/// <summary>
		/// Tries to get the function.
		/// </summary>
		/// <typeparam name="T">The delegate type of the function.</typeparam>
		/// <param name="functionName">The function name.</param>
		/// <param name="function">The function, or null when it was not found.</param>
		/// <returns>A value indicating whether a function of the type has the name.</returns>
		public bool TryGetFunction<T>(string functionName, [MaybeNullWhen(false)] out T function) where T : Delegate;

		/// <summary>
		/// Gets the function, which must be registered under the name with the type.
		/// </summary>
		/// <typeparam name="T">The delegate type of the function.</typeparam>
		/// <param name="functionName">The function name.</param>
		/// <returns>The function.</returns>
		/// <exception cref="InvalidOperationException">
		/// Thrown when no function of the type has the name. The message names the types of any functions that have it.
		/// </exception>
		public T GetFunction<T>(string functionName) where T : Delegate;
	}
}
