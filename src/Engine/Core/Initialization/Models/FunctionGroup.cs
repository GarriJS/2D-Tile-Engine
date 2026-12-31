using Engine.Core.Initialization.Models.Contracts;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Engine.Core.Initialization.Models
{
	/// <summary>
	/// Represents the functions of one delegate type, keyed by name.
	/// </summary>
	/// <remarks>
	/// Modules register their functions in groups, so each function's type is written once for its group and checked by
	/// the compiler when the module is built, rather than when the function is first looked up:
	/// <c>new FunctionGroup&lt;Action&lt;UiNode&gt;&gt; { [name] = service.OnClick }</c>.
	/// </remarks>
	/// <typeparam name="T">The delegate type of every function in the group.</typeparam>
	public sealed class FunctionGroup<T> : IFunctionGroup where T : Delegate
	{
		/// <summary>
		/// Gets the functions, typed so that reading one needs no cast.
		/// </summary>
		private readonly Dictionary<string, T> _functions = [];

		/// <inheritdoc />
		IEnumerable<KeyValuePair<string, Delegate>> IFunctionGroup.Functions
		{
			get => this._functions.Select(e => new KeyValuePair<string, Delegate>(e.Key, e.Value));
		}

		/// <summary>
		/// Gets or sets the function with the name.
		/// </summary>
		/// <param name="functionName">The function name.</param>
		/// <returns>The function.</returns>
		/// <exception cref="KeyNotFoundException">Thrown when getting a name the group does not have.</exception>
		public T this[string functionName]
		{
			get => this._functions[functionName];
			set => this._functions[functionName] = value;
		}

		/// <inheritdoc />
		bool IFunctionGroup.Contains(string functionName)
		{
			var result = this._functions.ContainsKey(functionName);

			return result;
		}

		/// <inheritdoc />
		bool IFunctionGroup.TryAdd(string functionName, Delegate function)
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
		internal bool TryGet(string functionName, [MaybeNullWhen(false)] out T function)
		{
			var result = this._functions.TryGetValue(functionName, out function);

			return result;
		}
	}
}
