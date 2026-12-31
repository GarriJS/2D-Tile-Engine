namespace EngineIntegrationTests.Hosting
{
	/// <summary>
	/// Contains the names written to the event log as the engine starts, in the order the engine is expected to write them.
	/// </summary>
	public static class RecordedEvents
	{
		/// <summary>
		/// Gets the name written when the engine asks the module for its services.
		/// </summary>
		public static string GetServices { get; } = "GetServices";

		/// <summary>
		/// Gets the name written when the module's service is configured.
		/// </summary>
		public static string Configure { get; } = "Configure";

		/// <summary>
		/// Gets the name written when the engine asks the module for its registrations.
		/// </summary>
		public static string GetRegistrations { get; } = "GetRegistrations";

		/// <summary>
		/// Gets the name written when the module's service loads its content.
		/// </summary>
		public static string LoadContent { get; } = "LoadContent";

		/// <summary>
		/// Gets the name written when the engine asks the module for its startup.
		/// </summary>
		public static string GetStartup { get; } = "GetStartup";

		/// <summary>
		/// Gets the name written when the module's initial model is processed.
		/// </summary>
		public static string ProcessStartupModel { get; } = "ProcessStartupModel";

		/// <summary>
		/// Gets the name written when the module's control context is set up.
		/// </summary>
		public static string InitializeControlContext { get; } = "InitializeControlContext";

		/// <summary>
		/// Gets the name written when the module's service finishes setting up.
		/// </summary>
		public static string PostLoadInitialize { get; } = "PostLoadInitialize";
	}
}
