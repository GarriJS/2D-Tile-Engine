using Engine.DiskModels;
using Engine.DiskModels.Physics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EngineTests.DiskModels
{
	public sealed class ModelSerializerTests : IDisposable
	{
		private readonly string _directory = Path.Combine(Path.GetTempPath(), $"ModelSerializerTests_{Guid.NewGuid():N}");

		public void Dispose()
		{
			if (true == Directory.Exists(this._directory))
				Directory.Delete(this._directory, recursive: true);
		}

		[Fact]
		public void Serialize_ThenDeserializeByPath_RoundTripsTheModel()
		{
			var serializer = new ModelSerializer<PositionModel>();
			var path = Path.Combine(this._directory, "position.json");

			serializer.Serialize(path, new PositionModel { X = 1.5f, Y = -2 });
			var result = serializer.Deserialize(path);

			Assert.Equal((1.5f, -2f), (result!.X, result.Y));
		}

		[Fact]
		public void Serialize_CreatesTheMissingDirectories()
		{
			var serializer = new ModelSerializer<PositionModel>();
			var path = Path.Combine(this._directory, "nested", "deeper", "position.json");

			serializer.Serialize(path, new PositionModel { X = 1, Y = 2 });

			Assert.True(File.Exists(path));
		}

		[Fact]
		public void Serialize_ReplacesAnExistingFile()
		{
			var serializer = new ModelSerializer<PositionModel>();
			var path = Path.Combine(this._directory, "position.json");
			serializer.Serialize(path, new PositionModel { X = 1, Y = 1 });

			serializer.Serialize(path, new PositionModel { X = 2, Y = 2 });

			Assert.Equal(2f, serializer.Deserialize(path)!.X);
		}

		[Fact]
		public void Serialize_KeepsTheExistingFile_WhenSerializingFails()
		{
			var serializer = new ModelSerializer<PositionModel>();
			var path = Path.Combine(this._directory, "position.json");
			serializer.Serialize(path, new PositionModel { X = 1, Y = 1 });
			var options = new JsonSerializerOptions
			{
				Converters = { new ThrowingConverter() },
			};

			Assert.Throws<InvalidOperationException>(() => serializer.Serialize(path, new PositionModel { X = 2, Y = 2 }, options));

			Assert.Equal(1f, serializer.Deserialize(path)!.X);
			Assert.Empty(Directory.GetFiles(this._directory, "*.tmp"));
		}

		[Fact]
		public void Serialize_LeavesNoFile_WhenSerializingFailsForANewFile()
		{
			var serializer = new ModelSerializer<PositionModel>();
			var path = Path.Combine(this._directory, "position.json");
			var options = new JsonSerializerOptions
			{
				Converters = { new ThrowingConverter() },
			};

			Assert.Throws<InvalidOperationException>(() => serializer.Serialize(path, new PositionModel { X = 2, Y = 2 }, options));

			Assert.Empty(Directory.GetFiles(this._directory));
		}

		private sealed class ThrowingConverter : JsonConverter<PositionModel>
		{
			public override PositionModel Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
			{
				throw new NotSupportedException();
			}

			public override void Write(Utf8JsonWriter writer, PositionModel value, JsonSerializerOptions options)
			{
				writer.WriteStartObject();

				throw new InvalidOperationException("serialization failed");
			}
		}

		[Fact]
		public void Serialize_UsesTheJsonPropertyNames()
		{
			var serializer = new ModelSerializer<PositionModel>();
			var path = Path.Combine(this._directory, "position.json");

			serializer.Serialize(path, new PositionModel { X = 1, Y = 2 });

			var json = File.ReadAllText(path);
			Assert.Contains("\"x\":1", json);
			Assert.Contains("\"y\":2", json);
		}

		[Fact]
		public void Deserialize_ReadsAFileStream()
		{
			var serializer = new ModelSerializer<PositionModel>();
			var path = Path.Combine(this._directory, "position.json");
			serializer.Serialize(path, new PositionModel { X = 3, Y = 4 });

			using var stream = File.OpenRead(path);
			var result = serializer.Deserialize(stream);

			Assert.Equal((3f, 4f), (result!.X, result.Y));
		}

		[Fact]
		public void Deserialize_Throws_WhenTheFileDoesNotExist()
		{
			var serializer = new ModelSerializer<PositionModel>();

			Assert.ThrowsAny<IOException>(() => serializer.Deserialize(Path.Combine(this._directory, "missing.json")));
		}
	}
}
