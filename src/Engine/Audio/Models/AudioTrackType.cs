using Engine.Core.Types.Models;

namespace Engine.Audio.Models
{
	/// <summary>
	/// Represents which track a sound plays on, such as music, the world or a narrator. Projects declare their track types as
	/// shared instances and add a track for each one to the audio service.
	/// </summary>
	public sealed record AudioTrackType : NamedType;
}
