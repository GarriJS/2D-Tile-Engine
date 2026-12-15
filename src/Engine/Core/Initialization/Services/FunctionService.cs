using Engine.Core.Initialization.Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Engine.Core.Initialization.Services
{
	/// <summary>
	/// Represents a function service.
	/// </summary>
	public sealed class FunctionService : IFunctionService
	{
		/// <summary>
		/// Gets the functions.
		/// </summary>
		private readonly Dictionary<string, Delegate> _functions = [];

		/// <summary>
		/// Tries to add the function.
		/// </summary>
		/// <param name="functionName">The function name.</param>
		/// <param name="function">The function.</param>
		/// <returns>A value indicating whether the function was added, which it is not when the name is taken.</returns>
		/// <exception cref="ArgumentException">Thrown when the name is null or empty.</exception>
		/// <exception cref="ArgumentNullException">Thrown when the function is null.</exception>
		public bool TryAddFunction(string functionName, Delegate function)
		{
			ArgumentException.ThrowIfNullOrEmpty(functionName);
			ArgumentNullException.ThrowIfNull(function);

			var result = this._functions.TryAdd(functionName, function);

			return result;
		}

		/// <summary>
		/// Adds the function.
		/// </summary>
		/// <param name="functionName">The function name.</param>
		/// <param name="function">The function.</param>
		/// <exception cref="InvalidOperationException">A function is already registered under the name.</exception>
		public void AddFunction(string functionName, Delegate function)
		{
			if (false == this.TryAddFunction(functionName, function))
				throw new InvalidOperationException($"A function named '{functionName}' is already registered. Function names must be unique across modules.");
		}

		/// <summary>
		/// Tries to get the function.
		/// </summary>
		/// <param name="functionName">The function name.</param>
		/// <param name="function">The function.</param>
		/// <returns>A value indicating whether the function was found.</returns>
		public bool TryGetFunction(string functionName, out Delegate function)
		{
			var result = this._functions.TryGetValue(functionName, out function);

			return result;
		}

		/// <summary>
		/// Tries to get the typed function.
		/// </summary>
		/// <typeparam name="T">The type of the function.</typeparam>
		/// <param name="functionName">The function name.</param>
		/// <param name="typedFunction">The typed function .</param>
		/// <returns>A value indicating whether the typed function was found.</returns>
		public bool TryGetFunction<T>(string functionName, out T typedFunction)
			where T : Delegate
		{
			if (true == string.IsNullOrEmpty(functionName))
			{
				typedFunction = null;

				return false;
			}

			var found = this._functions.TryGetValue(functionName, out var function);

			if ((true == found) &&
				(function is T))
			{
				typedFunction = function as T;

				return true;
			}

			// LOGGING

			typedFunction = null;

			return false;
		}

		/// <summary>
		/// Gets the function, which must be registered under the name with the type.
		/// </summary>
		/// <remarks>
		/// Use this where a missing or mistyped function is a mistake, so it fails with a message saying which, instead of
		/// leaving something that silently does nothing.
		/// </remarks>
		/// <typeparam name="T">The type the function must have.</typeparam>
		/// <param name="functionName">The function name.</param>
		/// <returns>The function.</returns>
		/// <exception cref="InvalidOperationException">Thrown when no function has the name, or the function has another type.</exception>
		public T GetFunction<T>(string functionName)
			where T : Delegate
		{
			if ((true == string.IsNullOrEmpty(functionName)) ||
				(false == this._functions.TryGetValue(functionName, out var function)))
				throw new InvalidOperationException($"No function named '{functionName}' is registered.");

			if (function is not T typedFunction)
			{
				var actualTypeName = GetReadableTypeName(function.GetType());
				var expectedTypeName = GetReadableTypeName(typeof(T));

				throw new InvalidOperationException($"The function '{functionName}' is a {actualTypeName}, but a {expectedTypeName} was expected.");
			}

			return typedFunction;
		}

		/// <summary>
		/// Gets the name of the type as it is written in C#, such as Action&lt;UiNode&gt; rather than Action`1.
		/// </summary>
		/// <param name="type">The type.</param>
		/// <returns>The readable type name.</returns>
		public static string GetReadableTypeName(Type type)
		{
			var name = type.Name;

			if (false == type.IsGenericType)
				return name;

			var baseName = name[..name.IndexOf('`')];
			var argumentNames = type.GetGenericArguments()
									.Select(GetReadableTypeName);
			var joinedArgumentNames = string.Join(", ", argumentNames);
			var result = $"{baseName}<{joinedArgumentNames}>";

			return result;
		}
	}
}
