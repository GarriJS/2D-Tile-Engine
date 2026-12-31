namespace Engine.Core.Contracts
{
	/// <summary>
	/// Represents a service that loads content once every service is configured and every registration has loaded.
	/// </summary>
	/// <remarks>
	/// Content loads layer by layer, so a service may use content from earlier layers, such as the engine's debug texture.
	/// It must not rely on another service of its own layer having loaded. Anything that needs that belongs in
	/// <see cref="IPostLoadInitialize"/>. See <see cref="IDoConfiguration"/> for the full order of the phases.
	/// </remarks>
	public interface ILoadContent
	{
		/// <summary>
		/// Loads the service's content. Called once, after every service is configured and every module's registrations have
		/// loaded.
		/// </summary>
		public void LoadContent();
	}
}
