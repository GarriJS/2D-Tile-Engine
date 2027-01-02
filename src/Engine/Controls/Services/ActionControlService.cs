using Engine.Controls.Models;
using Engine.Controls.Services.Contracts;
using Engine.Core.Files.Services.Contracts;
using Engine.Core.Initialization.Models.BuiltIn;
using Engine.Core.Initialization.Services.Contracts;
using Engine.Debugging.Services.Contracts;
using Engine.DiskModels;
using Engine.DiskModels.Controls;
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
	/// <param name="loggingService">The logging service.</param>
	public sealed class ActionControlService(IJsonService jsonService, ILoadingInstructionsService loadingInstructionsService, ILoggingService loggingService) : IActionControlService
	{
		private readonly IJsonService _jsonService = jsonService;
		private readonly ILoadingInstructionsService _loadingInstructionsService = loadingInstructionsService;
		private readonly ILoggingService _loggingService = loggingService;

		/// <inheritdoc />
		public List<ActionControlConfiguration> GetActionControls()
		{
			var actionControls = new List<ActionControlConfiguration>();
			var contentManagerNames = this._loadingInstructionsService.GetContentManagerNames();

			foreach (var contentManagerName in contentManagerNames)
			{
				if (false == this._loadingInstructionsService.TryGetContentManager(contentManagerName, out _))
					continue;

				var controlNames = this._loadingInstructionsService.GetContentNamesForContentManager<ControlContentKind>(contentManagerName);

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
			ArgumentNullException.ThrowIfNull(actionControlModel);

			if (true == string.IsNullOrWhiteSpace(actionControlModel.ActionName))
				throw this._loggingService.LogAsError(nameof(ActionControlService), new InvalidOperationException("An action control has no action name."));

			var controlKeys = this.GetDefinedValues(actionControlModel.ControlKeys, actionControlModel.ActionName);
			var controlMouseButtons = this.GetDefinedValues(actionControlModel.ControlMouseButtons, actionControlModel.ActionName);
			var actionType = new ActionType
			{
				Name = actionControlModel.ActionName,
			};
			var result = new ActionControlConfiguration
			{
				ActionType = actionType,
				ControlKeys = controlKeys,
				ControlMouseButtons = controlMouseButtons,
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
			using var stream = this._jsonService.GetJsonFileStream(contentManagerName, ControlContentKind.ContentFolder, controlName);

			if (stream is null)
			{
				ActionControlModel[] noModels = [];

				return noModels;
			}

			var serializer = new ModelSerializer<ActionControlModel[]>();

			try
			{
				var result = serializer.Deserialize(stream) ?? [];

				return result;
			}
			catch (JsonException ex)
			{
				// The JSON error alone says where in the file it failed, but not which file.
				throw this._loggingService.LogAsError(nameof(ActionControlService), new InvalidOperationException($"The controls file '{controlName}' of the content manager '{contentManagerName}' could not be read: {ex.Message}", ex));
			}
		}

		/// <summary>
		/// Gets a copy of the keys or mouse buttons of an action control, checking each is a real value.
		/// </summary>
		/// <typeparam name="TEnum">The key or mouse button type.</typeparam>
		/// <param name="values">The keys or mouse buttons from the model.</param>
		/// <param name="actionName">The action they belong to, to name it when a value is not valid.</param>
		/// <returns>The keys or mouse buttons, or null when the model has none.</returns>
		/// <exception cref="InvalidOperationException">Thrown when a value is not a key or mouse button.</exception>
		private TEnum[]? GetDefinedValues<TEnum>(TEnum[]? values, string actionName) where TEnum : struct, Enum
		{
			if ((values is null) ||
				(0 == values.Length))
				return null;

			// Mouse buttons are read by name, but the enum converter also lets a number through.
			foreach (var value in values)
				if (false == Enum.IsDefined(value))
					throw this._loggingService.LogAsError(nameof(ActionControlService), new InvalidOperationException($"The action '{actionName}' has {value}, which is not a {typeof(TEnum).Name} value."));

			var result = (TEnum[])values.Clone();

			return result;
		}
	}
}
