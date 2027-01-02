using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Monogame.Converters
{
	/// <summary>
	/// Represents a JSON converter that saves MonoGame keys by name, such as <c>"Escape"</c>, so controls files can be read and
	/// edited by hand. It is needed because <see cref="Keys"/> is MonoGame's enum, which cannot carry a converter attribute.
	/// </summary>
	public sealed class KeysArrayJsonConverter : JsonConverter<Keys[]>
	{
		/// <inheritdoc />
		/// <remarks>
		/// Only exact key names are read. A number, an unknown name or several names joined by commas throws a
		/// <see cref="JsonException"/> naming it.
		/// </remarks>
		public override Keys[] Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			if (JsonTokenType.StartArray != reader.TokenType)
				throw new JsonException("Keys must be an array of key names.");

			var keys = new List<Keys>();

			while ((true == reader.Read()) &&
				   (JsonTokenType.EndArray != reader.TokenType))
			{
				if (JsonTokenType.String != reader.TokenType)
					throw new JsonException("Keys must be named, such as \"Escape\", not given as numbers.");

				var keyName = reader.GetString();

				// Only an exact name counts: parsing alone also takes numbers, and reads "Space, Enter" as the key both values
				// combine into.
				if ((keyName is null) ||
					(false == Enum.IsDefined(typeof(Keys), keyName)))
					throw new JsonException($"'{keyName}' is not the name of a key.");

				var key = Enum.Parse<Keys>(keyName);

				keys.Add(key);
			}

			var result = keys.ToArray();

			return result;
		}

		/// <inheritdoc />
		public override void Write(Utf8JsonWriter writer, Keys[] value, JsonSerializerOptions options)
		{
			writer.WriteStartArray();

			foreach (var key in value)
				writer.WriteStringValue(key.ToString());

			writer.WriteEndArray();
		}
	}
}
