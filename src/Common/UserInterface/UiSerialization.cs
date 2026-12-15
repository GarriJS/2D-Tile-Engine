using Engine.DiskModels;
using Engine.DiskModels.Monogame.Converters;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Common.UserInterface
{
	/// <summary>
	/// Serialization settings for user interface files.
	/// </summary>
	public static class UiSerialization
	{
		/// <summary>
		/// Creates the options for reading and writing user interface files.
		/// </summary>
		public static JsonSerializerOptions CreateOptions(DiskModelTypeResolver diskModelTypeResolver)
		{
			var result = new JsonSerializerOptions
			{
				Converters = { new RectangleJsonConverter() },
				TypeInfoResolver = diskModelTypeResolver,
				DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
				WriteIndented = true
			};

			return result;
		}
	}
}
