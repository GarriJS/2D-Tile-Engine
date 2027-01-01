namespace Engine.Core.Files.Models.Contracts
{
	/// <summary>
	/// Represents a live object that can be saved, by turning it back into the disk model it is built from.
	/// </summary>
	/// <typeparam name="T">The serialization type.</typeparam>
	public interface ICanBeSerialized<T>
	{
		/// <summary>
		/// Builds a disk model from the object's current state, ready to save.
		/// </summary>
		/// <returns>A new disk model. Changing it does not change the object.</returns>
		public T ToModel();
	}
}
