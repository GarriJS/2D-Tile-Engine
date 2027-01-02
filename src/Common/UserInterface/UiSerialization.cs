using Engine.DiskModels;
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
			var result = new JsonSerializerOptions(diskModelTypeResolver.SerializerOptions)
			{
				DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
				WriteIndented = true
			};

			return result;
		}
	}
}
