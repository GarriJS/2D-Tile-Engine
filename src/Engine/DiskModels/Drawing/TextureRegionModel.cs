using Engine.DiskModels.Physics;
using Engine.Graphics.Enums;
using Microsoft.Xna.Framework;
using System;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Drawing
{
	public sealed class TextureRegionModel : BaseDiskModel
	{
		[JsonPropertyName("textureRegionType")]
		public TextureRegionType TextureRegionType { get; set; }

		[JsonPropertyName("textureBox")]
		public Rectangle TextureBox { get; set; }

		[JsonPropertyName("displayArea")]
		public SubAreaModel? DisplayArea { get; set; }

		public override bool Equals(object? obj)
		{
			if (obj is not TextureRegionModel textureRegionModel)
				return false;

			if ((this.TextureRegionType != textureRegionModel.TextureRegionType) ||
				(this.TextureBox != textureRegionModel.TextureBox))
				return false;

			if (((this.DisplayArea is not null) &&
				 (textureRegionModel.DisplayArea is null)) ||
				((this.DisplayArea is null) &&
				 (textureRegionModel.DisplayArea is not null)))
				return false;

			if ((this.DisplayArea is not null) &&
				(textureRegionModel.DisplayArea is not null) &&
				(false == this.DisplayArea.Equals(textureRegionModel.DisplayArea)))
				return false;

			return true;
		}

		public override int GetHashCode()
		{
			// DisplayArea is left out because it is a mutable object that can be resized after the model is created.
			var result = HashCode.Combine(this.TextureRegionType, this.TextureBox);

			return result;
		}
	}
}
