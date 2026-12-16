using Engine.Controls.Typing.Models;
using Engine.Physics.Models;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.Controls.Typing
{
	/// <summary>
	/// Provides methods for typing with the keyboard.
	/// </summary>
	public static class KeyboardHelper
	{
		/// <summary>
		/// How long a key must be held, in milliseconds, before it starts repeating.
		/// </summary>
		public static readonly int LongPressTime = 500;

		/// <summary>
		/// The time between repeats of a held key, in milliseconds, once it has been held past <see cref="LongPressTime"/>.
		/// </summary>
		public static readonly int RepeatInterval = 40;

		/// <summary>
		/// The shift keys.
		/// </summary>
		public static readonly Keys[] ShiftKeys = [Keys.LeftShift, Keys.RightShift];

		/// <summary>
		/// The new line keys.
		/// </summary>
		public static readonly Keys[] NewLineKeys = [Keys.Enter];

		/// <summary>
		/// Formats the string for drawing.
		/// </summary>
		/// <param name="text">The text.</param>
		/// <returns>The formatted text.</returns>
		public static string FormatForDrawString(string text)
		{
			var result = text.Replace("\t", "    ");

			return result;
		}

		/// <summary>
		/// Gets the text anchors.
		/// </summary>
		/// <param name="a">The text position.</param>
		/// <param name="b">The nullable text position.</param>
		/// <returns>The text anchors.</returns>
		public static (TextPosition start, TextPosition end) GetAnchors(TextPosition a, TextPosition? b)
		{
			if (b is null)
				return (a, a);

			var anchor = b.Value;

			return (anchor.Line < a.Line ||
				   (anchor.Line == a.Line && anchor.Index <= a.Index))
				? (anchor, a)
				: (a, anchor);
		}

		/// <summary>
		/// Determines if any of the keys are active.
		/// </summary>
		/// <param name="keys">The keys.</param>
		/// <param name="freshKeys">The fresh keys.</param>
		/// <param name="pressedKeys">The pressed keys.</param>
		/// <param name="ignoreTime">A value indicating whether to ignore the time the key has been pressed.</param>
		/// <returns>A value indicating whether any of the keys are active.</returns>
		public static bool AnyKeyIsActive(Keys[] keys, List<Keys> freshKeys, List<ElapsedTimeExtender<Keys>> pressedKeys, bool ignoreTime = false)
		{
			foreach (var key in keys)
				if (true == KeyIsActive(key, freshKeys, pressedKeys, ignoreTime))
					return true;

			return false;
		}

		/// <summary>
		/// Determines if the key acts this frame: when it was pressed this frame, or, once held past
		/// <see cref="LongPressTime"/>, on each frame a repeat falls due, every <see cref="RepeatInterval"/>.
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
		public static bool KeyIsActive(Keys key, List<Keys> freshKeys, List<ElapsedTimeExtender<Keys>> pressedKeys, bool ignoreTime = false)
		{
			if (true == freshKeys?.Contains(key))
				return true;

			if (pressedKeys is null)
				return false;

			foreach (var pressedKey in pressedKeys)
			{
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
			if (heldTime <= LongPressTime)
				return 0;

			var result = 1 + Math.Floor((heldTime - LongPressTime) / RepeatInterval);

			return result;
		}

		/// <summary>
		/// Gets the text typed this frame by the held keys.
		/// </summary>
		/// <param name="freshKeys">The fresh keys.</param>
		/// <param name="pressedKeys">The pressed keys.</param>
		/// <returns>The text, with tabs expanded, or an empty string when nothing was typed.</returns>
		public static string GetTextFromKeys(List<Keys> freshKeys, List<ElapsedTimeExtender<Keys>> pressedKeys)
		{
			var isShiftPressed = IsShiftPressed(pressedKeys);
			StringBuilder? text = null;

			// Most frames type nothing, so the builder is only made for a frame that types.
			foreach (var pressedKey in pressedKeys)
			{
				if (false == KeyIsActive(pressedKey.Subject, freshKeys, pressedKeys))
					continue;

				var keyChar = ToChar(pressedKey.Subject, isShiftPressed);

				if (false == keyChar.HasValue)
					continue;

				text ??= new StringBuilder();
				_ = text.Append(keyChar.Value);
			}

			if (text is null)
				return string.Empty;

			var rawResult = text.ToString();
			var result = FormatForDrawString(rawResult);

			return result;
		}

		/// <summary>
		/// Gets the keys as a string.
		/// </summary>
		/// <param name="keys">The keys.</param>
		/// <param name="isShiftPressed">A value indicating whether the shift key is pressed.</param>
		/// <returns>The matching string for the keys.</returns>
		public static string ToString(IList<Keys> keys, bool isShiftPressed)
		{
			var text = new StringBuilder();

			foreach (var key in keys)
			{
				var keyChar = ToChar(key, isShiftPressed);

				if (false == keyChar.HasValue)
					continue;

				text.Append(keyChar.Value);
			}

			var result = text.ToString();

			return result;
		}

		/// <summary>
		/// Determines whether any shift key is being pressed.
		/// </summary>
		/// <param name="pressedKeys">The pressed keys.</param>
		/// <returns>A value indicating whether a shift key is pressed.</returns>
		public static bool IsShiftPressed(IList<ElapsedTimeExtender<Keys>> pressedKeys)
		{
			foreach (var pressedKey in pressedKeys)
				if ((Keys.LeftShift == pressedKey.Subject) ||
					(Keys.RightShift == pressedKey.Subject))
					return true;

			return false;
		}

		/// <summary>
		/// Gets the matching char for the key.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <param name="isShiftPressed">A value indicating whether the shift key is pressed.</param>
		/// <returns>The matching char for the key.</returns>
		public static char? ToChar(Keys key, bool isShiftPressed)
		{
			if (key == Keys.A)
				return isShiftPressed ? 'A' : 'a';
			if (key == Keys.B)
				return isShiftPressed ? 'B' : 'b';
			if (key == Keys.C)
				return isShiftPressed ? 'C' : 'c';
			if (key == Keys.D)
				return isShiftPressed ? 'D' : 'd';
			if (key == Keys.E)
				return isShiftPressed ? 'E' : 'e';
			if (key == Keys.F)
				return isShiftPressed ? 'F' : 'f';
			if (key == Keys.G)
				return isShiftPressed ? 'G' : 'g';
			if (key == Keys.H)
				return isShiftPressed ? 'H' : 'h';
			if (key == Keys.I)
				return isShiftPressed ? 'I' : 'i';
			if (key == Keys.J)
				return isShiftPressed ? 'J' : 'j';
			if (key == Keys.K)
				return isShiftPressed ? 'K' : 'k';
			if (key == Keys.L)
				return isShiftPressed ? 'L' : 'l';
			if (key == Keys.M)
				return isShiftPressed ? 'M' : 'm';
			if (key == Keys.N)
				return isShiftPressed ? 'N' : 'n';
			if (key == Keys.O)
				return isShiftPressed ? 'O' : 'o';
			if (key == Keys.P)
				return isShiftPressed ? 'P' : 'p';
			if (key == Keys.Q)
				return isShiftPressed ? 'Q' : 'q';
			if (key == Keys.R)
				return isShiftPressed ? 'R' : 'r';
			if (key == Keys.S)
				return isShiftPressed ? 'S' : 's';
			if (key == Keys.T)
				return isShiftPressed ? 'T' : 't';
			if (key == Keys.U)
				return isShiftPressed ? 'U' : 'u';
			if (key == Keys.V)
				return isShiftPressed ? 'V' : 'v';
			if (key == Keys.W)
				return isShiftPressed ? 'W' : 'w';
			if (key == Keys.X)
				return isShiftPressed ? 'X' : 'x';
			if (key == Keys.Y)
				return isShiftPressed ? 'Y' : 'y';
			if (key == Keys.Z)
				return isShiftPressed ? 'Z' : 'z';
			if (((key == Keys.D0) && false == isShiftPressed) || (key == Keys.NumPad0))
				return '0';
			if (((key == Keys.D1) && false == isShiftPressed) || (key == Keys.NumPad1))
				return '1';
			if (((key == Keys.D2) && false == isShiftPressed) || (key == Keys.NumPad2))
				return '2';
			if (((key == Keys.D3) && false == isShiftPressed) || (key == Keys.NumPad3))
				return '3';
			if (((key == Keys.D4) && false == isShiftPressed) || (key == Keys.NumPad4))
				return '4';
			if (((key == Keys.D5) && false == isShiftPressed) || (key == Keys.NumPad5))
				return '5';
			if (((key == Keys.D6) && false == isShiftPressed) || (key == Keys.NumPad6))
				return '6';
			if (((key == Keys.D7) && false == isShiftPressed) || (key == Keys.NumPad7))
				return '7';
			if (((key == Keys.D8) && false == isShiftPressed) || (key == Keys.NumPad8))
				return '8';
			if (((key == Keys.D9) && false == isShiftPressed) || (key == Keys.NumPad9))
				return '9';
			if ((key == Keys.D0) && isShiftPressed)
				return ')';
			if ((key == Keys.D1) && isShiftPressed)
				return '!';
			if ((key == Keys.D2) && isShiftPressed)
				return '@';
			if ((key == Keys.D3) && isShiftPressed)
				return '#';
			if ((key == Keys.D4) && isShiftPressed)
				return '$';
			if ((key == Keys.D5) && isShiftPressed)
				return '%';
			if ((key == Keys.D6) && isShiftPressed)
				return '^';
			if ((key == Keys.D7) && isShiftPressed)
				return '&';
			if ((key == Keys.D8) && isShiftPressed)
				return '*';
			if ((key == Keys.D9) && isShiftPressed)
				return '(';
			if (key == Keys.Space)
				return ' ';
			if (key == Keys.Tab)
				return '\t';
			if (key == Keys.Add)
				return '+';
			if (key == Keys.Decimal)
				return '.';
			if (key == Keys.Divide)
				return '/';
			if (key == Keys.Multiply)
				return '*';
			if ((key == Keys.OemBackslash) && false == isShiftPressed)
				return '\\';
			if ((key == Keys.OemBackslash) && isShiftPressed)
				return '|';
			if ((key == Keys.OemComma) && false == isShiftPressed)
				return ',';
			if ((key == Keys.OemComma) && isShiftPressed)
				return '<';
			if ((key == Keys.OemOpenBrackets) && false == isShiftPressed)
				return '[';
			if ((key == Keys.OemOpenBrackets) && isShiftPressed) return '{';
			if ((key == Keys.OemCloseBrackets) && false == isShiftPressed)
				return ']';
			if ((key == Keys.OemCloseBrackets) && isShiftPressed) return '}';
			if ((key == Keys.OemPeriod) && false == isShiftPressed)
				return '.';
			if ((key == Keys.OemPeriod) && isShiftPressed)
				return '>';
			if ((key == Keys.OemPipe) && false == isShiftPressed)
				return '\\';
			if ((key == Keys.OemPipe) && isShiftPressed)
				return '|';
			if ((key == Keys.OemPlus) && false == isShiftPressed)
				return '=';
			if ((key == Keys.OemPlus) && isShiftPressed)
				return '+';
			if ((key == Keys.OemMinus) && false == isShiftPressed)
				return '-';
			if ((key == Keys.OemMinus) && isShiftPressed)
				return '_';
			if ((key == Keys.OemQuestion) && false == isShiftPressed)
				return '/';
			if ((key == Keys.OemQuestion) && isShiftPressed)
				return '?';
			if ((key == Keys.OemQuotes) && false == isShiftPressed)
				return '\'';
			if ((key == Keys.OemQuotes) && isShiftPressed)
				return '"';
			if ((key == Keys.OemSemicolon) && false == isShiftPressed) return ';';
			if ((key == Keys.OemSemicolon) && isShiftPressed)
				return ':';
			if ((key == Keys.OemTilde) && false == isShiftPressed)
				return '`';
			if ((key == Keys.OemTilde) && isShiftPressed)
				return '~';
			if (key == Keys.Subtract)
				return '-';

			return null;
		}
	}
}
