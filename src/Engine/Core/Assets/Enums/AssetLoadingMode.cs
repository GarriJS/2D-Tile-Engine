namespace Engine.Core.Assets.Enums
{
	/// <summary>
	/// Represents where background asset loads run.
	/// </summary>
	public enum AssetLoadingMode
	{
		/// <summary>
		/// On the main thread, a slice of each frame at a time. Works on every platform, but one large asset still takes the
		/// whole frame it loads in, as a single asset can't be split.
		/// </summary>
		MainThread = 0,

		/// <summary>
		/// On one worker thread, so the main thread keeps drawing. Graphics content is still handed to the graphics device on
		/// the main thread, which MonoGame does between frames.
		/// </summary>
		WorkerThread = 1,
	}
}
