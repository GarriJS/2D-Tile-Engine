using Engine.Cameras.Models;
using Engine.Graphics.Models.Contracts;
using Engine.Physics.Models.SubAreas;
using Engine.RunTime.Models;
using LevelEditor.Scenes.Models;
using Microsoft.Xna.Framework;
using Moq;

namespace LevelEditorTests.Scenes
{
	public class GridBackgroundTests
	{
		[Theory]
		[InlineData(400, 300, 1, 0, 0, 960, 640)]
		[InlineData(-100, -100, 1, -640, -640, 960, 960)]
		[InlineData(400, 300, 0.5f, -640, -320, 1920, 1280)]
		public void Draw_CoversTheVisibleArea_FromACornerOnThePattern(float centerX, float centerY, float zoom, float expectedX, float expectedY, float expectedWidth, float expectedHeight)
		{
			var camera = new Camera
			{
				Position =
				{
					Coordinates = new Vector2(centerX, centerY),
				},
				Viewport = new SubArea
				{
					Width = 800,
					Height = 600,
				},
				Zoom = zoom,
			};
			var drawnSize = Vector2.Zero;
			var drawnAt = Vector2.Zero;
			var graphic = new Mock<IAmAGraphic>();
			graphic.Setup(e => e.SetDrawDimensions(It.IsAny<SubArea>()))
				   .Callback<SubArea>(e => drawnSize = e.Size);
			graphic.Setup(e => e.Draw(It.IsAny<GameTime>(), It.IsAny<DrawContext>(), It.IsAny<Vector2>(), It.IsAny<Color>(), It.IsAny<Vector2>()))
				   .Callback<GameTime, DrawContext, Vector2, Color, Vector2>((_, _, coordinates, _, _) => drawnAt = coordinates);
			var gridBackground = new GridBackground
			{
				DrawLayer = 1,
				Camera = camera,
				Graphic = graphic.Object,
				PatternSize = 320,
			};

			gridBackground.Draw(new GameTime(), null!);

			Assert.Equal(new Vector2(expectedX, expectedY), drawnAt);
			Assert.Equal(new Vector2(expectedWidth, expectedHeight), drawnSize);
		}
	}
}
