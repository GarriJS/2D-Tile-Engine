using Engine.Controls.Models;
using Engine.Controls.Typing.Models;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Controls.Typing
{
	/// <summary>
	/// Provides the shared rules for typing with the keyboard: when a held key repeats, which characters count as text, and
	/// which typed characters a font can draw.
	/// </summary>
	public static class KeyboardHelper
	{
		/// <summary>
		/// Gets how long a key must be held, in milliseconds, before it starts repeating.
		/// </summary>
		public static int LONG_PRESS_TIME { get; } = 500;

		/// <summary>
		/// Gets the time between repeats of a held key, in milliseconds, once it has been held past <see cref="LONG_PRESS_TIME"/>.
		/// </summary>
		public static int REPEAT_INTERVAL { get; } = 40;

		/// <summary>
		/// Gets the shift keys, which extend a highlight while held.
		/// </summary>
		public static IReadOnlyList<Keys> SHIFT_KEYS { get; } = [Keys.LeftShift, Keys.RightShift];

		/// <summary>
		/// Gets the keys that start a new line.
		/// </summary>
		public static IReadOnlyList<Keys> NEW_LINE_KEYS { get; } = [Keys.Enter];

		/// <summary>
		/// Formats the text for drawing by replacing each tab with four spaces, so a tab takes up space when drawn.
		/// </summary>
		/// <param name="text">The text.</param>
		/// <returns>The formatted text.</returns>
		public static string FormatForDrawString(string text)
		{
			var result = text.Replace("\t", "    ");

			return result;
		}

		/// <summary>
		/// Gets the start and end of the highlighted text, in reading order.
		/// </summary>
		/// <param name="cursorPosition">The text cursor's position.</param>
		/// <param name="textAnchor">Where the highlight was started, or null when nothing is highlighted.</param>
		/// <returns>The earlier and the later of the two positions, or the cursor position twice when there is no anchor.</returns>
		public static (TextPosition start, TextPosition end) GetAnchors(TextPosition cursorPosition, TextPosition? textAnchor)
		{
			if (textAnchor is null)
			{
				var unanchoredResult = (cursorPosition, cursorPosition);

				return unanchoredResult;
			}

			var anchor = textAnchor.Value;
			var anchorIsFirst = (anchor.Line < cursorPosition.Line) ||
								((anchor.Line == cursorPosition.Line) &&
								 (anchor.Index <= cursorPosition.Index));
			var result = (true == anchorIsFirst) ? (anchor, cursorPosition) : (cursorPosition, anchor);

			return result;
		}

		/// <summary>
		/// Determines if any of the keys are active.
		/// </summary>
		/// <param name="keys">The keys.</param>
		/// <param name="freshKeys">The fresh keys.</param>
		/// <param name="pressedKeys">The pressed keys.</param>
		/// <param name="ignoreTime">A value indicating whether to ignore the time the key has been pressed.</param>
		/// <returns>A value indicating whether any of the keys are active.</returns>
		public static bool AnyKeyIsActive(IReadOnlyList<Keys> keys, IReadOnlyList<Keys> freshKeys, IReadOnlyList<ElapsedTimeExtender<Keys>> pressedKeys, bool ignoreTime = false)
		{
			// Indexed rather than foreach, which would allocate an enumerator through the interface on every check.
			for (var i = 0; i < keys.Count; i++)
				if (true == KeyIsActive(keys[i], freshKeys, pressedKeys, ignoreTime))
					return true;

			return false;
		}

		/// <summary>
		/// Determines if the key acts this frame: when it was pressed this frame, or, once held past
		/// <see cref="LONG_PRESS_TIME"/>, on each frame a repeat falls due, every <see cref="REPEAT_INTERVAL"/>.
		/// </summary>
		/// <remarks>
		/// Repeats follow the time the key has been held rather than the frame count, so they come at the same rate at any frame
		/// rate, and a frame long enough for several repeats acts once.
		/// </remarks>
		/// <param name="key">The key.</param>
		/// <param name="freshKeys">The fresh keys.</param>
		/// <param name="pressedKeys">The pressed keys.</param>
		/// <param name="ignoreTime">A value indicating whether the key acts on every frame it is held, as a modifier such as shift does.</param>
		/// <returns>A value indicating whether the key is active.</returns>
		public static bool KeyIsActive(Keys key, IReadOnlyList<Keys> freshKeys, IReadOnlyList<ElapsedTimeExtender<Keys>> pressedKeys, bool ignoreTime = false)
		{
			if (freshKeys is not null)
				for (var i = 0; i < freshKeys.Count; i++)
					if (freshKeys[i] == key)
						return true;

			if (pressedKeys is null)
				return false;

			// Indexed rather than foreach, which would allocate an enumerator through the interface on every check.
			for (var i = 0; i < pressedKeys.Count; i++)
			{
				var pressedKey = pressedKeys[i];

				if (pressedKey.Subject != key)
					continue;

				var result = (true == ignoreTime) ||
							 (true == RepeatsThisFrame(pressedKey));

				return result;
			}

			return false;
		}

		/// <summary>
		/// Determines if a repeat of the held key fell due since the frame before.
		/// </summary>
		/// <param name="pressedKey">The held key.</param>
		/// <returns>A value indicating whether the key repeats this frame.</returns>
		private static bool RepeatsThisFrame(ElapsedTimeExtender<Keys> pressedKey)
		{
			var repeatCount = GetRepeatCount(pressedKey.ElapsedTime);
			var priorRepeatCount = GetRepeatCount(pressedKey.PriorElapsedTime);
			var result = repeatCount > priorRepeatCount;

			return result;
		}

		/// <summary>
		/// Gets how many times a key held for the time has repeated.
		/// </summary>
		/// <param name="heldTime">How long the key has been held, in milliseconds.</param>
		/// <returns>The number of repeats.</returns>
		private static double GetRepeatCount(double heldTime)
		{
			if (heldTime <= LONG_PRESS_TIME)
				return 0;

			var result = 1 + Math.Floor((heldTime - LONG_PRESS_TIME) / REPEAT_INTERVAL);

			return result;
		}

		/// <summary>
		/// Determines whether the character the window reported is text to type.
		/// </summary>
		/// <remarks>
		/// The window reports keys such as backspace, enter and escape as characters too. Those are read from the key state, so
		/// only a tab, which is typed as spaces, is kept of the control characters.
		/// </remarks>
		/// <param name="character">The character.</param>
		/// <returns>A value indicating whether the character is text.</returns>
		public static bool IsTextCharacter(char character)
		{
			var result = (false == char.IsControl(character)) ||
						 ('\t' == character);

			return result;
		}

		/// <summary>
		/// Gets the part of the typed text the font can draw.
		/// </summary>
		/// <remarks>
		/// The operating system delivers any character the keyboard layout produces, but a font draws only the characters it was
		/// built with and throws on the others, so the rest is dropped.
		/// </remarks>
		/// <param name="typedText">The text typed this frame.</param>
		/// <param name="font">The font the text will be drawn with, or null when it is not known, which keeps all the text.</param>
		/// <returns>The characters of the text the font has.</returns>
		public static string GetSupportedText(string typedText, SpriteFont? font)
		{
			if ((true == string.IsNullOrEmpty(typedText)) ||
				(font is null))
				return typedText;

			StringBuilder? supportedText = null;

			for (var i = 0; i < typedText.Length; i++)
			{
				var character = typedText[i];

				if (false == font.Characters.Contains(character))
				{
					// Copies what was kept so far, and leaves out this character.
					supportedText ??= new StringBuilder(typedText, 0, i, typedText.Length);

					continue;
				}

				_ = supportedText?.Append(character);
			}

			var result = supportedText?.ToString() ?? typedText;

			return result;
		}
	}
}
