namespace Engine.RunTime.Services.Contracts
{
	/// <summary>
	/// Represents a service that draws the world through the camera, so its drawables move, zoom and turn with it.
	/// </summary>
	/// <remarks>
	/// It draws before <see cref="IRuntimeOverlaidDrawService"/>, which draws on the screen above it.
	/// </remarks>
	public interface IRuntimeWorldDrawService : IRuntimeDrawService
	{
	}
}
