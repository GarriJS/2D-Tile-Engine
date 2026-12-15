using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace BaseContent
{
	/// <summary>
	/// Represents a base service provider.
	/// </summary>
	/// <param name="graphicsDeviceManager">The graphics device manager.</param>
	public sealed class BaseServiceProvider(GraphicsDeviceManager graphicsDeviceManager) : IServiceProvider
	{
		private readonly IGraphicsDeviceService _graphicsDeviceService = graphicsDeviceManager;

		/// <inheritdoc />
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
