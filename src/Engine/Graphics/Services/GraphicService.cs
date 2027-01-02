using Engine.Core.Initialization.Services.Contracts;
using Engine.Debugging.Enums;
using Engine.Debugging.Services.Contracts;
using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Enums;
using Engine.Graphics.Models;
using Engine.Graphics.Models.Contracts;
using Engine.Graphics.Services.Contracts;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.Physics.Areas.Services.Contracts;
using Microsoft.Xna.Framework;
using System;

namespace Engine.Graphics.Services
{
	/// <summary>
	/// Builds graphics through the model processing service, and texture regions directly from their models.
	/// </summary>
	/// <param name="areaService">The area service.</param>
	/// <param name="modelProcessingService">The model processing service.</param>
	/// <param name="loggingService">The logging service.</param>
	public sealed class GraphicService(IAreaService areaService, IModelProcessingService modelProcessingService, ILoggingService loggingService) : IGraphicService
	{
		private readonly IAreaService _areaService = areaService;
		private readonly IModelProcessingService _modelProcessingService = modelProcessingService;
		private readonly ILoggingService _loggingService = loggingService;

		/// <inheritdoc />
		public IAmAGraphic GetGraphicFromModel(GraphicBaseModel model)
		{
			ArgumentNullException.ThrowIfNull(model);

			if (false == this._modelProcessingService.TryInvokeModel<IAmAGraphic>(model, out var result))
				throw this._loggingService.LogAsError(nameof(GraphicService), new ArgumentException($"No graphic can be made from a {model.GetType().Name}. No processor that makes a graphic is added for it.", nameof(model)));

			return result;
		}

		/// <inheritdoc />
		public TextureRegion GetTextureRegionFromModel(TextureRegionModel textureRegionModel)
		{
			// A tiled region divides by its texture box size, so an empty box would make the repeat count overflow when drawn.
			if ((TextureRegionMode.Tile == textureRegionModel.TextureRegionMode) &&
				((0 >= textureRegionModel.TextureBox.Width) ||
				 (0 >= textureRegionModel.TextureBox.Height)))
				throw this._loggingService.LogAsError(nameof(GraphicService), new ArgumentException($"Tiled texture region has a texture box of {textureRegionModel.TextureBox.Width} by {textureRegionModel.TextureBox.Height}. Its width and height must be above 0.", nameof(textureRegionModel)));

			SubArea displayArea;

			// A simple region draws at its texture box size, so any other display area would report the wrong bounds.
			if ((TextureRegionMode.Simple != textureRegionModel.TextureRegionMode) &&
				(textureRegionModel.DisplayArea is not null))
				displayArea = this._areaService.GetSubAreaFromModel(textureRegionModel.DisplayArea);
			else
				displayArea = new SubArea
				{
					Width = textureRegionModel.TextureBox.Width,
					Height = textureRegionModel.TextureBox.Height,
				};

			if ((TextureRegionMode.Simple == textureRegionModel.TextureRegionMode) &&
				(textureRegionModel.DisplayArea is not null) &&
				((textureRegionModel.DisplayArea.Width != textureRegionModel.TextureBox.Width) ||
				 (textureRegionModel.DisplayArea.Height != textureRegionModel.TextureBox.Height)))
				this._loggingService.Log(LogLevel.Warn, nameof(GraphicService), $"A simple texture region has a display area of {textureRegionModel.DisplayArea.Width} by {textureRegionModel.DisplayArea.Height}, but a simple region is always its texture box size of {textureRegionModel.TextureBox.Width} by {textureRegionModel.TextureBox.Height}, so the display area was ignored.");

			var result = new TextureRegion
			{
				TextureRegionMode = textureRegionModel.TextureRegionMode,
				TextureBox = textureRegionModel.TextureBox,
				DisplayArea = displayArea
			};

			return result;
		}

		/// <inheritdoc />
		public DrawTransform GetDrawTransformFromModel(DrawTransformModel drawTransformModel)
		{
			ArgumentNullException.ThrowIfNull(drawTransformModel);

			// A scale of 0 or less would hide or mirror the graphic, which the flips are for, and a value that is not a number
			// would break the drawing and the bounds culling uses.
			if ((false == float.IsFinite(drawTransformModel.Rotation)) ||
				(false == float.IsFinite(drawTransformModel.OriginX)) ||
				(false == float.IsFinite(drawTransformModel.OriginY)))
				throw this._loggingService.LogAsError(nameof(GraphicService), new ArgumentException($"Draw transform has a rotation of {drawTransformModel.Rotation} and an origin of ({drawTransformModel.OriginX}, {drawTransformModel.OriginY}). They must be numbers.", nameof(drawTransformModel)));

			if ((false == float.IsFinite(drawTransformModel.ScaleX)) ||
				(false == float.IsFinite(drawTransformModel.ScaleY)) ||
				(0 >= drawTransformModel.ScaleX) ||
				(0 >= drawTransformModel.ScaleY))
				throw this._loggingService.LogAsError(nameof(GraphicService), new ArgumentException($"Draw transform has a scale of ({drawTransformModel.ScaleX}, {drawTransformModel.ScaleY}). Both must be above 0; use the flips to mirror.", nameof(drawTransformModel)));

			var scale = new Vector2
			{
				X = drawTransformModel.ScaleX,
				Y = drawTransformModel.ScaleY,
			};
			var origin = new Vector2
			{
				X = drawTransformModel.OriginX,
				Y = drawTransformModel.OriginY,
			};
			var result = new DrawTransform
			{
				Rotation = drawTransformModel.Rotation,
				Scale = scale,
				Origin = origin,
				FlipHorizontally = drawTransformModel.FlipHorizontally,
				FlipVertically = drawTransformModel.FlipVertically,
				Tint = drawTransformModel.Tint,
			};

			return result;
		}
	}
}
