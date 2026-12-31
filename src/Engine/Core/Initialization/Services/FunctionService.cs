using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Models.Contracts;
using Engine.Core.Initialization.Services.Contracts;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Engine.Core.Initialization.Services
{
	/// <summary>
	/// Keeps the named functions content refers to, grouped by delegate type.
	/// </summary>
	public sealed class FunctionService : IFunctionService
	{
		/// <summary>
		/// Gets the groups of functions, one for each delegate type.
		/// </summary>
		/// <remarks>
		/// A group only holds functions of its own type, and the group for a type is always a
		/// <see cref="FunctionGroup{T}"/> of that type, so a lookup is two dictionary reads and no per-function cast.
		/// </remarks>
		private readonly Dictionary<Type, IFunctionGroup> _functionGroups = [];

		/// <inheritdoc />
		/// <remarks>
		/// The function is grouped by its own delegate type rather than <typeparamref name="T"/>, so a function passed as a
		/// plain <see cref="Delegate"/> is still found by its signature.
		/// </remarks>
		public bool TryAddFunction<T>(string functionName, T function)
			where T : Delegate
		{
			ArgumentException.ThrowIfNullOrEmpty(functionName);
			ArgumentNullException.ThrowIfNull(function);

			var signature = function.GetType();

			if (false == this._functionGroups.TryGetValue(signature, out var group))
			{
				group = CreateGroup(signature);
				this._functionGroups.Add(signature, group);
			}

			var result = group.TryAdd(functionName, function);

			return result;
		}

		/// <inheritdoc />
		public void AddFunction<T>(string functionName, T function)
			where T : Delegate
		{
			if (false == this.TryAddFunction(functionName, function))
			{
				var typeName = GetReadableTypeName(function.GetType());

				throw new InvalidOperationException($"A {typeName} named '{functionName}' is already registered. Names must be unique among functions of the same type, across modules.");
			}
		}

		/// <inheritdoc />
		public void AddFunctions(IFunctionGroup functions)
		{
			ArgumentNullException.ThrowIfNull(functions);

			// Each function is grouped by its own delegate type, which is the type of the group it came from.
			foreach (var function in functions.Functions)
				this.AddFunction(function.Key, function.Value);
		}

		/// <inheritdoc />
		public bool TryGetFunction<T>(string functionName, [MaybeNullWhen(false)] out T function)
			where T : Delegate
		{
			function = default!;

			if (true == string.IsNullOrEmpty(functionName))
				return false;

			if (false == this._functionGroups.TryGetValue(typeof(T), out var group))
				return false;

			var typedGroup = (FunctionGroup<T>)group;
			var result = typedGroup.TryGet(functionName, out function);

			return result;
		}

		/// <inheritdoc />
		/// <remarks>
		/// Use this where a missing function is a mistake, so it fails with a message saying what was asked for and what
		/// exists under the name, instead of leaving something that silently does nothing.
		/// </remarks>
		public T GetFunction<T>(string functionName)
			where T : Delegate
		{
			if (true == this.TryGetFunction<T>(functionName, out var function))
				return function;

			var expectedTypeName = GetReadableTypeName(typeof(T));
			var otherTypeNames = this.GetTypeNamesOfFunctionsNamed(functionName);

			if (0 == otherTypeNames.Length)
				throw new InvalidOperationException($"No {expectedTypeName} named '{functionName}' is registered.");

			var joinedTypeNames = string.Join(", ", otherTypeNames);

			throw new InvalidOperationException($"The function '{functionName}' is a {joinedTypeNames}, but a {expectedTypeName} was expected.");
		}

		/// <summary>
		/// Gets the readable names of the types of the functions with the name. Only used to explain a failed lookup.
		/// </summary>
		/// <param name="functionName">The function name.</param>
		/// <returns>The type names.</returns>
		private string[] GetTypeNamesOfFunctionsNamed(string functionName)
		{
			if (true == string.IsNullOrEmpty(functionName))
			{
				string[] noTypeNames = [];

				return noTypeNames;
			}

			var result = this._functionGroups.Where(e => e.Value.Contains(functionName))
											 .Select(e => GetReadableTypeName(e.Key))
											 .ToArray();

			return result;
		}

		/// <summary>
		/// Creates an empty group for functions of the delegate type.
		/// </summary>
		/// <param name="signature">The delegate type.</param>
		/// <returns>The group.</returns>
		private static IFunctionGroup CreateGroup(Type signature)
		{
			var groupType = typeof(FunctionGroup<>).MakeGenericType(signature);
			var result = (IFunctionGroup?)Activator.CreateInstance(groupType) ?? throw new InvalidOperationException($"The function group for {signature} could not be created.");

			return result;
		}

		/// <summary>
		/// Gets the name of the type as it is written in C#, such as Action&lt;UiNode&gt; rather than Action`1.
		/// </summary>
		/// <param name="type">The type.</param>
		/// <returns>The readable type name.</returns>
		private static string GetReadableTypeName(Type type)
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
