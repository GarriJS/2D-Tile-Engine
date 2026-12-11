using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace BaseContent
{
	/// <summary>
	/// Represents a base service provider.
	/// </summary>
	/// <remarks>
	/// Initializes a new instance of the base service provider.
	/// </remarks>
	/// <param name="graphicsDeviceManager">The graphics device manager.</param>
	public sealed class BaseServiceProvider(GraphicsDeviceManager graphicsDeviceManager) : IServiceProvider
	{
		private readonly IGraphicsDeviceService _graphicsDeviceService = graphicsDeviceManager;

		/// <summary>
		/// Gets the service type.
		/// </summary>
		/// <param name="serviceType">The service type.</param>
		/// <returns>The service.</returns>
		public object GetService(Type serviceType)
		{
			if (serviceType == typeof(IGraphicsDeviceService))
			{
				return this._graphicsDeviceService;
			}

			return null;
		}
	}
}
