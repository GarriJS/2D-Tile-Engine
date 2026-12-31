namespace Engine.Core.Initialization.Models
{
	/// <summary>
	/// Represents a link between a piece of content and the content manager it loads from, giving where the content is: the
	/// content manager, the folder inside it, and the content's name.
	/// </summary>
	public sealed class ContentManagerLinkage
	{
		/// <summary>
		/// Gets or sets the content manager name.
		/// </summary>
		public required string ContentManagerName { get; set; }

		/// <summary>
		/// Gets or sets the folder the content is in, inside the content manager's folder.
		/// </summary>
		/// <remarks>
		/// Set it from the content kind's <c>ContentFolder</c>, as content is read by kind and matched on that folder.
		/// </remarks>
		public required string ContentFolder { get; set; }

		/// <summary>
		/// Gets or sets the content name.
		/// </summary>
		public required string ContentName { get; set; }
	}
}
