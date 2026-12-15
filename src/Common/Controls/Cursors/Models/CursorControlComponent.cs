using Common.Controls.Cursors.Constants;
using Common.Controls.Cursors.Services.Contracts;
using Common.Controls.Models.Contracts;
using Common.Debugging.Services.Contracts;
using Common.UserInterface.Services.Contracts;
using Engine.Controls.Models;
using Engine.Core.State.Contracts;
using Engine.Debugging.Constants;
using Engine.Physics.Models;
using Engine.RunTime.Services.Contracts;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Linq;

namespace Common.Controls.Cursors.Models
{
	/// <summary>
	/// Represents a cursor control Block.
	/// </summary>
	/// <param name="cursorService">The cursor service.</param>
	/// <param name="uiService">The user interface service.</param>
	/// <param name="hoverStateService">The hover state service.</param>
	/// <param name="commonDebugService">The common debug service.</param>
	/// <param name="gameStateService">The game state service.</param>
	/// <param name="runtimeOverlaidDrawService">The runtime overlaid draw service.</param>
	public sealed class CursorControlComponent(ICursorService cursorService, IUiService uiService, IHoverStateService hoverStateService, ICommonDebugService commonDebugService, IGameStateService gameStateService, IRuntimeOverlaidDrawService runtimeOverlaidDrawService) : IAmACursorControlContextComponent
	{
		private readonly ICursorService _cursorService = cursorService;
		private readonly IUiService _uiService = uiService;
		private readonly IHoverStateService _hoverStateService = hoverStateService;
		private readonly ICommonDebugService _commonDebugService = commonDebugService;
		private readonly IGameStateService _gameStateService = gameStateService;
		private readonly IRuntimeOverlaidDrawService _runtimeOverlaidDrawService = runtimeOverlaidDrawService;

		/// <summary>
		/// Gets or sets a value indicating whether hover cursors are active.
		/// </summary>
		public bool HoverCursorActive { get; private set; } = false;

		/// <summary>
		/// Gets or sets the cursor position.
		/// </summary>
		public required Position CursorPosition { get; set; }

		/// <summary>
		/// Gets or sets the primary cursor.
		/// </summary>
		public Cursor PrimaryCursor { get; private set; }

		/// <summary>
		/// Gets or sets the primary hover cursor.
		/// </summary>
		public Cursor PrimaryHoverCursor { get; private set; }

		/// <summary>
		/// Gets or sets the secondary cursors.
		/// </summary>
		private readonly List<Cursor> _secondaryCursors = [];

		/// <summary>
		/// Gets or sets the secondary hover cursors.
		/// </summary>
		private readonly List<Cursor> _secondaryHoverCursors = [];

		/// <summary>
		/// Consumes the control state.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="controlState">The control state.</param>
		/// <param name="priorControlState">The prior control state.</param>
		public void ConsumeControlState(GameTime gameTime, ControlState controlState, ControlState priorControlState)
		{
			var hoverState = this._hoverStateService.GetCursorHoverState();
			this.ConsumeControlState(gameTime, controlState, priorControlState, hoverState);
		}

		/// <summary>
		/// Consumes the control state.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		/// <param name="controlState">The control state.</param>
		/// <param name="priorControlState">The prior control state.</param>
		/// <param name="hoverState">The hover state.</param>
		public void ConsumeControlState(GameTime gameTime, ControlState controlState, ControlState priorControlState, HoverState hoverState)
		{
			this._commonDebugService.ClearDebugUiBounds();

			if (controlState is null)
				return;

			this.CursorPosition.Coordinates = controlState.MousePosition;

			// The user interface shows the basic cursor.
			if ((true == hoverState.IsOverUi) &&
				(true == this._cursorService.Cursors.TryGetValue(CommonCursorNames.BasicCursorName, out var hoverCursor)))
			{
				this.SetHoverState();
				this.SetPrimaryHoverCursor(hoverCursor, clearSecondaryCursors: false);

				foreach (var secondaryCursor in this._secondaryHoverCursors)
					this.AddSecondaryHoverCursor(secondaryCursor, false);
			}
			else
			{
				this.ClearHoverState();
				this.SetPrimaryCursor(this.PrimaryCursor, clearSecondaryCursors: false);

				foreach (var secondaryCursor in this._secondaryCursors)
					this.AddSecondaryCursor(secondaryCursor, false);
			}

			this.UpdateActiveCursors(gameTime);
			this._gameStateService.CheckGameStateFlagValue(DebugConstants.DEBUG_FLAG_NAME, out var isDebugMode);

			// Last, as a click may change the cursors, the screen or the control context.
			this._uiService.Update(gameTime, controlState);

			if ((true == isDebugMode) &&
				(this._uiService.Pointer.Hovered is not null))
				this._commonDebugService.ShowDebugUiBounds(this._uiService.Pointer.Hovered);
		}

		/// <summary>
		/// Updates the active cursors.
		/// </summary>
		/// <param name="gameTime">The game time.</param>
		private void UpdateActiveCursors(GameTime gameTime)
		{
			if (false == this.HoverCursorActive)
			{
				this.PrimaryCursor.Update(gameTime);

				foreach (var cursor in this._secondaryCursors)
					cursor.Update(gameTime);
			}
			else
			{
				this.PrimaryHoverCursor.Update(gameTime);

				foreach (var hoverCursor in this._secondaryHoverCursors)
					hoverCursor.Update(gameTime);
			}
		}

		/// <summary>
		/// Sets the primary cursor.
		/// </summary>
		/// <param name="cursor">The cursor</param>
		/// <param name="maintainHoverState">A value indicating whether to maintain the hover state.</param>
		/// <param name="clearSecondaryCursors">A value indicating whether to clear the secondary cursors.</param>
		public void SetPrimaryCursor(Cursor cursor, bool maintainHoverState = false, bool clearSecondaryCursors = true)
		{
			if (true == clearSecondaryCursors)
			{
				foreach (var secondaryCursor in this._secondaryCursors)
					this._runtimeOverlaidDrawService.RemoveDrawable(secondaryCursor);

				this._secondaryCursors.Clear();
			}

			if ((true == this.HoverCursorActive) &&
				(true == maintainHoverState))
			{
				this.PrimaryCursor = cursor;

				return;
			}

			this.HoverCursorActive = false;

			if (this.PrimaryCursor is not null)
				this._runtimeOverlaidDrawService.RemoveDrawable(this.PrimaryCursor);

			this.PrimaryCursor = cursor;
			this._runtimeOverlaidDrawService.AddDrawable(this.PrimaryCursor);
		}

		/// <summary>
		/// Adds the secondary cursors.
		/// </summary>
		/// <param name="cursor">The cursor.</param>
		/// <param name="disableExisting">A value indicating whether to disable existing secondary cursors.</param>
		public void AddSecondaryCursor(Cursor cursor, bool disableExisting)
		{
			if (this.PrimaryCursor == cursor)
				return;

			if (true == this._secondaryCursors.Contains(cursor))
			{
				if (false == this.HoverCursorActive)
					this._runtimeOverlaidDrawService.AddDrawable(cursor);

				return;
			}

			if (true == disableExisting)
			{
				foreach (var secondaryCursor in this._secondaryCursors)
					this._runtimeOverlaidDrawService.RemoveDrawable(secondaryCursor);

				this._secondaryCursors.Clear();
			}

			this._secondaryCursors.Add(cursor);

			if (false == this.HoverCursorActive)
				this._runtimeOverlaidDrawService.AddDrawable(cursor);
		}

		/// <summary>
		/// Sets the primary hover cursor.
		/// </summary>
		/// <param name="cursor">The cursor.</param>
		/// <param name="maintainHoverState">A value indicating whether to maintain the hover state.</param>
		/// <param name="clearSecondaryCursors">A value indicating whether to clear the secondary cursors.</param>
		public void SetPrimaryHoverCursor(Cursor cursor, bool maintainHoverState = false, bool clearSecondaryCursors = true)
		{
			if (true == clearSecondaryCursors)
			{
				foreach (var secondaryCursor in this._secondaryHoverCursors)
					this._runtimeOverlaidDrawService.RemoveDrawable(secondaryCursor);

				this._secondaryHoverCursors.Clear();
			}

			if ((false == this.HoverCursorActive) &&
				(true == maintainHoverState))
			{
				this.PrimaryHoverCursor = cursor;

				return;
			}

			this.HoverCursorActive = true;

			if (this.PrimaryHoverCursor is not null)
				this._runtimeOverlaidDrawService.RemoveDrawable(this.PrimaryHoverCursor);

			this.PrimaryHoverCursor = cursor;
			this._runtimeOverlaidDrawService.AddDrawable(this.PrimaryHoverCursor);
		}

		/// <summary>
		/// Adds the secondary cursors.
		/// </summary>
		/// <param name="cursor">The cursor.</param>
		/// <param name="disableExisting">A value indicating whether to disable existing secondary hover cursors.</param>
		public void AddSecondaryHoverCursor(Cursor cursor, bool disableExisting)
		{
			if (this.PrimaryHoverCursor == cursor)
				return;

			if (true == this._secondaryHoverCursors.Contains(cursor))
			{
				if (true == this.HoverCursorActive)
					this._runtimeOverlaidDrawService.AddDrawable(cursor);

				return;
			}

			if (true == disableExisting)
			{
				foreach (var secondaryCursor in this._secondaryHoverCursors)
					this._runtimeOverlaidDrawService.RemoveDrawable(secondaryCursor);

				this._secondaryHoverCursors.Clear();
			}

			this._secondaryHoverCursors.Add(cursor);

			if (true == this.HoverCursorActive)
				this._runtimeOverlaidDrawService.AddDrawable(cursor);
		}

		/// <summary>
		/// Removes all secondary cursors and secondary hover cursors.
		/// </summary>
		public void ClearSecondaryCursors()
		{
			foreach (var secondaryCursor in this._secondaryCursors.Concat(this._secondaryHoverCursors))
				this._runtimeOverlaidDrawService.RemoveDrawable(secondaryCursor);

			this._secondaryCursors.Clear();
			this._secondaryHoverCursors.Clear();
		}

		/// <summary>
		/// Clears the hover state.
		/// </summary>
		private void ClearHoverState()
		{
			if (false == this.HoverCursorActive)
				return;

			this.HoverCursorActive = false;

			if (this.PrimaryHoverCursor is not null)
				this._runtimeOverlaidDrawService.RemoveDrawable(this.PrimaryHoverCursor);

			foreach (var secondaryCursor in this._secondaryHoverCursors)
				this._runtimeOverlaidDrawService.RemoveDrawable(secondaryCursor);
		}

		/// <summary>
		/// Sets the hover state.
		/// </summary>
		private void SetHoverState()
		{
			if (true == this.HoverCursorActive)
				return;

			this.HoverCursorActive = true;

			if (this.PrimaryCursor is not null)
				this._runtimeOverlaidDrawService.RemoveDrawable(this.PrimaryCursor);

			foreach (var secondaryCursor in this._secondaryCursors)
				this._runtimeOverlaidDrawService.RemoveDrawable(secondaryCursor);
		}
	}
}
