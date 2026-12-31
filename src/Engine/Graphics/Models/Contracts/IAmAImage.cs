using Microsoft.Xna.Framework.Graphics;

namespace Engine.Graphics.Models.Contracts
{
	/// <summary>
	/// Represents an image drawn from a texture.
	/// </summary>
	public interface IAmAImage : IAmAGraphic
	{
		/// <summary>
		/// Gets the name the texture is registered under, which is what the image saves.
		/// </summary>
		public string TextureName { get; }

		/// <summary>
		/// Gets the texture, checked out with the image as its holder, so it stays loaded while the image is alive.
		/// </summary>
		public Texture2D Texture { get; }

	}
}
