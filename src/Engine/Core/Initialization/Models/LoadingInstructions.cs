using Microsoft.Xna.Framework.Content;
using System.Collections.Generic;

namespace Engine.Core.Initialization.Models
{
	/// <summary>
	/// Represents what the game tells the engine about its content before it starts: the content managers to load with, and
	/// which content each one loads from which folder.
	/// </summary>
	public sealed class LoadingInstructions
	{
		/// <summary>
		/// Gets or sets the content managers.
		/// </summary>
		public required Dictionary<string, ContentManager> ContentManagers { get; set; }

		/// <summary>
		/// Gets or sets the linkages, each linking a piece of content to the content manager and folder it loads from.
		/// </summary>
		/// <remarks>
		/// The engine reads the kinds in <c>Engine.Core.Initialization.Models.BuiltIn</c>, and a game can add kinds of its own.
		/// A kind with no linkages in its folder has no content.
		/// </remarks>
		public required List<ContentManagerLinkage> Linkages { get; set; }
	}
}
