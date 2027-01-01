using Engine.Core.Types.Models;

namespace Engine.Audio.Models
{
	/// <summary>
	/// Represents what happened that a cued sound has a sound for, such as "jump" or "hurt". Projects declare their cues as
	/// shared instances and pass one when they play a cued sound.
	/// </summary>
	public sealed record SoundCueType : NamedType;
}
