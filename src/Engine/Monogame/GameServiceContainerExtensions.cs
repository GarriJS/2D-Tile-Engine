using Microsoft.Xna.Framework;
using System;

namespace Engine.Monogame
{
	/// <summary>
	/// Provides extensions to MonoGame's service container, for composition roots that need a service to exist.
	/// </summary>
	public static class GameServiceContainerExtensions
	{
		/// <summary>
		/// Gets a service which must already be registered.
		/// </summary>
		/// <typeparam name="T">The service type.</typeparam>
		/// <param name="gameServices">The game services.</param>
		/// <returns>The service.</returns>
		/// <exception cref="InvalidOperationException">Thrown when the service is not registered.</exception>
		public static T GetRequiredService<T>(this GameServiceContainer gameServices)
			where T : class
		{
			var service = gameServices.GetService<T>()
				?? throw new InvalidOperationException($"The service {typeof(T).Name} has not been registered.");

			return service;
		}
	}
}
