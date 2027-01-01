using Common.UserInterface;
using Common.UserInterface.Enums;
using Common.UserInterface.Layout;
using Common.UserInterface.Models;
using Common.UserInterface.Nodes;
using Engine.DiskModels;
using Engine.DiskModels.Drawing;
using Engine.Graphics.Enums;
using Microsoft.Xna.Framework;
using System.Text.Json;

namespace CommonTests.UserInterface
{
	public class UiSerializationTests
	{
		private static JsonSerializerOptions Options()
		{
			var resolver = new DiskModelTypeResolver();
			resolver.RegisterAssembly(typeof(BaseDiskModel).Assembly);
			resolver.RegisterAssembly(typeof(UiNodeModel).Assembly);

			var result = UiSerialization.CreateOptions(resolver);

			return result;
		}

		private static PanelNodeModel Sample()
		{
			return new PanelNodeModel
			{
				Id = "menu",
				Anchor = UiAnchor.BottomRight,
				Width = UiLength.Percent(0.25f),
				Padding = UiEdges.All(4),
				Direction = UiDirection.Row,
				Justify = UiJustify.SpaceBetween,
				Wrap = true,
				Scrollable = true,
				MaxHeight = 300,
				Background = new SimpleImageModel
				{
					TextureName = "pallet",
					TextureRegion = new TextureRegionModel { TextureRegionMode = TextureRegionMode.Fill, TextureBox = new Rectangle(1, 2, 3, 4) }
				},
				Children =
				[
					new ButtonNodeModel
					{
						Id = "save",
						Tooltip = "Save the level",
						ClickEventName = "SAVE",
						Children = [new TextNodeModel { Text = "Save", FontName = "MonoBold", TextColor = new Color(191, 111, 74, 130) }]
					},
					new CheckboxNodeModel { Id = "grid", IsChecked = true },
					new TextInputNodeModel { Id = "name", MaxCharacters = 15, Visible = false },
					new ImageNodeModel { Id = "icon", Width = UiLength.Pixels(32), Enabled = false }
				]
			};
		}

		[Fact]
		public void Models_SurviveSavingAndLoading()
		{
			var options = Options();
			var json = JsonSerializer.Serialize<UiNodeModel>(Sample(), options);

			var loaded = Assert.IsType<PanelNodeModel>(JsonSerializer.Deserialize<UiNodeModel>(json, options));

			Assert.Equal(json, JsonSerializer.Serialize<UiNodeModel>(loaded, options));
			Assert.Equal(UiLength.Percent(0.25f), loaded.Width);
			Assert.Equal(new Rectangle(1, 2, 3, 4), ((SimpleImageModel)loaded.Background).TextureRegion!.TextureBox);
			var button = Assert.IsType<ButtonNodeModel>(loaded.Children[0]);
			Assert.Equal(new Color(191, 111, 74, 130), Assert.IsType<TextNodeModel>(button.Children[0]).TextColor);
			Assert.False(loaded.Children[2].Visible);
			Assert.Contains("\"BottomRight\"", json);
		}

		[Fact]
		public void Builder_CreatesNodes_AndConnectsClickHandlers()
		{
			var clicked = new List<string>();
			var builder = new UiNodeBuilder(name => name == "SAVE" ? node => clicked.Add(node.Id) : null);

			var root = builder.Build(Sample());
			root.Find("save").Click();

			Assert.Equal(["save"], clicked);
			Assert.IsType<UiCheckboxNode>(root.Find("grid"));
			Assert.True(((UiCheckboxNode)root.Find("grid")).IsChecked);
			Assert.False(root.Find("name").Visible);
			Assert.False(root.Find("icon").Enabled);
			Assert.Equal(UiAnchor.BottomRight, root.Anchor);
			Assert.Same(root, root.Find("save").Parent);
		}

		[Fact]
		public void Builder_RejectsUnknownClickHandlers()
		{
			var builder = new UiNodeBuilder(_ => null);

			Assert.Throws<InvalidOperationException>(() => builder.Build(Sample()));
		}
	}
}
