using Common.DiskModels.UserInterface;
using Common.UserInterface.Models;
using Common.UserInterface.Services.Contracts;

namespace Common.UserInterface.Services
{
	/// <summary>
	/// Represents a user interface margin service.
	/// </summary>
	sealed public class UiMarginService : IUiMarginService
	{
		/// <summary>
		/// Gets the user interface margin from the model.
		/// </summary>
		/// <param name="model">The user interface margin model.</param>
		/// <returns>The user interface margin.</returns>
		public UiMargin GetUiMarginFromModel(UiMarginModel model)
		{
			if (model is null)
				return default;

			var result = new UiMargin
			{
				TopMargin = model.TopMargin,
				BottomMargin = model.BottomMargin,
				LeftMargin = model.LeftMargin,
				RightMargin = model.RightMargin,
			};

			return result;
		}
	}
}
