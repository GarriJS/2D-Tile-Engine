using Engine.DiskModels.Monogame.Converters;
using Microsoft.Xna.Framework;
using System.Text.Json;

namespace EngineTests.DiskModels
{
	public sealed class RectangleJsonConverterTests
	{
		private static JsonSerializerOptions CreateOptions()
		{
			var result = new JsonSerializerOptions { Converters = { new RectangleJsonConverter() } };

			return result;
		}

		[Fact]
		public void Write_WritesTheFourFieldsAsAnObject()
		{
			var json = JsonSerializer.Serialize(new Rectangle(1, 2, 3, 4), CreateOptions());

			Assert.Equal("{\"x\":1,\"y\":2,\"width\":3,\"height\":4}", json);
		}

		[Fact]
		public void Read_ReadsTheFourFields()
		{
			var result = JsonSerializer.Deserialize<Rectangle>("{\"x\":1,\"y\":2,\"width\":3,\"height\":4}", CreateOptions());

			Assert.Equal(new Rectangle(1, 2, 3, 4), result);
		}

		[Fact]
		public void Read_DefaultsMissingFieldsToZero()
		{
			var result = JsonSerializer.Deserialize<Rectangle>("{\"width\":3}", CreateOptions());

			Assert.Equal(new Rectangle(0, 0, 3, 0), result);
		}

		[Fact]
		public void Read_IgnoresUnknownFields()
		{
			var result = JsonSerializer.Deserialize<Rectangle>("{\"x\":1,\"y\":2,\"width\":3,\"height\":4,\"extra\":9}", CreateOptions());

			Assert.Equal(new Rectangle(1, 2, 3, 4), result);
		}
	}
}
