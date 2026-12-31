using Common.DiskModels.Tiling;
using Common.Tiling.Constants;
using Engine.Graphics.Models.Contracts;
using Engine.Physics.Areas.Models.SubAreas;
using Engine.RunTime.Models;
using Engine.RunTime.Models.Contracts;
using Microsoft.Xna.Framework;

namespace Common.Tiling.Models
{
	/// <summary>
	/// Represents one cell of a tile map layer: its row and column and the graphic drawn there. Its layer places and draws it.
	/// </summary>
	public sealed class Tile : IAmSubDrawable
	{
		/// <summary>
		/// Gets or sets the row.
		/// </summary>
		public required int Row { get; set; }

		/// <summary>
		/// Gets or sets the column.
		/// </summary>
		public required int Column { get; set; }

		/// <summary>
		/// Gets or sets the area.
		/// </summary>
		public required SubArea Area { get; set; }

		/// <summary>
		/// Gets or sets the graphic.
		/// </summary>
		public required IAmAGraphic Graphic { get; set; }

		/// <inheritdoc />
		public void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			var tileOffset = offset + new Vector2
			{
				X = this.Column * TileConstants.TILE_SIZE,
				Y = this.Row * TileConstants.TILE_SIZE
			};
			this.Graphic?.Draw(gameTime, drawContext, coordinates, color, tileOffset);
		}

		/// <summary>
		/// Converts the object to a serialization model.
		/// </summary>
		/// <returns>The serialization model.</returns>
		public TileModel ToModel()
		{
			var graphicModel = this.Graphic.ToModel();
			var result = new TileModel
			{
				Row = this.Row,
				Column = this.Column,
				Graphic = graphicModel,
			};

			return result;
		}
	}
}
