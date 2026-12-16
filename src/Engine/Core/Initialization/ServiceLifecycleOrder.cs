using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Engine.Core.Initialization
{
	/// <summary>
	/// Represents the order the lifecycle phases run in for the services of one layer.
	/// </summary>
	/// <remarks>
	/// A service must not rely on another service of its own layer having finished a phase (see
	/// <see cref="Contracts.IDoConfiguration"/>). The services it could rely on that way are the ones it is given in its
	/// constructor, so each phase runs a service before the services of its layer it depends on. Any reliance on one of them
	/// then fails on the first run, instead of working only because of the order the services happen to be listed in.
	/// Dependencies the constructor does not show, such as a property a module sets later, are not seen.
	/// </remarks>
	internal static class ServiceLifecycleOrder
	{
		/// <summary>
		/// Gets the services of a layer, each before the services of the layer it depends on. Services with no dependency
		/// between them keep the order they are listed in.
		/// </summary>
		/// <param name="serviceContractPairs">The service contract pairs of the layer.</param>
		/// <returns>The distinct services, in the order their lifecycle phases run.</returns>
		internal static object[] GetDependentsFirst((Type type, object provider)[]? serviceContractPairs)
		{
			var providers = (serviceContractPairs ?? []).Select(e => e.provider)
														.Where(e => e is not null)
														.Distinct(ReferenceEqualityComparer.Instance)
														.ToList();
			var dependents = providers.ToDictionary(e => e, e => new List<object>(), ReferenceEqualityComparer.Instance);

			foreach (var provider in providers)
			{
				var dependencies = GetDependencies(provider, providers);

				foreach (var dependency in dependencies)
					dependents[dependency].Add(provider);
			}

			var ordered = new List<object>();
			var placed = new HashSet<object>(ReferenceEqualityComparer.Instance);

			while (ordered.Count < providers.Count)
			{
				// Constructor dependencies cannot form a cycle, so some service always has all of its dependents placed.
				var next = providers.First(e => (false == placed.Contains(e)) &&
												(true == dependents[e].All(placed.Contains)));
				ordered.Add(next);
				_ = placed.Add(next);
			}

			var result = ordered.ToArray();

			return result;
		}

		/// <summary>
		/// Gets the services of the layer that the service is given in its constructor.
		/// </summary>
		/// <param name="provider">The service.</param>
		/// <param name="providers">The services of the layer.</param>
		/// <returns>The dependencies of the service within the layer.</returns>
		private static object[] GetDependencies(object provider, List<object> providers)
		{
			// The constructor with the most parameters is the primary constructor the services are built with.
			var constructor = provider.GetType()
									  .GetConstructors(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
									  .MaxBy(e => e.GetParameters().Length);

			if (constructor is null)
			{
				object[] noDependencies = [];

				return noDependencies;
			}

			var parameterTypes = constructor.GetParameters()
											.Select(e => e.ParameterType)
											.Where(e => typeof(object) != e)
											.ToArray();
			var result = providers.Where(e => (false == ReferenceEquals(e, provider)) &&
											  (true == parameterTypes.Any(type => type.IsInstanceOfType(e))))
								  .ToArray();

			return result;
		}
	}
}
