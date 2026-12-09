using Microsoft.Xna.Framework;
using System;

namespace Engine.Monogame
{
	/// <summary>
	/// Contains extensions for the game service container.
	/// </summary>
	static public class GameServiceContainerExtensions
	{
		/// <summary>
		/// Gets a service which must already be registered.
		/// </summary>
		/// <typeparam name="T">The service type.</typeparam>
		/// <param name="gameServices">The game services.</param>
		/// <returns>The service.</returns>
		/// <exception cref="InvalidOperationException">Thrown when the service is not registered.</exception>
		static public T GetRequiredService<T>(this GameServiceContainer gameServices)
			where T : class
		{
			return gameServices.GetService<T>()
				?? throw new InvalidOperationException($"The service {typeof(T).Name} has not been registered.");
		}
	}
}
