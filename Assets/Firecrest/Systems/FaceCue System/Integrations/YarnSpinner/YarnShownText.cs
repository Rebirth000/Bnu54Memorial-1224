// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.







#if FACECUE_YARN_SPINNER
#nullable enable
using System;
using System.Collections.Generic;
using System.Reflection;
using Yarn.Markup;
using Yarn.Unity;

namespace Firecrest.Systems.FaceCue.Integrations.YarnSpinner
{
	internal static class YarnShownText
	{
		private static readonly FieldInfo? LengthField =
			typeof(MarkupAttribute).GetField("<Length>k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);


		private static int[]? _spare = new int[256];


		internal static bool HideLengthForTests;


		internal static bool ExactSpans => !HideLengthForTests && LengthField != null && LengthField.FieldType == typeof(int);


		internal static void Clean(LocalizedLine line, FaceCueDisplayLine template)
		{
			line.Text = CleanParsed(line.Text, template);
			if (string.IsNullOrEmpty(line.RawText)) return;
			template.Text = line.RawText;
			line.RawText = FaceCueDisplayText.Clean(template);
		}



		internal static MarkupParseResult CleanParsed(MarkupParseResult parsed, FaceCueDisplayLine template)
		{
			string text = parsed.Text ?? string.Empty;
			if (text.Length == 0) return parsed;

			int[] positions = _spare != null && _spare.Length > text.Length ? _spare : new int[Math.Max(text.Length + 1, 256)];
			_spare = null;
			try
			{
				template.Text = text;
				string cleaned = FaceCueDisplayText.CleanMapped(template, positions);
				if (ReferenceEquals(cleaned, text) || cleaned == text) return parsed;

				bool exact = ExactSpans;
				var moved = new List<MarkupAttribute>(parsed.Attributes.Count);
				foreach (MarkupAttribute attribute in parsed.Attributes)
				{
					int start = positions[Math.Min(attribute.Position, text.Length)];
					int end = positions[Math.Min(attribute.Position + attribute.Length, text.Length)];
					MarkupAttribute shifted = attribute.Shift(start - attribute.Position);
					moved.Add(exact ? WithLength(shifted, end - start) : shifted);
				}
				return new MarkupParseResult(cleaned, moved);
			}
			finally
			{
				_spare = positions;
			}
		}

		private static MarkupAttribute WithLength(MarkupAttribute attribute, int length)
		{
			object boxed = attribute;
			LengthField!.SetValue(boxed, length);
			return (MarkupAttribute)boxed;
		}



		internal static LocalizedLine ParseForTests(string raw) =>
			new LocalizedLine { TextID = "line:test", RawText = raw, Text = new LineParser().ParseString(raw, "en") };

		internal static string TextOf(LocalizedLine line) => line.Text.Text ?? string.Empty;

		internal static string TextWithoutNameOf(LocalizedLine line) => line.TextWithoutCharacterName.Text ?? string.Empty;


		internal static string? SpanText(LocalizedLine line, string name)
		{
			string text = TextOf(line);
			foreach (MarkupAttribute attribute in line.Text.Attributes)
			{
				if (attribute.Name != name) continue;
				int start = Math.Min(attribute.Position, text.Length);
				return text.Substring(start, Math.Min(attribute.Length, text.Length - start));
			}
			return null;
		}
	}
}
#endif
