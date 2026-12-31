using Engine.DiskModels.Drawing.Abstract;
using Engine.DiskModels.Physics;
using Engine.Physics.Areas.Models.SubAreas;
using System;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Drawing
{
	public sealed class CompositeImageModel : ImageBaseModel
	{
		[JsonPropertyName("textureRegions")]
		public TextureRegionModel[][]? TextureRegions { get; set; }

		public override SubArea GetDimensions()
		{
			if ((this.TextureRegions is null) ||
				(0 == this.TextureRegions.Length))
			{
				var emptyArea = new SubArea
				{
					Width = 0,
					Height = 0
				};

				return emptyArea;
			}

			float largestWidth = 0;
			float largestHeight = 0;

			foreach (var row in this.TextureRegions)
			{
				if ((row is null) ||
					(0 == row.Length))
					continue;

				float rowWidth = 0;
				float rowHeight = 0;

				foreach (var textureRegion in row)
				{
					if (textureRegion is null)
						continue;

					var regionDimensions = textureRegion.GetDimensions();
					rowWidth += regionDimensions.Width;

					if (rowHeight < regionDimensions.Height)
						rowHeight = regionDimensions.Height;
				}

				if (largestWidth < rowWidth)
					largestWidth = rowWidth;

				if (largestHeight < rowHeight)
					largestHeight = rowHeight;
			}

			var result = new SubArea
			{
				Width = largestWidth,
				Height = largestHeight
			};

			return result;
		}

		public override void SetDrawDimensions(SubAreaModel dimensions)
		{
			if ((this.TextureRegions is null) ||
				(0 == this.TextureRegions.Length) ||
				(this.TextureRegions[0] is null) ||
				(0 == this.TextureRegions[0].Length))
				return;

			var topLeftDimensions = this.TextureRegions[0][0].GetDimensions();
			var topRightDimensions = this.TextureRegions[0][^1].GetDimensions();
			var bottomLeftDimensions = this.TextureRegions[^1][0].GetDimensions();
			var topCornersWidth = topLeftDimensions.Width + topRightDimensions.Width;
			var leftCornersHeight = topLeftDimensions.Height + bottomLeftDimensions.Height;
			var middleSetWidth = dimensions.Width - topCornersWidth;
			var middleSetHeight = dimensions.Height - leftCornersHeight;

			if (0 >= middleSetWidth)
				middleSetWidth = 0;

			if (0 >= middleSetHeight)
				middleSetHeight = 0;

			var middleWidth = middleSetWidth / Math.Max(1, this.TextureRegions[0].Length - 2);
			var middleHeight = middleSetHeight / Math.Max(1, this.TextureRegions.Length - 2);

			for (var i = 0; i < this.TextureRegions.Length; i++)
			{
				if ((this.TextureRegions[i] is null) ||
					(3 > this.TextureRegions[i].Length))
					continue;

				for (var j = 1; j < this.TextureRegions[i].Length - 1; j++)
				{
					var textureRegion = this.TextureRegions[i][j];

					if (textureRegion is null)
						continue;

					if (textureRegion.DisplayArea is null)
						textureRegion.DisplayArea = new SubAreaModel
						{
							Width = middleWidth,
							Height = textureRegion.TextureBox.Height
						};
					else
						textureRegion.DisplayArea.Width = middleWidth;
				}
			}

			for (var i = 1; i < this.TextureRegions.Length - 1; i++)
			{
				if (this.TextureRegions[i] is null)
					continue;

				for (var j = 0; j < this.TextureRegions[i].Length; j++)
				{
					var textureRegion = this.TextureRegions[i][j];

					if (textureRegion is null)
						continue;

					if (textureRegion.DisplayArea is null)
						textureRegion.DisplayArea = new SubAreaModel
						{
							Width = textureRegion.TextureBox.Width,
							Height = middleHeight
						};
					else
						textureRegion.DisplayArea.Height = middleHeight;
				}
			}
		}
	}
}
