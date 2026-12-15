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

		/// <inheritdoc />
		public bool TryAddFunction(string functionName, Delegate function)
		{
			ArgumentException.ThrowIfNullOrEmpty(functionName);
			ArgumentNullException.ThrowIfNull(function);

			var result = this._functions.TryAdd(functionName, function);

			return result;
		}

		/// <inheritdoc />
		public void AddFunction(string functionName, Delegate function)
		{
			if (false == this.TryAddFunction(functionName, function))
				throw new InvalidOperationException($"A function named '{functionName}' is already registered. Function names must be unique across modules.");
		}

		/// <inheritdoc />
		public bool TryGetFunction(string functionName, out Delegate function)
		{
			var result = this._functions.TryGetValue(functionName, out function);

			return result;
		}

		/// <inheritdoc />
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

		/// <inheritdoc />
		/// <remarks>
		/// Use this where a missing or mistyped function is a mistake, so it fails with a message saying which, instead of
		/// leaving something that silently does nothing.
		/// </remarks>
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
