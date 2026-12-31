namespace Engine.Core.Files.Models.Contract
{
	/// <summary>
	/// Represents a live object that can be saved, by turning it back into the disk model it is built from.
	/// </summary>
	/// <typeparam name="T">The serialization type.</typeparam>
	public interface ICanBeSerialized<T>
	{
		/// <summary>
		/// Converts the object to a serialization model.
		/// </summary>
		/// <returns>The serialization model.</returns>
		public T ToModel();
	}
}
