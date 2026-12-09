using Common.UserInterface.Enums;
using Common.UserInterface.Models;
using Common.UserInterface.Services.Contracts;
using Engine.DiskModels.Physics;
using Engine.Physics.Models.SubAreas;
using Engine.Physics.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace Common.UserInterface.Services
{
	/// <summary>
	/// Represents a user interface screen service.
	/// </summary>
	/// <remarks>
	/// Initializes the user interface screen service.
	/// </remarks>
	/// <param name="graphicsDeviceService">The graphics device service.</param>
	/// <param name="areaService">The area service.</param>
	sealed public class UiScreenService(IGraphicsDeviceService graphicsDeviceService, IAreaService areaService) : IUiScreenService
	{
		readonly private IGraphicsDeviceService _graphicsDeviceService = graphicsDeviceService;
		readonly private IAreaService _areaService = areaService;

		/// <summary>
		/// Gets or sets the screen zone size.
		/// </summary>
		public SubArea ScreenZoneSize { get; set; }

		/// <summary>
		/// Gets or sets the user interface zones.
		/// </summary>
		readonly private Dictionary<UiZonePositionType, UiScreenZone> _uiScreenZones = [];

		/// <summary>
		/// Gets or sets the user interface zones.
		/// </summary>
		public Dictionary<UiZonePositionType, UiScreenZone> UiScreenZones { get => this._uiScreenZones; }

		/// <summary>
		/// Gets or sets the zone type mapper.
		/// </summary>
		readonly private Dictionary<(int row, int col), UiZonePositionType> _zoneTypeMapper = new()
		{
			{ (1, 1), UiZonePositionType.Row1Col1 },
			{ (2, 1), UiZonePositionType.Row2Col1 },
			{ (3, 1), UiZonePositionType.Row3Col1 },
			{ (1, 2), UiZonePositionType.Row1Col2 },
			{ (2, 2), UiZonePositionType.Row2Col2 },
			{ (3, 2), UiZonePositionType.Row3Col2 },
			{ (1, 3), UiZonePositionType.Row1Col3 },
			{ (2, 3), UiZonePositionType.Row2Col3 },
			{ (3, 3), UiZonePositionType.Row3Col3 },
			{ (1, 4), UiZonePositionType.Row1Col4 },
			{ (2, 4), UiZonePositionType.Row2Col4 },
			{ (3, 4), UiZonePositionType.Row3Col4 }
		};

		/// <summary>
		/// Performs initialization.
		/// </summary>
		public void ConfigureService()
		{
			this.InitializeUiScreenZones();
		}

		/// <summary>
		/// Initializes the user interface zones.
		/// </summary>
		public void InitializeUiScreenZones()
		{
			this.ScreenZoneSize = new SubArea
			{
				Width = this._graphicsDeviceService.GraphicsDevice.PresentationParameters.BackBufferWidth / 4,
				Height = this._graphicsDeviceService.GraphicsDevice.PresentationParameters.BackBufferHeight / 3
			};

			for (int y = 0; y < this.ScreenZoneSize.Height * 3; y += (int)this.ScreenZoneSize.Height)
			{
				for (int x = 0; x < this.ScreenZoneSize.Width * 4; x += (int)this.ScreenZoneSize.Width)
				{
					var row = (y / (int)this.ScreenZoneSize.Height) + 1;
					var col = (x / (int)this.ScreenZoneSize.Width) + 1;

					if ((false == this._zoneTypeMapper.TryGetValue((row, col), out var zoneType)) ||
						(true == this._uiScreenZones.ContainsKey(zoneType)))
						continue;

					var areaModel = new AreaModel
					{
						Position = new PositionModel
						{
							X = x,
							Y = y,
						},
						Width = this.ScreenZoneSize.Width,
						Height = this.ScreenZoneSize.Height,
					};
					var area = this._areaService.GetAreaFromModel(areaModel);
					var zone = new UiScreenZone
					{
						UiZoneType = zoneType,
						Area = area
					};
					this._uiScreenZones.TryAdd(zoneType, zone);
				}
			}

			var noneAreaModel = new AreaModel
			{
				Position = new PositionModel
				{
					X = default,
					Y = default,
				},
				Width = this.ScreenZoneSize.Width,
				Height = this.ScreenZoneSize.Height,
			};
			var noneArea = this._areaService.GetAreaFromModel(noneAreaModel);
			var noneZone = new UiScreenZone
			{
				UiZoneType = UiZonePositionType.Unknown,
				Area = noneArea
			};
			this._uiScreenZones.TryAdd(UiZonePositionType.Unknown, noneZone);
		}
	}
}
