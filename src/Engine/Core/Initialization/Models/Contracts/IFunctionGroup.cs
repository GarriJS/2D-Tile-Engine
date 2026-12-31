using System;
using System.Collections.Generic;

namespace Engine.Core.Initialization.Models.Contracts
{
	/// <summary>
	/// Represents the functions of one delegate type, which lets groups of different types be held together, both in the
	/// function service and in a module's registrations.
	/// </summary>
	public interface IFunctionGroup
	{
		/// <summary>
		/// Gets the functions, keyed by name. Each one has the delegate type of the group.
		/// </summary>
		internal IEnumerable<KeyValuePair<string, Delegate>> Functions { get; }

		/// <summary>
		/// Determines if the group has a function with the name.
		/// </summary>
		/// <param name="functionName">The function name.</param>
		/// <returns>A value indicating whether a function has the name.</returns>
		internal bool Contains(string functionName);

		/// <summary>
		/// Tries to add the function.
		/// </summary>
		/// <param name="functionName">The function name.</param>
		/// <param name="function">The function, which must have the delegate type of the group.</param>
		/// <returns>A value indicating whether the function was added, which it is not when the name is taken.</returns>
		internal bool TryAdd(string functionName, Delegate function);
	}
}
