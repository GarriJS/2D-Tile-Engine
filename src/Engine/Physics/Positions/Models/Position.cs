using Engine.Core.Files.Models.Contract;
using Engine.DiskModels.Physics;
using Engine.Monogame;
using Microsoft.Xna.Framework;

namespace Engine.Physics.Positions.Models
{
	/// <summary>
	/// Represents a position.
	/// </summary>
	public sealed class Position : ICanBeSerialized<PositionModel>
	{
		/// <summary>
		/// Gets or sets the coordinates.
		/// </summary>
		public required Vector2 Coordinates { get; set; }

		/// <summary>
		/// Gets the pixel the position is in, rounding each coordinate down.
		/// </summary>
		public Point Point { get => this.Coordinates.ToPixelPoint(); }

		/// <summary>
		/// Gets or sets the X coordinate.
		/// </summary>
		public float X
		{
			get => this.Coordinates.X;
			set => this.Coordinates = new Vector2(value, this.Coordinates.Y);
		}

		/// <summary>
		/// Gets or sets the Y coordinate.
		/// </summary>
		public float Y
		{
			get => this.Coordinates.Y;
			set => this.Coordinates = new Vector2(this.Coordinates.X, value);
		}

		/// <inheritdoc />
		public PositionModel ToModel()
		{
			var result = new PositionModel
			{
				X = this.X,
				Y = this.Y,
			};

			return result;
		}
	}
}

