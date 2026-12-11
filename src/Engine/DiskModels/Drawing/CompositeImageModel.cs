using Engine.DiskModels.Drawing.Abstract;
using Engine.DiskModels.Physics;
using Engine.Physics.Models.SubAreas;
using System;
using System.Text.Json.Serialization;

namespace Engine.DiskModels.Drawing
{
	public sealed class CompositeImageModel : ImageBaseModel
	{
		[JsonPropertyName("textureRegions")]
		public TextureRegionModel[][] TextureRegions { get; set; }

		public override SubArea GetDimensions()
		{
			if ((this.TextureRegions is null) || 
				(0 == this.TextureRegions.Length))
			{
				return new SubArea 
				{ 
					Width = 0,
					Height = 0 
				};
			}

			float largestWidth = 0;
			float largestHeight = 0;

			foreach (var row in this.TextureRegions)
			{
				if ((row == null) || 
					(row.Length == 0))
				{
					continue;
				}

				float rowWidth = 0;
				float rowHeight = 0;

				foreach (var col in row)
				{
					if (col == null)
					{
						continue;
					}

					var colDim = col.GetDimensions();
					rowWidth += colDim.Width;

					if (rowHeight < colDim.Height)
					{ 
						rowHeight = colDim.Height;
					}
				}

				if (largestWidth < rowWidth)
				{
					largestWidth = rowWidth;
				}

				if (largestHeight < rowHeight)
				{
					largestHeight = rowHeight;
				}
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
			{
				return;
			}

			var topCornersWidth = this.TextureRegions[0][0].GetDimensions().Width + this.TextureRegions[0][this.TextureRegions[0].Length - 1].GetDimensions().Width;
			var leftCornersHeight = this.TextureRegions[0][0].GetDimensions().Height + this.TextureRegions[this.TextureRegions.Length - 1][0].GetDimensions().Height;
			var middleSetWidth = dimensions.Width - topCornersWidth;
			var middleSetHeight = dimensions.Height - leftCornersHeight;

			if (0 >= middleSetWidth)
			{
				middleSetWidth = 0;
			}
			
			if (0 >= middleSetHeight)
			{
				middleSetHeight = 0;
			}

			var middleWidth = middleSetWidth / Math.Max(1, this.TextureRegions[0].Length - 2);
			var middleHeight = middleSetHeight / Math.Max(1, this.TextureRegions.Length - 2);

			for (int i = 0; i < this.TextureRegions.Length; i++)
			{
				if ((this.TextureRegions[i] is null) ||
					(3 > this.TextureRegions[i].Length))
				{
					continue;
				}

				for (int j = 1; j < this.TextureRegions[i].Length - 1; j++)
				{
					if (this.TextureRegions[i][j] is null)
					{ 
						continue;
					}
					else if (this.TextureRegions[i][j].DisplayArea is null)
					{
						this.TextureRegions[i][j].DisplayArea = new SubAreaModel
						{ 
							Width = middleWidth,
							Height = this.TextureRegions[i][j].TextureBox.Height
						};
					}
					else
					{
						this.TextureRegions[i][j].DisplayArea.Width = middleWidth;
					}
				}
			}

			for (int i = 1; i < this.TextureRegions.Length - 1; i++)
			{
				if (this.TextureRegions[i] is null)
				{
					continue;
				}

				for (int j = 0; j < this.TextureRegions[i].Length; j++)
				{
					if (this.TextureRegions[i][j] is null)
					{
						continue;
					}
					else if (this.TextureRegions[i][j].DisplayArea is null)
					{
						this.TextureRegions[i][j].DisplayArea = new SubAreaModel
						{
							Width = this.TextureRegions[i][j].TextureBox.Width,
							Height = middleHeight
						};
					}
					else
					{
						this.TextureRegions[i][j].DisplayArea.Height = middleHeight;
					}
				}
			}
		}

		public override bool Equals(object obj)
		{
			var result = base.Equals(obj);

			return result;
		}
	}
}
