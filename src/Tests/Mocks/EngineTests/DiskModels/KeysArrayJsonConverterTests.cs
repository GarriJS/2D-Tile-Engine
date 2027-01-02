using Engine.DiskModels.Controls;
using Engine.DiskModels.Monogame.Converters;
using Microsoft.Xna.Framework.Input;
using System.Text.Json;

namespace EngineTests.DiskModels
{
	public sealed class KeysArrayJsonConverterTests
	{
		private static readonly JsonSerializerOptions Options = new()
		{
			Converters = { new KeysArrayJsonConverter() },
		};

		[Fact]
		public void Read_ReadsKeysByName()
		{
			var result = JsonSerializer.Deserialize<Keys[]>("""["Space","Escape","LeftShift"]""", Options);

			Assert.Equal([Keys.Space, Keys.Escape, Keys.LeftShift], result);
		}

		[Fact]
		public void Read_ReadsAnEmptyArray()
		{
			var result = JsonSerializer.Deserialize<Keys[]>("[]", Options);

			Assert.Empty(result!);
		}

		[Fact]
		public void Write_WritesKeysByName_AndReadsThemBack()
		{
			Keys[] keys = [Keys.A, Keys.Enter];

			var json = JsonSerializer.Serialize(keys, Options);
			var result = JsonSerializer.Deserialize<Keys[]>(json, Options);

			Assert.Equal("""["A","Enter"]""", json);
			Assert.Equal(keys, result);
		}

		[Theory]
		[InlineData("\"Space\"")]
		[InlineData("{}")]
		[InlineData("32")]
		public void Read_Throws_WhenTheKeysAreNotAnArray(string json)
		{
			var exception = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Keys[]>(json, Options));

			Assert.Contains("array", exception.Message);
		}

		[Theory]
		[InlineData("[32]")]
		[InlineData("[null]")]
		[InlineData("[true]")]
		public void Read_Throws_WhenAKeyIsNotAName(string json)
		{
			var exception = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Keys[]>(json, Options));

			Assert.Contains("named", exception.Message);
		}

		[Theory]
		[InlineData("Spacebar")]
		[InlineData("32")]
		[InlineData("space")]
		[InlineData("Space, Enter")]
		[InlineData("")]
		public void Read_Throws_NamingTheValue_WhenItIsNotTheNameOfAKey(string keyName)
		{
			var json = $"[\"{keyName}\"]";

			var exception = Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Keys[]>(json, Options));

			Assert.Contains($"'{keyName}'", exception.Message);
		}

		[Fact]
		public void ActionControlModel_ReadsItsKeysThroughTheConverter_AndKeepsMissingKeysNull()
		{
			var withKeys = JsonSerializer.Deserialize<ActionControlModel>("""{"actionName":"Jump","controlKeys":["Space"]}""");
			var withoutKeys = JsonSerializer.Deserialize<ActionControlModel>("""{"actionName":"Jump","controlKeys":null}""");

			Assert.Equal([Keys.Space], withKeys!.ControlKeys);
			Assert.Null(withoutKeys!.ControlKeys);
		}
	}
}
