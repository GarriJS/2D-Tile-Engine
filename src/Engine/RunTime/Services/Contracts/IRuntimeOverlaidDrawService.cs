namespace Engine.RunTime.Services.Contracts
{
	/// <summary>
	/// Represents a service that draws on the screen, above the world, without the camera, so its drawables stay where they are
	/// on the screen whatever the camera does.
	/// </summary>
	/// <remarks>
	/// It draws after <see cref="IRuntimeWorldDrawService"/>, which draws the world through the camera.
	/// </remarks>
	public interface IRuntimeOverlaidDrawService : IRuntimeDrawService
	{
	}
}
