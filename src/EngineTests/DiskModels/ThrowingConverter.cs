using Engine.DiskModels.Physics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EngineTests.DiskModels
{
	/// <summary>
	/// Represents a JSON converter that fails part way through writing, to test that a failed save leaves no file behind.
	/// </summary>
	public sealed class ThrowingConverter : JsonConverter<PositionModel>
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
}
