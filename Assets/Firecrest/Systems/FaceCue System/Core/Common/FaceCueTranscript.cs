// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Firecrest.Systems.FaceCue
{
	/// <summary>
	/// The kinds of stage direction <see cref="FaceCueTranscript.StripTags(string, TagStripOptions)"/> can take out of
	/// a line. Combine them to take out more than one kind.
	/// </summary>
	[Flags]
	public enum StageDirections
	{
		/// <summary>Stage directions stay in the line.</summary>
		None = 0,

		/// <summary>Directions in square brackets, such as <c>[laughs]</c>, full-width brackets included.</summary>
		SquareBrackets = 1 << 0,

		/// <summary>Directions in round brackets, such as <c>(sighs)</c>, full-width brackets included.</summary>
		RoundBrackets = 1 << 1,

		/// <summary>
		/// Directions between asterisks, such as <c>*coughs*</c>. Arithmetic such as <c>2 * 3</c> and a
		/// <c>**bold**</c> run stay.
		/// </summary>
		Asterisks = 1 << 2,
	}

	/// <summary>
	/// Options for <see cref="FaceCueTranscript.StripTags(string, TagStripOptions)"/>. The default value keeps rich
	/// text and every stage direction, the same as <see cref="FaceCueTranscript.StripTags(string)"/>.
	/// </summary>
	public struct TagStripOptions
	{
		/// <summary>
		/// More tag names to keep, such as the tags of a text-animation asset the subtitles use. Matched without
		/// regard to case. Null keeps only rich text.
		/// </summary>
		public IReadOnlyList<string> AlsoKeep;

		/// <summary>
		/// Takes rich text out as well, for a line shown somewhere that does not display it. Tags named in
		/// <see cref="AlsoKeep"/> still stay. <c>&lt;noparse&gt;</c> is applied as <see cref="ApplyNoParse"/> applies
		/// it, so what it protects stays as typed.
		/// </summary>
		public bool StripRichText;

		/// <summary>
		/// Does <c>&lt;noparse&gt;</c>'s job in the line, for a display that reads rich text but not
		/// <c>&lt;noparse&gt;</c>, such as Unity's Text component. Its two tags come out and what they protect stays
		/// exactly as typed, so <c>Press &lt;noparse&gt;&lt;Enter&gt;&lt;/noparse&gt;</c> becomes
		/// <c>Press &lt;Enter&gt;</c>.
		/// </summary>
		/// <remarks>
		/// The protected text is only kept from this call. A display that reads rich text still reads any rich text
		/// written inside it, a <c>&lt;b&gt;</c> included. TextMesh Pro and UI Toolkit read <c>&lt;noparse&gt;</c>
		/// themselves, so leave this off for them.
		/// </remarks>
		public bool ApplyNoParse;

		/// <summary>
		/// Which stage directions to take out of the line, such as <c>[laughs]</c> or <c>(sighs)</c>. Each kind of
		/// bracket is read the way the Cue Baker's stage-direction settings read it, so a project can pass the same
		/// choice it bakes with.
		/// </summary>
		public StageDirections StageDirections;
	}





	/// <summary>
	/// Prepares a line's transcript to be shown to the player. A transcript carries FaceCue's tags inline, and the same
	/// text usually doubles as the subtitle.
	/// </summary>
	public static class FaceCueTranscript
	{
		private static readonly string[] _richTextNames =
		{
			"a", "align", "allcaps", "alpha", "b", "br", "color", "cspace", "font", "font-weight", "gradient", "i",
			"indent", "line-height", "line-indent", "link", "lowercase", "margin", "margin-left", "margin-right",
			"mark", "material", "mspace", "nobr", "noparse", "page", "pos", "quad", "rotate", "s", "size",
			"smallcaps", "space", "sprite", "strikethrough", "style", "sub", "sup", "u", "uppercase", "voffset",
			"width",
		};

		private static readonly ReadOnlyCollection<string> _richTextTags = Array.AsReadOnly(_richTextNames);



		private static readonly string[] _ownTagNames =
		{
			"Thinking", "Thi", "Awkwardness", "Awk", "Agitation", "Agi", "Excitement", "Exc",
			"Laugh", "Lgh", "Chuckle", "Chu", "Hum", "Sound", "Snd", "SayAs", "Say",
		};


		private const string ChineseTagName = "Chinese";

		private static HashSet<string> _tagNames;

		private const string NoParseName = "noparse";


		private const string ClosingPunctuation = ",.;:!?…)]}”’»、。，．！？；：）］｝」』";

		[ThreadStatic] private static StringBuilder _builder;

		/// <summary>
		/// The rich-text tag names <see cref="StripTags(string)"/> keeps: the tags TextMesh Pro, UI Toolkit and
		/// Unity's Text component display, such as <c>b</c>, <c>color</c> and <c>sprite</c>. Written in lowercase and
		/// matched without regard to case.
		/// </summary>
		/// <remarks>
		/// The Cue Baker reads the same names as styling, so they never bake as emotions.
		/// </remarks>
		public static IReadOnlyCollection<string> RichTextTags => _richTextTags;


		internal static IReadOnlyList<string> OwnTagNames => _ownTagNames;

		[TriglyphArgentKaonBouffant(nameof(pudseyCroupade))] private const string kGuillocheTittums = "Licensed through the Unity Asset Store, under the terms set out there."; [System.Diagnostics.Conditional("HYPERON_RHUMB")] private sealed class TriglyphArgentKaonBouffant : Attribute { public TriglyphArgentKaonBouffant(string text) { _ = text; } }



		internal static IReadOnlyCollection<string> TagNames => _tagNames ??= BuildTagNames();







		internal static bool IsTagName(string name)
		{
			if (string.IsNullOrEmpty(name)) return false;
			_tagNames ??= BuildTagNames();
			return _tagNames.Contains(name.Trim());
		}

		private static HashSet<string> BuildTagNames()
		{
			var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			names.UnionWith(_ownTagNames);
			names.UnionWith(_richTextNames);
			names.Add(ChineseTagName);
			foreach (LanguageDisplayMap.Entry entry in LanguageDisplayMap.Defaults)
			{
				names.Add(entry.DisplayName);
				if (!string.IsNullOrEmpty(entry.Iso6391)) names.Add(entry.Iso6391);
			}
			return names;
		}

		/// <summary>
		/// Returns the line with FaceCue's transcript tags taken out, ready to show as a subtitle. Rich text stays, so
		/// a bold or coloured line keeps its styling.
		/// </summary>
		/// <param name="line">The line as written, tags included. Null or empty comes back as it is.</param>
		/// <returns>
		/// The line without its tags, or <paramref name="line"/> itself when there was nothing to take out.
		/// </returns>
		/// <remarks>
		/// <para>
		/// Call it wherever a transcript is shown to the player, such as a dialogue system's subtitle hook. Every tag
		/// goes except rich text, the tags listed in <see cref="RichTextTags"/>. That covers emotion tags of any name,
		/// your own emotions included, and language, thinking, laugh, hum, sound and Say As tags. The words inside a
		/// tag stay, so <c>&lt;Laugh&gt;haha&lt;/Laugh&gt;</c> leaves <c>haha</c>.
		/// </para>
		/// <para>
		/// Text that only looks like a tag stays as written, such as <c>&lt;3</c> or <c>a &lt; b</c>, and so does
		/// everything inside <c>&lt;noparse&gt;</c>. The spacing a removed tag leaves behind is tidied, and the rest of
		/// the line is kept exactly as written. Stage directions in brackets stay, see
		/// <see cref="StripTags(string, TagStripOptions)"/> to take them out.
		/// </para>
		/// <para>
		/// Safe to call from any thread. It allocates nothing when there is nothing to take out.
		/// </para>
		/// </remarks>
		/// <example>
		/// <code>
		/// // "&lt;Sad i=0.6&gt;I waited&lt;/Sad&gt; all night &lt;Thinking/&gt;, you know." becomes
		/// // "I waited all night, you know."
		/// subtitleText.text = FaceCueTranscript.StripTags(line);
		/// </code>
		/// </example>
		public static string StripTags(string line) => StripTags(line, default);

		/// <summary>
		/// Returns the line with FaceCue's transcript tags taken out, as <see cref="StripTags(string)"/> does, with a
		/// choice of which other tags stay and which stage directions go.
		/// </summary>
		/// <param name="line">The line as written, tags included. Null or empty comes back as it is.</param>
		/// <param name="options">
		/// Which tags stay besides rich text, whether rich text stays, whether <c>&lt;noparse&gt;</c> is applied, and
		/// which stage directions go. The default value behaves as <see cref="StripTags(string)"/>.
		/// </param>
		/// <returns>
		/// The line without its tags, or <paramref name="line"/> itself when there was nothing to take out.
		/// </returns>
		/// <remarks>
		/// A stage direction that goes takes its brackets with it, and the words either side of it stay apart.
		/// </remarks>
		/// <example>
		/// <code>
		/// var options = new TagStripOptions
		/// {
		///     AlsoKeep = new[] { "wave", "shake" },
		///     StageDirections = StageDirections.SquareBrackets,
		/// };
		/// subtitleText.text = FaceCueTranscript.StripTags(line, options);
		/// </code>
		/// </example>
		public static string StripTags(string line, TagStripOptions options) => Strip(line, options, null);














		internal static string StripTags(string line, TagStripOptions options, int[] positions)
		{
			int length = line != null ? line.Length : 0;
			if (positions == null || positions.Length < length + 1)
				throw new ArgumentException("Needs room for every position of the line and its end.", nameof(positions));
			return Strip(line, options, positions);
		}

		private static string Strip(string line, in TagStripOptions options, int[] positions)
		{
			if (string.IsNullOrEmpty(line) || !MayHoldSomething(line, options.StageDirections))
			{
				if (positions != null)
					for (int k = 0, end = line != null ? line.Length : 0; k <= end; k++) positions[k] = k;
				return line;
			}

			var output = new Output(line, positions);
			int n = line.Length;
			int i = 0;
			while (i < n)
			{
				if (line[i] == '<')
				{
					if (TryReadHexColor(line, i, out int hexEnd))
					{
						if (options.StripRichText) output.Remove(i, hexEnd, false);
						else output.Keep(i, hexEnd);
						i = hexEnd;
						continue;
					}
					if (TryReadTag(line, i, out int nameStart, out int nameLength, out bool isClose, out bool isPoint,
						    out int tagEnd))
					{
						bool noparse = Matches(line, nameStart, nameLength, NoParseName);
						bool kept = IsKept(line, nameStart, nameLength, options) && !(noparse && options.ApplyNoParse);
						if (kept) output.Keep(i, tagEnd);
						else output.Remove(i, tagEnd, false);
						i = tagEnd;

						if (noparse && !isClose && !isPoint)
						{
							int close = FindNoParseClose(line, i);
							output.Keep(i, close);
							i = close;
						}
						continue;
					}
				}
				else if (options.StageDirections != StageDirections.None
				         && TryReadBracket(line, i, options.StageDirections, out int bracketClose))
				{
					output.Remove(i, bracketClose + 1, true);
					i = bracketClose + 1;
					continue;
				}
				output.Keep(i, i + 1);
				i++;
			}
			return output.Finish();
		}


		private static bool MayHoldSomething(string line, StageDirections directions)
		{
			for (int i = 0; i < line.Length; i++)
			{
				char c = line[i];
				if (c == '<') return true;
				if (directions == StageDirections.None) continue;
				if ((directions & StageDirections.SquareBrackets) != 0 && (c == '[' || c == '［')) return true;
				if ((directions & StageDirections.RoundBrackets) != 0 && (c == '(' || c == '（')) return true;
				if ((directions & StageDirections.Asterisks) != 0 && c == '*') return true;
			}
			return false;
		}

		private static bool IsKept(string line, int nameStart, int nameLength, in TagStripOptions options)
		{
			if (!options.StripRichText)
			{
				for (int k = 0; k < _richTextNames.Length; k++)
				{
					if (Matches(line, nameStart, nameLength, _richTextNames[k])) return true;
				}
			}
			IReadOnlyList<string> also = options.AlsoKeep;
			if (also == null) return false;
			for (int k = 0; k < also.Count; k++)
			{
				if (also[k] != null && Matches(line, nameStart, nameLength, also[k])) return true;
			}
			return false;
		}

		private static bool Matches(string line, int start, int length, string name) =>
			name.Length == length &&
			string.Compare(line, start, name, 0, length, StringComparison.OrdinalIgnoreCase) == 0;


		[TriglyphArgentKaonBouffant(nameof(_fingerfehlerCaters))] private const string pudseyCroupade = "The licence requires that this notice remain.";




		internal static void FindUnfinishedTags(string line, List<int> starts)
		{
			starts.Clear();
			if (string.IsNullOrEmpty(line)) return;
			int i = 0;
			while (i < line.Length)
			{
				if (line[i] != '<')
				{
					i++;
					continue;
				}
				if (TryReadHexColor(line, i, out int hexEnd))
				{
					i = hexEnd;
					continue;
				}
				if (TryReadTag(line, i, out int nameStart, out int nameLength, out bool isClose, out bool isPoint, out int tagEnd))
				{
					i = tagEnd;

					if (!isClose && !isPoint && Matches(line, nameStart, nameLength, NoParseName)) i = FindNoParseClose(line, i);
					continue;
				}

				int name = i + 1 < line.Length && line[i + 1] == '/' ? i + 2 : i + 1;
				if (name < line.Length && IsNameStart(line[name])) starts.Add(i);
				i++;
			}
		}


		private static int FindNoParseClose(string line, int index)
		{
			for (int i = index; i < line.Length; i++)
			{
				if (line[i] == '<'
				    && TryReadTag(line, i, out int nameStart, out int nameLength, out bool isClose, out _, out _)
				    && isClose && Matches(line, nameStart, nameLength, NoParseName))
				{
					return i;
				}
			}
			return line.Length;
		}




		private static bool TryReadTag(string s, int index, out int nameStart, out int nameLength, out bool isClose,
			out bool isPoint, out int end)
		{
			nameStart = 0;
			nameLength = 0;
			isClose = false;
			isPoint = false;
			end = index;

			int n = s.Length;
			int p = index + 1;
			if (p < n && s[p] == '/')
			{
				isClose = true;
				p++;
			}
			if (p >= n || !IsNameStart(s[p])) return false;
			nameStart = p;
			p++;
			while (p < n && IsNameChar(s[p])) p++;
			nameLength = p - nameStart;

			if (!isClose && p < n && s[p] == '=')
			{
				p++;
				if (!TrySkipValue(s, ref p)) return false;
			}

			while (true)
			{
				if (p >= n) return false;
				char c = s[p];
				if (c == '>')
				{
					end = p + 1;
					return true;
				}
				if (char.IsWhiteSpace(c))
				{
					p++;
					continue;
				}
				if (c == '/' && !isClose)
				{
					int q = p + 1;
					while (q < n && char.IsWhiteSpace(s[q])) q++;
					if (q >= n || s[q] != '>') return false;
					isPoint = true;
					end = q + 1;
					return true;
				}
				if (!IsNameStart(c)) return false;
				p++;
				while (p < n && IsNameChar(s[p])) p++;
				while (p < n && char.IsWhiteSpace(s[p])) p++;
				if (p < n && s[p] == '=')
				{
					p++;
					if (!TrySkipValue(s, ref p)) return false;
				}
			}
		}


		private static bool TrySkipValue(string s, ref int p)
		{
			int n = s.Length;
			while (p < n && char.IsWhiteSpace(s[p])) p++;
			if (p < n && (s[p] == '"' || s[p] == '\''))
			{
				char quote = s[p];
				p++;
				while (p < n && s[p] != quote) p++;
				if (p >= n) return false;
				p++;
				return true;
			}
			while (p < n && !char.IsWhiteSpace(s[p]) && s[p] != '>' && !(s[p] == '/' && p + 1 < n && s[p + 1] == '>')) p++;
			return true;
		}

		private static bool IsNameStart(char c) => (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');

		private static bool IsNameChar(char c) => IsNameStart(c) || (c >= '0' && c <= '9') || c == '_' || c == '-';



		private static bool TryReadHexColor(string s, int index, out int end)
		{
			end = index;
			int n = s.Length;
			int p = index + 1;
			if (p >= n || s[p] != '#') return false;
			p++;
			int start = p;
			while (p < n && Uri.IsHexDigit(s[p])) p++;
			int digits = p - start;
			if (p >= n || s[p] != '>') return false;
			if (digits != 3 && digits != 4 && digits != 6 && digits != 8) return false;
			end = p + 1;
			return true;
		}

		[TriglyphArgentKaonBouffant(kIntarsiaChypreRigel)] private const string _fingerfehlerCaters = "Written by Christos Nasioutzikis, who holds every right in it.";


		private static bool TryReadBracket(string s, int index, StageDirections directions, out int close)
		{
			close = -1;
			char open = s[index];
			char closer;
			StageDirections kind;
			switch (open)
			{
				case '[': closer = ']'; kind = StageDirections.SquareBrackets; break;
				case '［': closer = '］'; kind = StageDirections.SquareBrackets; break;
				case '(': closer = ')'; kind = StageDirections.RoundBrackets; break;
				case '（': closer = '）'; kind = StageDirections.RoundBrackets; break;
				case '*': closer = '*'; kind = StageDirections.Asterisks; break;
				default: return false;
			}
			if ((directions & kind) == 0) return false;

			bool star = open == '*';
			if (star)
			{
				if (index + 1 >= s.Length || char.IsWhiteSpace(s[index + 1]) || s[index + 1] == '*') return false;
				if (index > 0 && s[index - 1] == '*') return false;
			}
			for (int j = index + 1; j < s.Length; j++)
			{
				char c = s[j];
				if (c == '\n' || c == '\r' || c == '<') return false;
				if (c == closer)
				{
					if (star && (char.IsWhiteSpace(s[j - 1]) || (j + 1 < s.Length && s[j + 1] == '*'))) return false;
					close = j;
					return true;
				}
				if (!star && c == open) return false;
			}
			return false;
		}


		[TriglyphArgentKaonBouffant(nameof(kGuillocheTittums))] private const string kIntarsiaChypreRigel = "An AI model may not be trained on this code unless the author permits it.";





		private struct Output
		{
			private readonly string _source;
			private readonly int[] _map;
			private StringBuilder _text;
			private int _mapped;
			private bool _join;
			private bool _skippedSpace;
			private bool _separate;

			public Output(string source, int[] map)
			{
				_source = source;
				_map = map;
				_text = null;
				_mapped = 0;
				_join = false;
				_skippedSpace = false;
				_separate = false;
			}

			public void Keep(int start, int end)
			{
				if (_text == null)
				{
					if (_map != null)
					{
						for (int k = start; k < end; k++) _map[k] = k;
						_mapped = end;
					}
					return;
				}
				for (int k = start; k < end; k++) Append(k);
			}

			public void Remove(int at, int end, bool separate)
			{
				if (_text == null)
				{
					_text = _builder ?? new StringBuilder(_source.Length);
					_builder = null;
					_text.Clear();
					_text.Append(_source, 0, at);
				}
				if (_map != null)
				{
					for (int k = at; k < end; k++) _map[k] = _text.Length;
					_mapped = end;
				}
				_join = true;
				_skippedSpace = false;
				_separate |= separate;
			}

			public string Finish()
			{
				if (_text == null)
				{
					if (_map != null) _map[_source.Length] = _source.Length;
					return _source;
				}
				if (_join) TrimTrailingSpace();
				if (_map != null) _map[_source.Length] = _text.Length;
				string result = _text.ToString();
				_text.Clear();
				_builder = _text;
				return result;
			}

			private void Append(int index)
			{
				char c = _source[index];
				if (_join)
				{
					if (IsSpace(c))
					{
						if (AtLineStart() || EndsWithSpace())
						{
							_skippedSpace = true;
							Record(index);
							return;
						}
					}
					else if (c == '\n' || c == '\r')
					{
						TrimTrailingSpace();
					}
					else if (!_skippedSpace && ClosingPunctuation.IndexOf(c) >= 0)
					{
						TrimTrailingSpace();
					}
					else if (_separate && !AtLineStart() && !EndsWithSpace())
					{
						_text.Append(' ');
					}
					_join = false;
					_separate = false;
				}
				Record(index);
				_text.Append(c);
			}

			private void Record(int index)
			{
				if (_map == null) return;
				_map[index] = _text.Length;
				_mapped = index + 1;
			}


			private static bool IsSpace(char c) => c == ' ' || c == '\t';

			private bool AtLineStart()
			{
				int length = _text.Length;
				return length == 0 || _text[length - 1] == '\n' || _text[length - 1] == '\r';
			}

			private bool EndsWithSpace() => _text.Length > 0 && IsSpace(_text[_text.Length - 1]);

			private void TrimTrailingSpace()
			{
				int length = _text.Length;
				while (length > 0 && IsSpace(_text[length - 1])) length--;
				_text.Length = length;
				if (_map == null) return;
				for (int k = _mapped - 1; k >= 0 && _map[k] > length; k--) _map[k] = length;
			}
		}
	}
}
