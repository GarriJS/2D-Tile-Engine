namespace Engine.Core.Initialization.Models.Contracts
{
	/// <summary>
	/// Represents a kind of content that content managers load, such as fonts or images, and the folder it is kept in.
	/// </summary>
	/// <remarks>
	/// Each kind of content is its own class, and content is read by kind, so a project adds a kind by adding a class. Kinds
	/// are never created: their members are static, and they are used only as type arguments. A
	/// <see cref="ContentManagerLinkage"/> belongs to a kind when its folder is the kind's <see cref="ContentFolder"/>.
	/// </remarks>
	public interface IAmAContentKind
	{
		/// <summary>
		/// Gets the folder the content of the kind is in, inside each content manager's folder.
		/// </summary>
		/// <remarks>
		/// It is the one place the folder is named, so finding the content and loading it can't disagree. Match the folder's
		/// case exactly, as file names are case sensitive on some systems.
		/// </remarks>
		public static abstract string ContentFolder { get; }
	}
}
