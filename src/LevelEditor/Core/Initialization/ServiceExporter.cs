using LevelEditor.Scenes.Models;
using LevelEditor.Scenes.Services;
using LevelEditor.Scenes.Services.Contracts;
using LevelEditor.Spritesheets.Services;
using LevelEditor.Spritesheets.Services.Contracts;
using Microsoft.Xna.Framework;
using System;

namespace LevelEditor.Core.Initialization
{
	/// <summary>
	/// Represents a service exporter
	/// </summary>
	static public class ServiceExporter
	{
		/// <summary>
		/// Gets the service contract pairs.
		/// </summary>
		/// <param name="game">The game.</param>
		/// <returns>The service contract pairs.</returns>
		static public (Type type, object provider)[] GetServiceContractPairs(Game game)
		{
			return
			[
				(typeof(EditorState), new EditorState()),
				(typeof(ISpritesheetButtonService), new SpritesheetButtonService(game.Services)),
				(typeof(ISceneEditService), new SceneEditService(game.Services)),
                (typeof(ISceneCursorInteractionService), new SceneCursorInteractionService(game.Services))
            ];
		}
	}
}
