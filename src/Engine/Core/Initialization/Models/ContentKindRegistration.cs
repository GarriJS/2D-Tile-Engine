using Engine.Core.Initialization.Models.Contracts;

namespace Engine.Core.Initialization.Models
{
	/// <summary>
	/// Represents a kind of content a module reads, so start-up knows which content folders are read and can warn about a
	/// linkage that nothing reads.
	/// </summary>
	public sealed class ContentKindRegistration
	{
		/// <summary>
		/// Creates the registration, which <see cref="For{TContentKind}"/> does with the kind's folder.
		/// </summary>
		/// <param name="contentFolder">The folder the kind reads.</param>
		private ContentKindRegistration(string contentFolder)
		{
			this.ContentFolder = contentFolder;
		}

		/// <summary>
		/// Gets the folder the kind reads, inside each content manager's folder.
		/// </summary>
		public string ContentFolder { get; }

		/// <summary>
		/// Gets the registration of a content kind.
		/// </summary>
		/// <typeparam name="TContentKind">The content kind.</typeparam>
		/// <returns>The registration.</returns>
		public static ContentKindRegistration For<TContentKind>() where TContentKind : IAmAContentKind
		{
			var result = new ContentKindRegistration(TContentKind.ContentFolder);

			return result;
		}
	}
}
