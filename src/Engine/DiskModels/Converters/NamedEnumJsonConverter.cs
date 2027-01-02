using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Converters
{
	/// <summary>
	/// Represents a JSON converter that saves an enum by name and reads only exact names, for values people write by hand,
	/// such as the mouse buttons in a controls file.
	/// </summary>
	/// <remarks>
	/// <see cref="JsonStringEnumConverter{TEnum}"/> also reads numbers, and reads names joined by commas as the value they
	/// combine into, so a typo can quietly become another value.
	/// </remarks>
	/// <typeparam name="TEnum">The enum.</typeparam>
	public sealed class NamedEnumJsonConverter<TEnum> : JsonConverter<TEnum> where TEnum : struct, Enum
	{
		/// <inheritdoc />
		/// <remarks>A number, an unknown name or several names joined by commas throws a <see cref="JsonException"/> naming it.</remarks>
		public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			if (JsonTokenType.String != reader.TokenType)
				throw new JsonException($"A {typeof(TEnum).Name} must be named, not given as a number.");

			var name = reader.GetString();

			if ((name is null) ||
				(false == Enum.IsDefined(typeof(TEnum), name)))
				throw new JsonException($"'{name}' is not the name of a {typeof(TEnum).Name}.");

			var result = Enum.Parse<TEnum>(name);

			return result;
		}

		/// <inheritdoc />
		public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
		{
			var name = value.ToString();
			writer.WriteStringValue(name);
		}
	}
}
