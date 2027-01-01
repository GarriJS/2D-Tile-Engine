namespace Engine.Core.Contracts
{
	/// <summary>
	/// Represents a service that gets ready once every service has loaded its content, before the modules start.
	/// </summary>
	/// <remarks>
	/// This is the place for work that needs content from services of the same layer. It is the last service phase, so every
	/// service is fully set up by the time a module's start-up models and control context run. See <see cref="IConfigure"/>
	/// for the full order of the phases.
	/// </remarks>
	public interface IPrepare
	{
		/// <summary>
		/// Gets the service ready to be used. Called once, after every service has loaded its content and before any module
		/// starts.
		/// </summary>
		public void Prepare();
	}
}
