using Microsoft.Xna.Framework.Graphics;

namespace Engine.Core.Assets.Models.BuiltIn
{
	/// <summary>
	/// Represents a shader asset.
	/// </summary>
	public sealed class ShaderAsset : AssetType
	{
		/// <summary>
		/// Gets or sets the shader.
		/// </summary>
		public required Effect Shader { get; set; }
	}
}
