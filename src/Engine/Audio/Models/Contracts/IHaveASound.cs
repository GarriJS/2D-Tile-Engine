namespace Engine.Audio.Models.Contracts
{
	/// <summary>
	/// Represents something that makes a sound, so code can reach the sound without knowing the owner's type.
	/// </summary>
	public interface IHaveASound
	{
		/// <summary>
		/// Gets the sound.
		/// </summary>
		public IAmASound Sound { get; }
	}
}
