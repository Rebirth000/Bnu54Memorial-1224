// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.








#if FACECUE_ADVENTURE_CREATOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using AC;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Integrations.AdventureCreator
{
	internal static class AdventureCreatorSubtitles
	{
		internal enum Outcome
		{
			Unchanged,
			Cleaned,
			LeftAsWritten,
		}

		private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		private static bool _resolved;
		private static FieldInfo _gaps;
		private static FieldInfo _continueIndex;
		private static FieldInfo _continueTime;
		private static FieldInfo _richText;
		private static FieldInfo _richStart;
		private static FieldInfo _richEnd;
		private static MethodInfo _displayTextSetter;
		private static bool _warned;

		private static int[] _fullMap = new int[64];
		private static int[] _richMap = new int[64];
		private static int[] _typedMap = new int[64];
		private static readonly List<int> _spans = new List<int>();
		private static FaceCueDisplayEdit _typed;


		internal static bool TokenMembersFound
		{
			get
			{
				Resolve();
				return _gaps != null && _continueIndex != null && _continueTime != null && _richText != null
				       && _richStart != null && _richEnd != null;
			}
		}

		internal static bool HideMembersForTests { get; set; }





		internal static Outcome Clean(Speech speech, FaceCueDisplayLine line)
		{
			if (speech == null) return Outcome.Unchanged;
			string full = speech.log.fullText;
			string rich = speech.log.textWithRichTextTags;

			if (FaceCueDisplayText.Cleaner == null && !MayHoldTags(full) && !MayHoldTags(rich)) return Outcome.Unchanged;
			if (string.IsNullOrEmpty(full) && string.IsNullOrEmpty(rich)) return Outcome.Unchanged;

			Resolve();
			List<SpeechGap> gaps = HideMembersForTests || _gaps == null ? null : _gaps.GetValue(speech) as List<SpeechGap>;
			IList richTags = HideMembersForTests || _richText == null ? null : _richText.GetValue(speech) as IList;
			int continueIndex = HideMembersForTests || _continueIndex == null ? -1 : (int)_continueIndex.GetValue(speech);

			bool hasPositions = (gaps != null && gaps.Count > 0) || (richTags != null && richTags.Count > 0) || continueIndex >= 0;
			bool canMove = !HideMembersForTests && TokenMembersFound;
			if (!canMove && (hasPositions || HasRecordedPositions(speech)))
			{
				WarnOnce(speech);
				return Outcome.LeftAsWritten;
			}

			string cleanFull = Strip(full, line, ref _fullMap);
			bool sameForms = ReferenceEquals(rich, full) || rich == full;
			string cleanRich = sameForms ? cleanFull : Strip(rich, line, ref _richMap);
			int[] richMap = sameForms ? _fullMap : _richMap;
			if (FaceCueDisplayText.Cleaner != null && speech.CanScroll())
				cleanFull = TypedForm(cleanFull, full.Length, sameForms, ref richMap);

			if (ReferenceEquals(cleanFull, full) && ReferenceEquals(cleanRich, rich)) return Outcome.Unchanged;

			if (gaps != null)
			{
				for (int i = 0; i < gaps.Count; i++)
				{
					SpeechGap gap = gaps[i];
					gap.characterIndex = Moved(_fullMap, gap.characterIndex, full);
					gaps[i] = gap;
				}
			}
			if (richTags != null) MoveRichText(richTags, full);

			if (continueIndex >= 0) _continueIndex.SetValue(speech, Moved(richMap, continueIndex, rich));

			speech.log.fullText = cleanFull;
			speech.log.textWithRichTextTags = cleanRich;
			FixDisplay(speech, gaps, continueIndex >= 0 ? (int)_continueIndex.GetValue(speech) : -1);
			return Outcome.Cleaned;
		}

		private static bool MayHoldTags(string text) => !string.IsNullOrEmpty(text) && text.IndexOf('<') >= 0;




		private static string TypedForm(string cleanFull, int sourceLength, bool sameForms, ref int[] richMap)
		{
			string[] names = KickStarter.dialog != null ? KickStarter.dialog.richTextTags : null;
			if (names == null || cleanFull.IndexOf('<') < 0) return cleanFull;

			_spans.Clear();
			for (int i = 0; i < cleanFull.Length; i++)
			{
				if (cleanFull[i] != '<') continue;
				int length = RichTagAt(cleanFull, i, names);
				if (length <= 0) continue;
				_spans.Add(i);
				_spans.Add(length);
				i += length - 1;
			}
			if (_spans.Count == 0) return cleanFull;

			_typed ??= new FaceCueDisplayEdit();
			_typed.Begin(cleanFull, default);
			for (int s = _spans.Count - 2; s >= 0; s -= 2) _typed.Remove(_spans[s], _spans[s + 1]);
			if (_typedMap.Length < cleanFull.Length + 1) _typedMap = new int[Mathf.NextPowerOfTwo(cleanFull.Length + 1)];
			string typed = _typed.Finish(_typedMap);


			if (sameForms)
			{
				if (_richMap.Length < sourceLength + 1) _richMap = new int[Mathf.NextPowerOfTwo(sourceLength + 1)];
				Array.Copy(_fullMap, _richMap, sourceLength + 1);
				richMap = _richMap;
			}
			for (int k = 0; k <= sourceLength; k++) _fullMap[k] = _typedMap[_fullMap[k]];
			return typed;
		}



		private static int RichTagAt(string text, int i, string[] names)
		{
			bool close = i + 1 < text.Length && text[i + 1] == '/';
			int nameStart = close ? i + 2 : i + 1;
			for (int n = 0; n < names.Length; n++)
			{
				string name = names[n];
				if (string.IsNullOrEmpty(name)) continue;
				bool parameters = name[name.Length - 1] == '=';
				int nameLength = parameters && close ? name.Length - 1 : name.Length;
				if (nameStart + nameLength > text.Length || string.CompareOrdinal(text, nameStart, name, 0, nameLength) != 0) continue;
				int after = nameStart + nameLength;
				if (!close && parameters)
				{
					int end = text.IndexOf('>', after);
					if (end >= after) return end + 1 - i;
					continue;
				}
				if (after < text.Length && text[after] == '>') return after + 1 - i;
			}
			return 0;
		}



		private static bool HasRecordedPositions(Speech speech) =>
			speech.CanScroll() || speech.displayText != speech.log.fullText;

		private static string Strip(string text, FaceCueDisplayLine line, ref int[] map)
		{
			int length = text != null ? text.Length : 0;
			if (map.Length < length + 1) map = new int[Mathf.NextPowerOfTwo(length + 1)];
			line.Text = text;
			return FaceCueDisplayText.CleanMapped(line, map);
		}

		private static int Moved(int[] map, int position, string source)
		{
			int length = source != null ? source.Length : 0;
			if (position < 0) return position;
			return map[Math.Min(position, length)];
		}


		private static void MoveRichText(IList tags, string full)
		{
			for (int i = 0; i < tags.Count; i++)
			{
				object tag = tags[i];
				_richStart.SetValue(tag, Moved(_fullMap, (int)_richStart.GetValue(tag), full));
				_richEnd.SetValue(tag, Moved(_fullMap, (int)_richEnd.GetValue(tag), full));
				tags[i] = tag;
			}
		}




		private static void FixDisplay(Speech speech, List<SpeechGap> gaps, int continueIndex)
		{
			string full = speech.log.fullText;
			bool scrolls = speech.CanScroll();
			if (!scrolls && _displayTextSetter != null)
			{
				int cut = gaps != null && gaps.Count > 0 ? Mathf.Clamp(gaps[0].characterIndex, 0, full.Length) : full.Length;
				_displayTextSetter.Invoke(speech, new object[] { full.Substring(0, cut) });
			}

			SpeechManager manager = KickStarter.speechManager;
			if (manager == null || speech.hasAudio || (scrolls && !manager.scrollingTextFactorsLength)) return;
			float waits = 0f;
			if (gaps != null)
				for (int i = 0; i < gaps.Count; i++)
					if (gaps[i].waitTime > 0f) waits += gaps[i].waitTime;
			float counted = full.Length - waits;
			if (counted < 0f) counted = 0.1f;
			float duration = Mathf.Max(manager.screenTimeFactor * counted, 0.1f);
			speech.TimeRemaining = duration;
			if (!scrolls && continueIndex > 0 && _continueTime != null && full.Length > 0)
				_continueTime.SetValue(speech, duration * ((float)continueIndex / full.Length));
		}


		internal static List<SpeechGap> GapsOf(Speech speech)
		{
			if (speech == null || HideMembersForTests) return null;
			Resolve();
			return _gaps != null ? _gaps.GetValue(speech) as List<SpeechGap> : null;
		}

		private static void Resolve()
		{
			if (_resolved) return;
			_resolved = true;
			Type speech = typeof(Speech);
			_gaps = speech.GetField("speechGaps", Instance);
			_continueIndex = speech.GetField("continueIndex", Instance);
			_continueTime = speech.GetField("continueTime", Instance);
			_richText = speech.GetField("richTextTagInstances", Instance);
			Type tag = _richText != null && _richText.FieldType.IsGenericType ? _richText.FieldType.GetGenericArguments()[0] : null;
			_richStart = tag != null ? tag.GetField("startIndex", Instance) : null;
			_richEnd = tag != null ? tag.GetField("endIndex", Instance) : null;
			if (_gaps != null && _gaps.FieldType != typeof(List<SpeechGap>)) _gaps = null;
			if (_continueIndex != null && _continueIndex.FieldType != typeof(int)) _continueIndex = null;
			if (_continueTime != null && _continueTime.FieldType != typeof(float)) _continueTime = null;
			if (_richStart != null && _richStart.FieldType != typeof(int)) _richStart = null;
			if (_richEnd != null && _richEnd.FieldType != typeof(int)) _richEnd = null;
			PropertyInfo display = speech.GetProperty("displayText", Instance);
			_displayTextSetter = display != null ? display.GetSetMethod(true) : null;
		}

		private static void WarnOnce(Speech speech)
		{
			if (_warned) return;
			_warned = true;
			FaceCueConsole.Warning(
				"Subtitle Left With FaceCue's Tags for Line " + FaceCueConsole.Value(speech.LineID) + ".",
				"This line holds Adventure Creator's own tokens, such as a pause, and this version of Adventure Creator keeps " +
				"their positions where FaceCue can't move them, so the subtitle shows FaceCue's tags as written rather than " +
				"risk pausing in the wrong place. Lines without Adventure Creator tokens are still cleaned. Update FaceCue, " +
				"or keep FaceCue's tags and Adventure Creator's tokens in separate lines.",
				null);
		}

		internal static void ResetForTests()
		{
			_warned = false;
			HideMembersForTests = false;
		}
	}
}
#endif
