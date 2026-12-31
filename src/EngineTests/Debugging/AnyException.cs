using Moq;

namespace EngineTests.Debugging
{
	/// <summary>
	/// Matches any exception type in a Moq setup of a generic method constrained to exceptions, which
	/// <see cref="It.IsAnyType"/> cannot, as it is not an exception.
	/// </summary>
	[TypeMatcher]
	public sealed class AnyException : Exception, ITypeMatcher
	{
		/// <inheritdoc />
		public bool Matches(Type typeArgument)
		{
			var result = typeof(Exception).IsAssignableFrom(typeArgument);

			return result;
		}
	}
}
