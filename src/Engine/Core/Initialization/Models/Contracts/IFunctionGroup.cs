using System;

namespace Engine.Core.Initialization.Models.Contracts
{
	/// <summary>
	/// Represents the functions of one delegate type, which lets the function service hold groups of different types together.
	/// </summary>
	internal interface IFunctionGroup
	{
		/// <summary>
		/// Determines if the group has a function with the name.
		/// </summary>
		/// <param name="functionName">The function name.</param>
		/// <returns>A value indicating whether a function has the name.</returns>
		public bool Contains(string functionName);

		/// <summary>
		/// Tries to add the function.
		/// </summary>
		/// <param name="functionName">The function name.</param>
		/// <param name="function">The function, which must have the delegate type of the group.</param>
		/// <returns>A value indicating whether the function was added, which it is not when the name is taken.</returns>
		public bool TryAdd(string functionName, Delegate function);
	}
}
