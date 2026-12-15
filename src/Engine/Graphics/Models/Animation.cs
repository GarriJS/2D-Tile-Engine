using Engine.DiskModels.Drawing;
using Engine.DiskModels.Drawing.Abstract;
using Engine.Graphics.Models.Contracts;
using Engine.Physics.Models.SubAreas;
using Engine.RunTime.Models;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using System.Linq;

namespace Engine.Graphics.Models
{
	/// <summary>
	/// Represents the animation.
	/// </summary>
	public class Animation : IAmAGraphic
	{
		/// <summary>
		/// Gets the random service.
		/// </summary>
		public required IRandomService RandomService { protected get; init; }

		/// <summary>
		/// Gets or sets the current frame index.
		/// </summary>
		public required int CurrentFrameIndex { get; set; }

		/// <summary>
		/// Gets or sets the current frame actual duration in milliseconds.
		/// </summary>
		public required int? CurrentFrameDuration { get; set; }

		/// <summary>
		/// Gets or sets the frame min duration in milliseconds.
		/// </summary>
		public required int? FrameMinDuration { get; set; }

		/// <summary>
		/// Gets or sets the frame max duration in milliseconds.
		/// </summary>
		public required int? FrameMaxDuration { get; set; }

		/// <summary>
		/// Gets or sets the current frame time in milliseconds.
		/// </summary>
		public required double ElapsedFrameDuration { get; set; }

		/// <inheritdoc />
		public SubArea Dimensions { get => this.CurrentFrame.Dimensions; }

		/// <summary>
		/// Gets the current frame.
		/// </summary>
		public IAmAImage CurrentFrame { get => this.Frames[this.CurrentFrameIndex]; }

		/// <summary>
		/// Gets or sets the frames.
		/// </summary>
		public required IAmAImage[] Frames { get; set; } = [];

		/// <inheritdoc />
		public void SetDrawDimensions(SubArea dimensions)
		{
			foreach (var frame in this.Frames ?? [])
				frame.SetDrawDimensions(dimensions);
		}

		/// <inheritdoc />
		public void Draw(GameTime gameTime, DrawContext drawContext, Vector2 coordinates, Color color, Vector2 offset = default)
		{
			this.UpdateFrame(gameTime);
			this.CurrentFrame.Draw(gameTime, drawContext, coordinates, color, offset);
		}

		/// <summary>
		/// Updates the updateable.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		protected virtual void UpdateFrame(GameTime gameTime)
		{
			if (this.ElapsedFrameDuration > this.CurrentFrameDuration)
			{
				if (this.CurrentFrameIndex < this.Frames.Length - 1)
					this.CurrentFrameIndex++;
				else
					this.CurrentFrameIndex = 0;

				if ((true == this.FrameMinDuration.HasValue) &&
					(true == this.FrameMaxDuration.HasValue))
				{
					this.CurrentFrameDuration = this.RandomService.GetRandomInt(this.FrameMinDuration.Value, this.FrameMaxDuration.Value);
				}

				this.ElapsedFrameDuration = 0;
			}
			else
				this.ElapsedFrameDuration += gameTime.ElapsedGameTime.TotalMilliseconds;
		}

		/// <inheritdoc />
		public virtual GraphicBaseModel ToModel()
		{
			var frameModels = this.GetFrameModels();
			var result = new AnimationModel
			{
				CurrentFrameIndex = this.CurrentFrameIndex,
				FrameDuration = this.CurrentFrameDuration,
				FrameMinDuration = this.FrameMinDuration,
				FrameMaxDuration = this.FrameMaxDuration,
				Frames = frameModels
			};

			return result;
		}

		/// <summary>
		/// Gets the serialization models of the frames.
		/// </summary>
		/// <returns>The frame models.</returns>
		protected ImageBaseModel[] GetFrameModels()
		{
			var result = this.Frames.Select(e => (ImageBaseModel)e.ToModel())
									.ToArray();

			return result;
		}
	}
}
