using Engine.Core.Initialization.Models.Contracts;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Collections.Generic;

namespace Engine.Core.Initialization.Models
{
	/// <summary>
	/// Represents the functions of one delegate type, keyed by name.
	/// </summary>
	/// <typeparam name="T">The delegate type of every function in the group.</typeparam>
	internal sealed class FunctionGroup<T> : IFunctionGroup where T : Delegate
	{
		/// <summary>
		/// Gets the functions, typed so that reading one needs no cast.
		/// </summary>
		private readonly Dictionary<string, T> _functions = [];

		/// <inheritdoc />
		public bool Contains(string functionName)
		{
			var result = this._functions.ContainsKey(functionName);

			return result;
		}

		/// <inheritdoc />
		public bool TryAdd(string functionName, Delegate function)
		{
			var result = this._functions.TryAdd(functionName, (T)function);

			return result;
		}

		/// <summary>
		/// Tries to get the function.
		/// </summary>
		/// <param name="functionName">The function name.</param>
		/// <param name="function">The function, or null when it was not found.</param>
		/// <returns>A value indicating whether a function has the name.</returns>
		public bool TryGet(string functionName, [MaybeNullWhen(false)] out T function)
		{
			var result = this._functions.TryGetValue(functionName, out function);

			return result;
		}
	}
}
