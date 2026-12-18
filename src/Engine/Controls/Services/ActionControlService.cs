using Engine.Controls.Enums;
using Engine.Controls.Models;
using Engine.Controls.Services.Contracts;
using Engine.Core.Files.Services.Contracts;
using Engine.Core.Initialization.Services.Contracts;
using Engine.DiskModels;
using Engine.DiskModels.Controls;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Engine.Controls.Services
{
	/// <summary>
	/// Represents an action control service, which reads the action controls from the controls files.
	/// </summary>
	/// <param name="jsonService">The JSON service.</param>
	/// <param name="loadingInstructionsService">The loading instructions service.</param>
	public sealed class ActionControlService(IJsonService jsonService, ILoadingInstructionsService loadingInstructionsService) : IActionControlService
	{
		private readonly IJsonService _jsonService = jsonService;
		private readonly ILoadingInstructionsService _loadingInstructionsService = loadingInstructionsService;

		/// <summary>
		/// The folder the controls files are in, inside each content folder.
		/// </summary>
		private const string ControlsFolderName = "Controls";

		/// <inheritdoc />
		public List<ActionControlConfiguration> GetActionControls()
		{
			var actionControls = new List<ActionControlConfiguration>();
			var contentManagerNames = this._loadingInstructionsService.GetContentManagerNames();

			foreach (var contentManagerName in contentManagerNames)
			{
				if (false == this._loadingInstructionsService.TryGetContentManager(contentManagerName, out _))
					continue;

				var controlNames = this._loadingInstructionsService.GetControlNamesForContentManager(contentManagerName);

				foreach (var controlName in controlNames)
				{
					var actionControlModels = this.ReadControlsFile(contentManagerName, controlName);

					foreach (var actionControlModel in actionControlModels)
					{
						var actionControl = this.GetActionControlFromModel(actionControlModel);
						actionControls.Add(actionControl);
					}
				}
			}

			return actionControls;
		}

		/// <inheritdoc />
		public ActionControlConfiguration GetActionControlFromModel(ActionControlModel actionControlModel)
		{
			Keys[]? controlKeys = null;
			MouseButtonTypes[]? controlMouseButtons = null;

			if ((actionControlModel.ControlKeys is not null) &&
				(0 < actionControlModel.ControlKeys.Length))
			{
				controlKeys = new Keys[actionControlModel.ControlKeys.Length];

				for (var i = 0; i < actionControlModel.ControlKeys.Length; i++)
					controlKeys[i] = ToEnumValue<Keys>(actionControlModel.ControlKeys[i], actionControlModel.ActionName);
			}

			if ((actionControlModel.ControlMouseButtons is not null) &&
				(0 < actionControlModel.ControlMouseButtons.Length))
			{
				controlMouseButtons = new MouseButtonTypes[actionControlModel.ControlMouseButtons.Length];

				for (var i = 0; i < actionControlModel.ControlMouseButtons.Length; i++)
					controlMouseButtons[i] = ToEnumValue<MouseButtonTypes>(actionControlModel.ControlMouseButtons[i], actionControlModel.ActionName);
			}

			var result = new ActionControlConfiguration
			{
				ActionName = actionControlModel.ActionName,
				ControlKeys = controlKeys,
				ControlMouseButtons = controlMouseButtons
			};

			return result;
		}

		/// <summary>
		/// Reads the action control models of one controls file.
		/// </summary>
		/// <param name="contentManagerName">The name of the content manager the file belongs to.</param>
		/// <param name="controlName">The name of the controls file.</param>
		/// <returns>The action control models, or none when the file does not exist or holds nothing.</returns>
		/// <exception cref="InvalidOperationException">Thrown when the file is not valid JSON, naming the file.</exception>
		private ActionControlModel[] ReadControlsFile(string contentManagerName, string controlName)
		{
			using var stream = this._jsonService.GetJsonFileStream(contentManagerName, ControlsFolderName, controlName);

			if (stream is null)
				return [];

			var serializer = new ModelSerializer<ActionControlModel[]>();

			try
			{
				var result = serializer.Deserialize(stream) ?? [];

				return result;
			}
			catch (JsonException ex)
			{
				// The JSON error alone says where in the file it failed, but not which file.
				throw new InvalidOperationException($"The controls file '{controlName}' of the content manager '{contentManagerName}' could not be read: {ex.Message}", ex);
			}
		}

		/// <summary>
		/// Converts a number from a controls file to a key or mouse button.
		/// </summary>
		/// <typeparam name="TEnum">The key or mouse button type.</typeparam>
		/// <param name="value">The number.</param>
		/// <param name="actionName">The action the number belongs to, to name it when the number is not valid.</param>
		/// <returns>The key or mouse button.</returns>
		/// <exception cref="InvalidOperationException">Thrown when the number is not a key or mouse button.</exception>
		private static TEnum ToEnumValue<TEnum>(int value, string actionName) where TEnum : struct, Enum
		{
			var result = (TEnum)Enum.ToObject(typeof(TEnum), value);

			if (false == Enum.IsDefined(result))
				throw new InvalidOperationException($"The action '{actionName}' has {value}, which is not a {typeof(TEnum).Name} value.");

			return result;
		}
	}
}
