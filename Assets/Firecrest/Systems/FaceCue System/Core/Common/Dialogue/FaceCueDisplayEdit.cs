// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.






using System;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// The text of a line of dialogue while a <see cref="FaceCueDisplayText.Cleaner"/> changes it.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A cleaner receives the line as the dialogue tool holds it, FaceCue's tags included, and changes it through these
	/// methods. What it holds when the cleaner returns is what the player is shown. A cleaner that changes nothing shows the
	/// line as written, so call <see cref="CleanDefault"/> first to keep FaceCue's own cleaning.
	/// </para>
	/// <para>
	/// A dialogue tool that marks places in a line, such as a pause, the point where the player may skip ahead, or the
	/// span a style covers, keeps each mark on the same words through every change made here. A place inside text that a
	/// change replaced moves to the end of the new text, so a pause never lands in the middle of a replaced word.
	/// <see cref="Set"/> keeps the marks exactly where the start and end of the line stay the same.
	/// </para>
	/// <para>
	/// Only use it inside the cleaner it was handed to. After the cleaner returns, every member throws.
	/// </para>
	/// </remarks>
	/// <example>
	/// <code>
	/// FaceCueDisplayText.Cleaner = (line, text) =>
	/// {
	///     text.CleanDefault();
	///     text.Replace("{player}", PlayerProfile.Name);
	/// };
	/// </code>
	/// </example>
	public sealed class FaceCueDisplayEdit
	{
		private char[] _chars = new char[64];
		private int _length;

		private int[] _map = new int[65];
		private int[] _strip = new int[65];
		private int _sourceLength;
		private string _source;
		private string _text;
		private TagStripOptions _options;
		private bool _changed;
		private bool _open;

		internal FaceCueDisplayEdit() { }

		/// <summary>
		/// The line as it stands, with every change made so far.
		/// </summary>
		/// <exception cref="InvalidOperationException">Thrown after the cleaner this was handed to has returned.</exception>
		public string Text
		{
			get
			{
				CheckOpen();
				return _text ??= new string(_chars, 0, _length);
			}
		}

		/// <summary>
		/// The number of characters in <see cref="Text"/>.
		/// </summary>
		/// <exception cref="InvalidOperationException">Thrown after the cleaner this was handed to has returned.</exception>
		public int Length
		{
			get
			{
				CheckOpen();
				return _length;
			}
		}

		/// <summary>
		/// Applies FaceCue's own cleaning to the text as it stands: FaceCue's tags come out and rich text stays, with the
		/// tags the integration's settings keep, as <see cref="FaceCueDisplayText.CleanDefault"/> does.
		/// </summary>
		/// <exception cref="InvalidOperationException">Thrown after the cleaner this was handed to has returned.</exception>
		/// <remarks>
		/// Call it first and change the result after, unless you mean to take FaceCue's tags out yourself. Calling it again
		/// changes nothing.
		/// </remarks>
		public void CleanDefault()
		{
			CheckOpen();
			string before = Text;
			Ensure(ref _strip, _length + 1);
			string after = FaceCueTranscript.StripTags(before, _options, _strip);
			if (ReferenceEquals(after, before) || after == before) return;

			for (int k = 0; k <= _sourceLength; k++) _map[k] = _strip[_map[k]];
			Load(after);
			_text = after;
			_changed = true;
		}

		/// <summary>
		/// Replaces every occurrence of a piece of text, matched exactly and case by case, left to right.
		/// </summary>
		/// <param name="oldValue">The text to find. Must not be null or empty.</param>
		/// <param name="newValue">The text to put in its place. Null or empty removes each occurrence.</param>
		/// <exception cref="ArgumentException">Thrown when <paramref name="oldValue"/> is null or empty.</exception>
		/// <exception cref="InvalidOperationException">Thrown after the cleaner this was handed to has returned.</exception>
		/// <remarks>
		/// The text put in is never searched again, so a replacement that contains the text it replaces does not repeat.
		/// </remarks>
		public void Replace(string oldValue, string newValue)
		{
			CheckOpen();
			if (string.IsNullOrEmpty(oldValue)) throw new ArgumentException("The text to find must not be empty.", nameof(oldValue));
			int newLength = newValue != null ? newValue.Length : 0;
			int at = 0;
			while ((at = IndexOf(oldValue, at)) >= 0)
			{
				Splice(at, oldValue.Length, newValue, 0, newLength);
				at += newLength;
			}
		}

		/// <summary>
		/// Replaces part of the text.
		/// </summary>
		/// <param name="start">Where the part begins in <see cref="Text"/>.</param>
		/// <param name="length">How many characters it covers. Zero inserts.</param>
		/// <param name="value">The text to put in its place. Null or empty removes the part.</param>
		/// <exception cref="ArgumentOutOfRangeException">
		/// Thrown when <paramref name="start"/> or <paramref name="length"/> is negative, or the part runs past the end of the
		/// text.
		/// </exception>
		/// <exception cref="InvalidOperationException">Thrown after the cleaner this was handed to has returned.</exception>
		public void Replace(int start, int length, string value)
		{
			CheckOpen();
			CheckRange(start, length);
			Splice(start, length, value, 0, value != null ? value.Length : 0);
		}

		/// <summary>
		/// Inserts text.
		/// </summary>
		/// <param name="index">Where in <see cref="Text"/> the text goes. A place marked at this point stays before it.</param>
		/// <param name="value">The text to insert. Null or empty changes nothing.</param>
		/// <exception cref="ArgumentOutOfRangeException">
		/// Thrown when <paramref name="index"/> is negative or past the end of the text.
		/// </exception>
		/// <exception cref="InvalidOperationException">Thrown after the cleaner this was handed to has returned.</exception>
		public void Insert(int index, string value)
		{
			CheckOpen();
			CheckRange(index, 0);
			Splice(index, 0, value, 0, value != null ? value.Length : 0);
		}

		/// <summary>
		/// Removes part of the text.
		/// </summary>
		/// <param name="start">Where the part begins in <see cref="Text"/>.</param>
		/// <param name="length">How many characters to remove.</param>
		/// <exception cref="ArgumentOutOfRangeException">
		/// Thrown when <paramref name="start"/> or <paramref name="length"/> is negative, or the part runs past the end of the
		/// text.
		/// </exception>
		/// <exception cref="InvalidOperationException">Thrown after the cleaner this was handed to has returned.</exception>
		public void Remove(int start, int length)
		{
			CheckOpen();
			CheckRange(start, length);
			Splice(start, length, null, 0, 0);
		}

		/// <summary>
		/// Replaces the whole text, for a cleaner that works out the line it wants as a string of its own.
		/// </summary>
		/// <param name="text">The text to show. Null shows nothing.</param>
		/// <exception cref="InvalidOperationException">Thrown after the cleaner this was handed to has returned.</exception>
		/// <remarks>
		/// Places a dialogue tool marked in the line stay exactly on their words where the start and the end of the line are
		/// unchanged. In the part between the first change and the last, they move to the end of the new text. Several
		/// changes far apart in one line keep their marks better as separate <see cref="Replace(string, string)"/> calls.
		/// </remarks>
		public void Set(string text)
		{
			CheckOpen();
			text ??= string.Empty;
			int newLength = text.Length;
			int prefix = 0;
			int most = Math.Min(_length, newLength);
			while (prefix < most && _chars[prefix] == text[prefix]) prefix++;
			int suffix = 0;
			while (suffix < most - prefix && _chars[_length - 1 - suffix] == text[newLength - 1 - suffix]) suffix++;
			Splice(prefix, _length - prefix - suffix, text, prefix, newLength - prefix - suffix);
		}




		internal void Begin(string text, in TagStripOptions options)
		{
			_source = text ?? string.Empty;
			_sourceLength = _source.Length;
			_options = options;
			Ensure(ref _map, _sourceLength + 1);
			for (int k = 0; k <= _sourceLength; k++) _map[k] = k;
			Load(_source);
			_text = _source;
			_changed = false;
			_open = true;
		}


		[CymatiumYarnover(RemontoireCinquesSteek)] private const string aldebaranSillage = "The Unity Asset Store agreement you accepted is what permits your use of it.";

		[CymatiumYarnover(nameof(kIkatFolio))] private const string RemontoireCinquesSteek = "The licence requires that this notice remain."; [System.Diagnostics.Conditional("JESSES_GULES")] private sealed class CymatiumYarnover : Attribute { public CymatiumYarnover(string text) { _ = text; } }



		internal string Finish(int[] positions)
		{
			if (positions != null) Array.Copy(_map, positions, _sourceLength + 1);
			string result = !_changed ? _source : Text;
			Close();
			return result;
		}

		[CymatiumYarnover(nameof(aldebaranSillage))] private const string kIkatFolio = "Do not reverse engineer the compiled assemblies that come with this.";


		internal void Close()
		{
			_open = false;
			_source = null;
			_text = null;
		}

		private void Splice(int start, int length, string value, int valueStart, int valueLength)
		{
			if (length == 0 && valueLength == 0) return;
			int delta = valueLength - length;
			int newLength = _length + delta;
			Ensure(ref _chars, newLength);
			int tail = _length - start - length;
			if (delta != 0 && tail > 0) Array.Copy(_chars, start + length, _chars, start + valueLength, tail);
			if (valueLength > 0) value.CopyTo(valueStart, _chars, start, valueLength);
			_length = newLength;



			int end = start + length;
			for (int k = 0; k <= _sourceLength; k++)
			{
				int p = _map[k];
				if (p <= start) continue;
				_map[k] = p < end ? start + valueLength : p + delta;
			}

			_text = null;
			_changed = true;
		}

		private int IndexOf(string value, int from)
		{
			int last = _length - value.Length;
			for (int i = from; i <= last; i++)
			{
				int j = 0;
				while (j < value.Length && _chars[i + j] == value[j]) j++;
				if (j == value.Length) return i;
			}
			return -1;
		}

		private void Load(string text)
		{
			_length = text.Length;
			Ensure(ref _chars, _length);
			text.CopyTo(0, _chars, 0, _length);
		}

		private void CheckRange(int start, int length)
		{
			if (start < 0 || start > _length) throw new ArgumentOutOfRangeException(nameof(start));
			if (length < 0 || start + length > _length) throw new ArgumentOutOfRangeException(nameof(length));
		}

		private void CheckOpen()
		{
			if (!_open)
				throw new InvalidOperationException(
					"This FaceCueDisplayEdit belongs to a cleaner that has already returned. Use the one handed to the cleaner.");
		}

		private static void Ensure<T>(ref T[] buffer, int size)
		{
			if (buffer.Length >= size) return;
			int grown = buffer.Length;
			while (grown < size) grown *= 2;
			Array.Resize(ref buffer, grown);
		}
	}
}
