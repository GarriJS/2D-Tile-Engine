using Engine.DiskModels.Drawing.Abstract;
using Engine.DiskModels.Physics;
using Engine.Physics.Models.SubAreas;
using System.Linq;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Drawing
{
	public class AnimationModel :  GraphicBaseModel
	{
		[JsonPropertyName("currentFrameIndex")]
		public int CurrentFrameIndex { get; set; }

		[JsonPropertyName("frameDuration")]
		public int? FrameDuration { get; set; }

		[JsonPropertyName("frameMinDuration")]
		public int? FrameMinDuration { get; set; }

		[JsonPropertyName("frameMaxDuration")]
		public int? FrameMaxDuration { get; set; }

		[JsonPropertyName("frames")]
		public ImageBaseModel[] Frames { get; set; }

		public override SubArea GetDimensions()
		{
			var dimensions = this.Frames.FirstOrDefault()?.GetDimensions();

			return dimensions;
		}

		public override void SetDrawDimensions(SubAreaModel dimensions)
		{
			foreach (var frame in this.Frames ?? [])
			{
				var frameDimensions = new SubAreaModel
				{
					Width = dimensions.Width,
					Height = dimensions.Height,
				};

				frame.SetDrawDimensions(frameDimensions);	
			}
		}

		public override bool Equals(object obj)
		{ 
			var result = base.Equals(obj);

			return result;
		}
	}
}
