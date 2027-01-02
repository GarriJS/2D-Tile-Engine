using Engine.Controls.Enums;
using Engine.DiskModels.Converters;
using System.Text.Json;

namespace EngineTests.DiskModels
{
	public sealed class NamedEnumJsonConverterTests
	{
		private static readonly JsonSerializerOptions Options = new()
		{
			Converters = { new NamedEnumJsonConverter<MouseButton>() },
		};

		[Fact]
		public void Write_WritesTheName_AndReadsItBack()
		{
			var json = JsonSerializer.Serialize(MouseButton.XButton1, Options);
			var result = JsonSerializer.Deserialize<MouseButton>(json, Options);

			Assert.Equal("\"XButton1\"", json);
			Assert.Equal(MouseButton.XButton1, result);
		}

		[Fact]
		public void Read_Throws_ForANumber()
		{
			var exception = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<MouseButton>("1", Options));

			Assert.Contains("named", exception.Message);
		}

		[Theory]
		[InlineData("Thumb")]
		[InlineData("1")]
		[InlineData("leftbutton")]
		[InlineData("LeftButton, MiddleButton")]
		public void Read_Throws_NamingTheValue_WhenItIsNotAName(string name)
		{
			var json = $"\"{name}\"";

			var exception = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<MouseButton>(json, Options));

			Assert.Contains($"'{name}'", exception.Message);
		}
	}
}
