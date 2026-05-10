using Common.DiskModels.UserInterface;
using Common.UserInterface.Models;

namespace Common.UserInterface.Services.Contracts
{
	/// <summary>
	/// Represents a user interface zone service.
	/// </summary>
	public interface IUiZoneService
	{
        /// <summary>
        /// Tries to unload the user interface zones by name.
        /// </summary>
        /// <param name="uiZoneName">The name of the user interface zone.</param>
        /// <param name="inActiveGroupOnly">Indicates whether to unload only from the active user interface group.</param>
        /// <returns>A value indicating whether the user interface zones were successfully unloaded.</returns>
        public bool TryUnloadUserInterfaceZonesByName(string uiZoneName, bool inActiveGroupOnly);

        /// <summary>
        /// Gets the user interface zone from the model.
        /// </summary>
        /// <param name="uiZoneModel">The user interface model.</param>
        /// <returns>The user interface zone.</returns>
        public UiZone GetUiZoneFromModel(UiZoneModel uiZoneModel);
	}
}
