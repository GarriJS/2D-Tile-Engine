namespace Engine.Core.Initialization.Models
{
	/// <summary>
	/// Represents a content manager linkage.
	/// </summary>
	public sealed class ContentManagerLinkage
	{
		/// <summary>
		/// Gets or sets the content manager name.
		/// </summary>
		public required string ContentManagerName { get; set; }

		/// <summary>
		/// Gets or sets the content name.
		/// </summary>
		public required string ContentName { get; set; }
	}
}
