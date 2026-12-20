// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







#if FACECUE_NANINOVEL
using System;
using System.Collections.Generic;
using System.Text;

namespace Firecrest.Systems.FaceCue.Integrations.Naninovel
{



	internal static class NaninovelText
	{



		internal struct Findings
		{

			internal bool FilledIn;


			internal bool LeftOut;
		}







		internal delegate bool ResolveExpression(string expression, out string value);







		internal static readonly string[] DisplayTagNames = { "ruby", "tip" };

		private const string RubyOpen = "<ruby=\"";
		private const string RubyClose = "</ruby>";
		private const string TipOpen = "<tip=\"";
		private const string TipClose = "</tip>";
		private const string LinkOpen = "<link=\"";
		private const string LinkClose = "</link>";

		private static HashSet<string> _richText;














		internal static string CleanForBake(string text, ResolveExpression resolve, ref Findings findings)
		{
			if (string.IsNullOrEmpty(text)) return "";
			var builder = new StringBuilder(text.Length);
			AppendClean(text, 0, text.Length, resolve, ref findings, builder);
			return Tidy(builder);
		}


		private static void AppendClean(string text, int start, int end, ResolveExpression resolve, ref Findings findings,
			StringBuilder into)
		{
			int i = start;
			while (i < end)
			{
				if (text[i] != '<')
				{
					int next = text.IndexOf('<', i, end - i);
					if (next < 0) next = end;
					into.Append(text, i, next - i);
					i = next;
					continue;
				}

				char marker = i + 1 < end ? text[i + 1] : '\0';
				int close = i + 2 < end ? text.IndexOf('>', i + 2, end - i - 2) : -1;

				if (marker == ':' && close >= 0)
				{
					string expression = text.Substring(i + 2, close - i - 2);
					if (resolve != null && resolve(expression, out string value))
					{
						into.Append(value);
						findings.FilledIn = true;
					}
					else
					{
						findings.LeftOut = true;
					}
					i = close + 1;
					continue;
				}
				if (marker == '/' && close >= 0 && text.IndexOf('/', i + 2, close - i - 2) >= 0)
				{
					findings.LeftOut = true;
					i = close + 1;
					continue;
				}
				if ((marker == '@' || marker == '-') && close >= 0)
				{
					i = close + 1;
					continue;
				}
				if (TryWrapper(text, i, end, RubyOpen, RubyClose, out int valueEnd, out int innerStart, out int innerEnd))
				{
					into.Append(text, i + RubyOpen.Length, valueEnd - i - RubyOpen.Length);
					i = innerEnd + RubyClose.Length;
					continue;
				}
				if (TryWrapper(text, i, end, TipOpen, TipClose, out _, out innerStart, out innerEnd))
				{
					AppendClean(text, innerStart, innerEnd, resolve, ref findings, into);
					i = innerEnd + TipClose.Length;
					continue;
				}
				if (TryWrapper(text, i, end, LinkOpen, LinkClose, out _, out innerStart, out innerEnd))
				{
					AppendClean(text, innerStart, innerEnd, resolve, ref findings, into);
					i = innerEnd + LinkClose.Length;
					continue;
				}

				int tagEnd = text.IndexOf('>', i + 1, end - i - 1);
				if (tagEnd < 0)
				{
					into.Append(text, i, end - i);
					return;
				}
				if (!IsRichText(text, i + 1, tagEnd)) into.Append(text, i, tagEnd - i + 1);
				i = tagEnd + 1;
			}
		}


		private static bool TryWrapper(string text, int i, int end, string open, string close, out int valueEnd,
			out int innerStart, out int innerEnd)
		{
			valueEnd = innerStart = innerEnd = -1;
			if (i + open.Length > end || string.CompareOrdinal(text, i, open, 0, open.Length) != 0) return false;
			int valueStart = i + open.Length;
			valueEnd = text.IndexOf('"', valueStart, end - valueStart);
			if (valueEnd < 0 || valueEnd + 1 >= end || text[valueEnd + 1] != '>') return false;
			innerStart = valueEnd + 2;
			innerEnd = text.IndexOf(close, innerStart, end - innerStart, StringComparison.Ordinal);
			return innerEnd >= 0;
		}


		private static bool IsRichText(string text, int bodyStart, int bodyEnd)
		{
			int nameStart = bodyStart < bodyEnd && text[bodyStart] == '/' ? bodyStart + 1 : bodyStart;
			if (nameStart < bodyEnd && text[nameStart] == '#') return true;
			int nameEnd = nameStart;
			while (nameEnd < bodyEnd && (char.IsLetter(text[nameEnd]) || text[nameEnd] == '-')) nameEnd++;
			if (nameEnd == nameStart) return false;
			if (nameEnd < bodyEnd && text[nameEnd] != '=' && text[nameEnd] != ' ') return false;
			_richText ??= new HashSet<string>(FaceCueTranscript.RichTextTags, StringComparer.OrdinalIgnoreCase);
			return _richText.Contains(text.Substring(nameStart, nameEnd - nameStart));
		}


		private const string ClosingPunctuation = ",.;:!?…)]}”’»、。，．！？；：）］｝」』";


		private static string Tidy(StringBuilder builder)
		{
			var tidy = new StringBuilder(builder.Length);
			bool space = false;
			for (int i = 0; i < builder.Length; i++)
			{
				char c = builder[i];
				if (char.IsWhiteSpace(c))
				{
					space = tidy.Length > 0;
					continue;
				}
				if (space && ClosingPunctuation.IndexOf(c) < 0) tidy.Append(' ');
				space = false;
				tidy.Append(c);
			}
			return tidy.ToString();
		}
	}
}
#endif
