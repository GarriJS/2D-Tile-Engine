namespace Engine.Core.Contracts
{
	/// <summary>
	/// Represents a service that initializes once every service has loaded its content and every module has started.
	/// </summary>
	/// <remarks>
	/// This is the place for work that needs content from services of the same layer. See <see cref="IDoConfiguration"/>
	/// for the full order of the phases.
	/// </remarks>
	public interface IPostLoadInitialize
	{
		/// <summary>
		/// Finishes setting up the service. Called once, after every service has loaded its content and every module has
		/// started.
		/// </summary>
		public void PostLoadInitialize();
	}
}
