using Common.Controls.Cursors.Services.Contracts;
using Common.Tiling.Models;
using Common.Tiling.Services.Contracts;
using Engine.Controls.Models;
using Engine.Controls.Services.Contracts;
using Engine.Core.Assets.Services.Contracts;
using Engine.DiskModels.Physics.Contracts;
using Engine.Graphics.Services.Contracts;
using Engine.Physics.Models.Contracts;
using Engine.Physics.Services.Contracts;
using Engine.RunTime.Models.Contracts;
using Engine.RunTime.Services.Contracts;
using LevelEditor.Scenes.Models;
using LevelEditor.Scenes.Services;
using LevelEditor.Scenes.Services.Contracts;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Moq;

namespace LevelEditorTests.Scenes
{
	public class SceneEditServiceTests
	{
		private readonly Mock<IAreaService> _areaService = new();
		private readonly Mock<IRuntimeDrawService> _runtimeDrawService = new();
		private readonly Mock<ISceneEditorPanelService> _sceneEditorPanelService = new();
		private readonly Mock<IControlService> _controlService = new();
		private readonly Mock<IGraphicsDeviceService> _graphicsDeviceService = new();
		private readonly Mock<ICursorService> _cursorService = new();
		private readonly Mock<IHoverStateService> _hoverStateService = new();
		private readonly Mock<ITileService> _tileService = new();
		private readonly Mock<IIndependentGraphicService> _independentGraphicService = new();
		private readonly Mock<IRuntimeOverlaidDrawService> _runtimeOverlaidDrawService = new();
		private readonly Mock<IAssetService> _assetService = new();

		private SceneEditService CreateService()
		{
			var result = new SceneEditService(this._areaService.Object, this._runtimeDrawService.Object, this._sceneEditorPanelService.Object, this._controlService.Object, this._graphicsDeviceService.Object, new EditorState(), this._cursorService.Object, this._hoverStateService.Object, this._tileService.Object, this._independentGraphicService.Object, this._runtimeOverlaidDrawService.Object, this._assetService.Object);

			return result;
		}

		[Fact]
		public void CreateNewScene_ReturnsSceneWithTheName_WithoutMakingItCurrent()
		{
			_ = this._areaService.Setup(e => e.GetAreaFromModel(It.IsAny<IAmAAreaModel>())).Returns(new Mock<IAmAArea>().Object);
			var service = this.CreateService();

			var scene = service.CreateNewScene(setCurrent: false, "Castle");

			Assert.Equal("Castle", scene.SceneName);
			Assert.NotNull(scene.TileMap);
			Assert.Null(service.CurrentScene);
			this._sceneEditorPanelService.Verify(e => e.ShowSceneEditPanels(), Times.Never);
			this._runtimeDrawService.Verify(e => e.AddDrawable(It.IsAny<IAmDrawable>()), Times.Never);
		}

		[Fact]
		public void CreateNewScene_UsesTheGivenTileMap()
		{
			var tileMap = new TileMap
			{
				TileMapName = "Given",
				Area = new Mock<IAmAArea>().Object,
				DrawLayer = 1,
			};
			var service = this.CreateService();

			var scene = service.CreateNewScene(setCurrent: false, tileMap, "Given Scene");

			Assert.Same(tileMap, scene.TileMap);
			Assert.Equal("Given Scene", scene.SceneName);
		}

		[Fact]
		public void UnloadCurrentScene_DoesNothing_WhenNoSceneIsLoaded()
		{
			var service = this.CreateService();

			service.UnloadCurrentScene();

			this._sceneEditorPanelService.Verify(e => e.HideSceneEditPanels(), Times.Never);
			this._runtimeDrawService.Verify(e => e.RemoveDrawable(It.IsAny<IAmDrawable>()), Times.Never);
			this._controlService.Verify(e => e.SetControlContext(It.IsAny<ControlContext>()), Times.Never);
			this._assetService.Verify(e => e.CollectAndSweep(), Times.Never);
		}
	}
}
