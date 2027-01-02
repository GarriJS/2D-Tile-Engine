namespace Engine.Screens.Enums
{
	/// <summary>
	/// Represents how the game resolution is scaled up to fill the window.
	/// </summary>
	public enum ResolutionScaling
	{
		/// <summary>
		/// By a whole number, 1x, 2x, 3x and so on, so every game pixel is the same size on screen, with bars filling the rest.
		/// A window smaller than the game falls back to <see cref="Fit"/>, as a whole number below 1 would crop the game.
		/// </summary>
		WholeNumber = 0,

		/// <summary>
		/// As large as the window allows while keeping the game's shape, so the bars are as thin as they can be. Some game
		/// pixels are drawn a screen pixel wider or taller than others.
		/// </summary>
		Fit = 1,
	}
}
