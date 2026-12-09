using Engine.Controls.Enums;
using Engine.Controls.Models;
using Engine.Controls.Services.Contracts;
using Engine.Core.Files.Services.Contracts;
using Engine.Core.Initialization.Services.Contracts;
using Engine.DiskModels;
using Engine.DiskModels.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Engine.Controls.Services
{
	/// <summary>
	/// Represents a action actionControlModel service.
	/// </summary>
	/// <remarks>
	/// Initializes the action actionControlModel service.
	/// </remarks>
	/// <param name="jsonService">The json service.</param>
	/// <param name="loadingInstructionsService">The loading instructions service.</param>
	public sealed class ActionControlService(IJsonService jsonService, ILoadingInstructionsService loadingInstructionsService) : IActionControlServices
	{
		private readonly IJsonService _jsonService = jsonService;
		private readonly ILoadingInstructionsService _loadingInstructionsService = loadingInstructionsService;

		/// <summary>
		/// Gets the controls file name.
		/// </summary>
		private readonly string _controlsFileName = "Controls";

		/// <summary>
		/// Gets the action actionControlModels.
		/// </summary>
		public List<ActionControlConfiguration> GetActionControls()
		{
			var actionControls = new List<ActionControlConfiguration>();
			var contentManagerNames = this._loadingInstructionsService.GetContentManagerNames();
			var serializer = new ModelSerializer<ActionControlModel[]>();

			foreach (var contentManagerName in contentManagerNames)
			{
				if (false == this._loadingInstructionsService.TryGetContentManager(contentManagerName, out var contentManager))
					continue;

				var controlNames = this._loadingInstructionsService.GetControlNamesForContentManager(contentManagerName);

				foreach (var controlName in controlNames)
				{
					using var stream = this._jsonService.GetJsonFileStream(contentManagerName, this._controlsFileName, controlName);
					var actionControlModels = serializer.Deserialize(stream);

					foreach (var actionControlModel in actionControlModels)
					{
						var actionControl = this.GetActionControlFromModel(actionControlModel);
						actionControls.Add(actionControl);
					}
				}
			}

			return actionControls;
		}

		/// <summary>
		/// Gets the action actionControlModel from the model.
		/// </summary>
		/// <param name="actionControlModel">The action actionControlModel model.</param>
		/// <returns>The action actionControlModel.</returns>
		public ActionControlConfiguration GetActionControlFromModel(ActionControlModel actionControlModel)
		{
			Keys[] controlKeys = null;
			MouseButtonTypes[] controlMouseButtons = null;

			if ((actionControlModel.ControlKeys is not null) &&
				(0 < actionControlModel.ControlKeys.Length))
			{
				controlKeys = new Keys[actionControlModel.ControlKeys.Length];

				for (int i = 0; i < actionControlModel.ControlKeys.Length; i++)
					controlKeys[i] = (Keys)actionControlModel.ControlKeys[i];
			}

			if ((actionControlModel.ControlMouseButtons is not null) &&
				(0 < actionControlModel.ControlMouseButtons.Length))
			{
				controlMouseButtons = new MouseButtonTypes[actionControlModel.ControlMouseButtons.Length];

				for (int i = 0; i < actionControlModel.ControlMouseButtons.Length; i++)
					controlMouseButtons[i] = (MouseButtonTypes)actionControlModel.ControlMouseButtons[i];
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
		/// Gets the action actionControlModel model.
		/// </summary>
		/// <param name="actionControl">The action actionControlModel.</param>
		/// <returns>The action actionControlModel model.</returns>
		private ActionControlModel GetActionControlModel(ActionControlConfiguration actionControl)
		{
			int[] controlKeys = null;
			int[] controlMouseButtons = null;

			if ((actionControl.ControlKeys is not null) &&
				(0 < actionControl.ControlKeys.Length))
			{
				controlKeys = new int[actionControl.ControlKeys.Length];

				for (int i = 0; i < actionControl.ControlKeys.Length; i++)
					controlKeys[i] = (int)actionControl.ControlKeys[i];
			}

			if ((actionControl.ControlMouseButtons is not null) &&
				(0 < actionControl.ControlMouseButtons.Length))
			{
				controlMouseButtons = new int[actionControl.ControlMouseButtons.Length];

				for (int i = 0; i < actionControl.ControlMouseButtons.Length; i++)
					controlMouseButtons[i] = (int)actionControl.ControlMouseButtons[i];
			}

			var result = new ActionControlModel
			{ 
				ActionName = actionControl.ActionName,
				ControlKeys = controlKeys,
				ControlMouseButtons = controlMouseButtons
			};

			return result;
		}
	}
}
