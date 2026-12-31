using Common.UserInterface.Layout;
using Common.UserInterface.Models;
using Common.UserInterface.Nodes;
using Common.UserInterface.Services.Contracts;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Models.Contracts;
using Engine.Graphics.Services.Contracts;
using Engine.Physics.Areas.Models.SubAreas;
using LevelEditor.Scenes.Services;
using LevelEditor.Scenes.Services.Contracts;
using LevelEditor.Spritesheets.Services;
using LevelEditor.Spritesheets.Services.Contracts;
using Moq;

namespace LevelEditorTests.Scenes
{
	public class SceneEditorPanelServiceTests
	{
		private readonly Mock<IUiService> _uiService = new();
		private readonly Mock<ITileMapStorageService> _tileMapStorageService = new();
		private readonly Mock<ISpritesheetButtonService> _spritesheetButtonService = new();

		private SceneEditorPanelService CreateService()
		{
			var image = new Mock<IAmAImage>();
			_ = image.Setup(e => e.Dimensions).Returns(new SubArea { Width = 24, Height = 24 });
			var imageService = new Mock<IImageService>();
			_ = imageService.Setup(e => e.GetImageFromModel(It.IsAny<ImageBaseModel>())).Returns(image.Object);
			var result = new SceneEditorPanelService(this._uiService.Object, this._tileMapStorageService.Object, this._spritesheetButtonService.Object, imageService.Object);

			return result;
		}

		private static UiNodeModel? Find(UiNodeModel node, string id)
		{
			if (id == node.Id)
				return node;

			if (node is not PanelNodeModel panel)
				return null;

			foreach (var child in panel.Children ?? [])
			{
				var found = Find(child, id);

				if (found is not null)
					return found;
			}

			return null;
		}

		[Fact]
		public void GetSavedLevelsPanelModel_ListsOneButtonPerSavedTileMap()
		{
			_ = this._tileMapStorageService.Setup(e => e.GetSavedTileMapNames()).Returns(["Alpha", "Beta", "Gamma"]);
			var service = this.CreateService();

			var panel = service.GetSavedLevelsPanelModel();

			var list = Assert.IsType<PanelNodeModel>(Find(panel, "Saved Levels List"));
			Assert.Equal(["Alpha", "Beta", "Gamma"], list.Children.Select(e => e.Id));
		}

		[Fact]
		public void GetSavedLevelsPanelModel_HasAnEmptyList_WhenNothingIsSaved()
		{
			_ = this._tileMapStorageService.Setup(e => e.GetSavedTileMapNames()).Returns([]);
			var service = this.CreateService();

			var panel = service.GetSavedLevelsPanelModel();

			var list = Assert.IsType<PanelNodeModel>(Find(panel, "Saved Levels List"));
			Assert.Empty(list.Children);
		}

		[Fact]
		public void GetSavedLevelsPanelModel_IsNamedAndScrollsPastItsMaximumHeight()
		{
			_ = this._tileMapStorageService.Setup(e => e.GetSavedTileMapNames()).Returns([]);
			var service = this.CreateService();

			var panel = service.GetSavedLevelsPanelModel();

			var list = Assert.IsType<PanelNodeModel>(Find(panel, "Saved Levels List"));
			Assert.Equal(SceneEditorPanelService.SavedLevelsPanelName, panel.Id);
			Assert.True(list.Scrollable);
			Assert.NotNull(panel.MaxHeight);
		}

		[Fact]
		public void GetTileGridPanelModel_ContainsTheToggleButton()
		{
			var service = this.CreateService();

			var panel = service.GetTileGridPanelModel();

			Assert.Equal(SceneEditorPanelService.TileGridPanelName, panel.Id);
			Assert.NotNull(Find(panel, "Toggle Tile Grid Button"));
		}

		[Fact]
		public void GetTileGridPanelModel_SizesTheToggleButton_ToItsRestingImage()
		{
			var service = this.CreateService();

			var panel = service.GetTileGridPanelModel();

			var button = Assert.IsType<ButtonNodeModel>(Find(panel, "Toggle Tile Grid Button"));
			Assert.Equal(UiLength.Pixels(24), button.Width);
			Assert.Equal(UiLength.Pixels(24), button.Height);
		}

		[Fact]
		public void RefreshSavedLevelsPanel_RemovesTheOldPanelBeforeAddingTheNewOne()
		{
			_ = this._tileMapStorageService.Setup(e => e.GetSavedTileMapNames()).Returns(["Alpha"]);
			var calls = new List<string>();
			_ = this._uiService.Setup(e => e.Remove(SceneEditorPanelService.SavedLevelsPanelName))
							   .Callback(() => calls.Add("remove"))
							   .Returns(true);
			_ = this._uiService.Setup(e => e.AddPanel(It.IsAny<PanelNodeModel>()))
							   .Callback<PanelNodeModel>(e => calls.Add($"add {e.Id}"))
							   .Returns((UiNode)null!);
			var service = this.CreateService();

			service.RefreshSavedLevelsPanel();

			Assert.Equal(["remove", $"add {SceneEditorPanelService.SavedLevelsPanelName}"], calls);
		}

		[Fact]
		public void ShowSceneEditPanels_AddsTheSpritesheetAndTileGridPanels()
		{
			var spritesheetPanel = new PanelNodeModel { Id = "Spritesheet Panel" };
			_ = this._spritesheetButtonService.Setup(e => e.GetSpritesheetPanelModel(It.IsAny<string>())).Returns(spritesheetPanel);
			var added = new List<string>();
			_ = this._uiService.Setup(e => e.AddPanel(It.IsAny<PanelNodeModel>()))
							   .Callback<PanelNodeModel>(e => added.Add(e.Id))
							   .Returns((UiNode)null!);
			var service = this.CreateService();

			service.ShowSceneEditPanels();

			Assert.Equal(["Spritesheet Panel", SceneEditorPanelService.TileGridPanelName], added);
		}

		[Fact]
		public void HideSceneEditPanels_RemovesTheSpritesheetAndTileGridPanels()
		{
			var service = this.CreateService();

			service.HideSceneEditPanels();

			this._uiService.Verify(e => e.Remove(SpritesheetButtonService.SpritesheetPanelName), Times.Once);
			this._uiService.Verify(e => e.Remove(SceneEditorPanelService.TileGridPanelName), Times.Once);
		}
	}
}
