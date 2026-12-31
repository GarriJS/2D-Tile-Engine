using Common.Controls.Cursors.Models;
using Common.DiskModels.Controls;
using Engine.Core.Contracts;
using System.Collections.Generic;

namespace Common.Controls.Cursors.Services.Contracts
{
	/// <summary>
	/// Builds cursors from their models and keeps the named ones. Every cursor shares the mouse position held by the cursor
	/// control component, so all cursors move together.
	/// </summary>
	public interface ICursorService : ILoadContent
	{
		/// <summary>
		/// Gets or sets the cursor control component, which moves the cursors and decides which ones show.
		/// </summary>
		public CursorControlComponent CursorControlComponent { get; set; }

		/// <summary>
		/// Gets the cursors.
		/// </summary>
		public IReadOnlyDictionary<string, Cursor> Cursors { get; }

		/// <summary>
		/// Gets the cursor from the model.
		/// </summary>
		/// <param name="cursorModel">The cursor model.</param>
		/// <param name="addCursor">A value indicating whether to add the cursors.</param>
		/// <param name="drawLayerOffset">The draw layer offset.</param>
		/// <returns>The cursor.</returns>
		public Cursor GetCursorFromModel(CursorModel cursorModel, bool addCursor = false, byte drawLayerOffset = 0);
	}
}
