using Engine.Core.Initialization.Models;
using Engine.Core.Initialization.Models.BuiltIn;
using Engine.Debugging.Enums;
using Engine.Debugging.Services.Contracts;
using System;
using System.Collections.Generic;

namespace Engine.Core.Initialization
{
	/// <summary>
	/// Checks the loading instructions' linkages against the content kinds the engine and the modules read.
	/// </summary>
	/// <remarks>
	/// A linkage's folder is a plain string, so a linkage written by hand with a mistyped folder, or for a kind no module
	/// registered, would otherwise be silently never read.
	/// </remarks>
	internal static class ContentLinkageChecker
	{
		/// <summary>
		/// Gets the content kinds the engine itself reads.
		/// </summary>
		/// <returns>The registrations of the engine's content kinds.</returns>
		internal static ContentKindRegistration[] GetEngineContentKinds()
		{
			var controls = ContentKindRegistration.For<ControlContentKind>();
			var fonts = ContentKindRegistration.For<FontContentKind>();
			var images = ContentKindRegistration.For<ImageContentKind>();
			var soundEffects = ContentKindRegistration.For<SoundEffectContentKind>();
			ContentKindRegistration[] result = [controls, fonts, images, soundEffects];

			return result;
		}

		/// <summary>
		/// Logs a warning for each linkage whose folder no registered content kind reads.
		/// </summary>
		/// <param name="linkages">The linkages from the loading instructions.</param>
		/// <param name="contentKinds">The content kinds the engine and the modules registered.</param>
		/// <param name="loggingService">The logging service.</param>
		internal static void WarnAboutUnreadLinkages(IReadOnlyList<ContentManagerLinkage> linkages, IReadOnlyList<ContentKindRegistration> contentKinds, ILoggingService loggingService)
		{
			// Compared exactly, as the loading instructions service compares folders when it reads content.
			var readFolders = new HashSet<string>(StringComparer.Ordinal);

			foreach (var contentKind in contentKinds)
				_ = readFolders.Add(contentKind.ContentFolder);

			foreach (var linkage in linkages)
			{
				if (true == readFolders.Contains(linkage.ContentFolder))
					continue;

				loggingService.Log(LogLevel.Warn, nameof(ContentLinkageChecker), $"The content '{linkage.ContentName}' of the content manager '{linkage.ContentManagerName}' is in the folder '{linkage.ContentFolder}', which no registered content kind reads, so it is never loaded. Register its kind with {nameof(ContentKindRegistration)}.{nameof(ContentKindRegistration.For)}, or correct the folder.");
			}
		}
	}
}
