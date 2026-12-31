using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace BaseContent
{
	/// <summary>
	/// Gives a content manager the graphics device it needs to load textures and fonts, and nothing else.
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
