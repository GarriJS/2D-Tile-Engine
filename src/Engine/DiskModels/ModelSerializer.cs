using System.IO;
using System.Text.Json;

namespace Engine.DiskModels
{
	/// <summary>
	/// Reads and writes one type of disk model as JSON, from a stream or a file path. Writes are safe: a failed save leaves the
	/// old file as it was.
	/// </summary>
	/// <typeparam name="T">The type being serialized to.</typeparam>
	public sealed class ModelSerializer<T>
	{
		/// <summary>
		/// Deserializes the file stream.
		/// </summary>
		/// <param name="fileStream">The file stream.</param>
		/// <param name="options">The serialization options.</param>
		/// <returns>The deserialized result, or null when the JSON is null.</returns>
		public T? Deserialize(FileStream fileStream, JsonSerializerOptions? options = null)
		{
			var result = JsonSerializer.Deserialize<T>(fileStream, options);

			return result;
		}

		/// <summary>
		/// Deserializes the file path.
		/// </summary>
		/// <param name="filePath">The JSON file path.</param>
		/// <param name="options">The serialization options.</param>
		/// <returns>The deserialized result, or null when the JSON is null.</returns>
		public T? Deserialize(string filePath, JsonSerializerOptions? options = null)
		{
			using var stream = File.OpenRead(filePath);
			var result = this.Deserialize(stream, options);

			return result;
		}

		/// <summary>
		/// Serializes the data to the file path.
		/// </summary>
		/// <remarks>
		/// The data is written to a temporary file next to the target and then moved over it, so a failure while serializing leaves any existing file untouched.
		/// </remarks>
		/// <param name="filePath">The JSON file path.</param>
		/// <param name="data">The data to serialize.</param>
		/// <param name="options">The options.</param>
		public void Serialize(string filePath, T data, JsonSerializerOptions? options = null)
		{
			var folder = Path.GetDirectoryName(filePath);

			if ((false == string.IsNullOrEmpty(folder)) &&
				(false == Directory.Exists(folder)))
				Directory.CreateDirectory(folder);

			var temporaryFilePath = $"{filePath}.tmp";

			try
			{
				using (var stream = File.Create(temporaryFilePath))
					JsonSerializer.Serialize(stream, data, options);

				File.Move(temporaryFilePath, filePath, overwrite: true);
			}
			catch
			{
				if (true == File.Exists(temporaryFilePath))
					File.Delete(temporaryFilePath);

				throw;
			}
		}
	}
}
