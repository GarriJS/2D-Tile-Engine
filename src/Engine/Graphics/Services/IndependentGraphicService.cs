using Engine.Debugging.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.Graphics.Models;
using Engine.Graphics.Services.Contracts;
using Engine.Physics.Positions.Services.Contracts;
using System;

namespace Engine.Graphics.Services
{
	/// <summary>
	/// Builds independent graphics, with the position from the position service and the graphic from the graphic service.
	/// </summary>
	/// <param name="positionService">The position service.</param>
	/// <param name="graphicService">The graphic service, which builds the graphic of any graphic model.</param>
	/// <param name="loggingService">The logging service, which explains why a model could not be built.</param>
	public sealed class IndependentGraphicService(IPositionService positionService, IGraphicService graphicService, ILoggingService loggingService) : IIndependentGraphicService
	{
		private readonly IPositionService _positionService = positionService;
		private readonly IGraphicService _graphicService = graphicService;
		private readonly ILoggingService _loggingService = loggingService;

		/// <inheritdoc />
		public IndependentGraphic GetIndependentGraphicFromModel(IndependentGraphicModel independentGraphicModel, int? drawLayer = null)
		{
			ArgumentNullException.ThrowIfNull(independentGraphicModel);

			if (independentGraphicModel.Graphic is null)
				throw this._loggingService.LogAsError(nameof(IndependentGraphicService), new ArgumentException("Independent graphic does not have a graphic.", nameof(independentGraphicModel)));

			var graphic = this._graphicService.GetGraphicFromModel(independentGraphicModel.Graphic);
			var position = this._positionService.GetPositionFromModel(independentGraphicModel.Position);
			// A model saved before transforms existed has none, and draws as it always did.
			var transform = (independentGraphicModel.Transform is null) ? DrawTransform.IDENTITY : this._graphicService.GetDrawTransformFromModel(independentGraphicModel.Transform);
			var result = new IndependentGraphic
			{
				DrawLayer = drawLayer ?? independentGraphicModel.DrawLayer,
				Position = position,
				Graphic = graphic,
				Transform = transform,
			};

			return result;
		}
	}
}
