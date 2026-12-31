using Microsoft.Xna.Framework;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Monogame.Converters
{
	public sealed class RectangleJsonConverter : JsonConverter<Rectangle>
	{
		public override Rectangle Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			var x = 0;
			var y = 0;
			var width = 0;
			var height = 0;

			while (true == reader.Read())
			{
				if (JsonTokenType.EndObject == reader.TokenType)
					break;

				if (JsonTokenType.PropertyName != reader.TokenType)
					continue;

				var propertyName = reader.GetString();
				_ = reader.Read();

				switch (propertyName)
				{
					case "x":
						x = reader.GetInt32();

						break;

					case "y":
						y = reader.GetInt32();

						break;

					case "width":
						width = reader.GetInt32();

						break;

					case "height":
						height = reader.GetInt32();

						break;
				}
			}

			var result = new Rectangle(x, y, width, height);

			return result;
		}

		public override void Write(Utf8JsonWriter writer, Rectangle value, JsonSerializerOptions options)
		{
			writer.WriteStartObject();
			writer.WriteNumber("x", value.X);
			writer.WriteNumber("y", value.Y);
			writer.WriteNumber("width", value.Width);
			writer.WriteNumber("height", value.Height);
			writer.WriteEndObject();
		}
	}
}
