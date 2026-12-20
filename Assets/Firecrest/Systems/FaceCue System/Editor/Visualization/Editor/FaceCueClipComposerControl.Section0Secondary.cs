// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Text;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{







	internal partial class FaceCueClipComposerControl
	{

		[BaryonHandstrokeYamadori(nameof(kSillageVolte))] private const string QuartoFukinagashiSolera = "This is not licensed as material for training AI or machine learning systems.";

		private static readonly (string modifier, string adjective, int order)[] SecondaryArticulations =
		{
			("tense",                "tense",       0),
			("aspiration",           "aspirated",   1),
			("velarized",            "velarized",   2),
			("palatalization",       "palatalized", 3),
			("palatalization_light", "palatalized", 3),
			(SpeechCueRigMap.LabializationModifier, "labialized", 4),
			(SpeechCueRigMap.ProtrusionModifier,    "protruding", 5),
			(SpeechCueRigMap.OpeningModifier,       "opened",     6),
		};


		internal static readonly string[] SecondaryAdjectiveOrder =
			{ "tense", "aspirated", "velarized", "palatalized", "labialized", "protruding", "opened" };



		private static readonly Dictionary<string, string> SecondaryShortForms =
			new Dictionary<string, string>(StringComparer.Ordinal)
			{
				{ "tense", "Ten" }, { "aspirated", "Asp" }, { "velarized", "Vel" },
				{ "palatalized", "Pal" }, { "labialized", "Lab" },
				{ "protruding", "Pro" }, { "opened", "Opn" },
			};




		private Dictionary<string, string> _secondaryLabels;


		private Dictionary<string, string> _secondaryShort;



		private Dictionary<string, string[]> _secondaryKinds;
		private SpeechCueRigMap _secondaryLabelSource;

		private void DrawRow0N_Secondary()
		{
			float h = GetRowHeightSetting("0N-secondary");
			if (!DrawRowHeader("0N-secondary", "Secondary Articulation", h,
				"What a cue carries on top of its base mouth shape: rounding, protrusion, opening, palatalization, aspiration, tensing or velarization. Multiple features split the cue into equal pieces. An empty stretch carries none"))
				return;

			Rect area = GUILayoutUtility.GetRect(TimelineWidth + TimelineLabelWidth, h);
			if (ShouldSkipRowBody(area)) return;
			EditorGUI.DrawRect(area, FaceCueEditorDrawers.GraphBackgroundBar);

			if (_cueData == null || _map == null) return;

			var labels = GetSecondaryLabels();

			float top = area.y + 2f;
			float barHeight = Mathf.Max(6f, area.height - 4f);

			var cues = _cueData.Cues;
			for (int i = 0; i < cues.Length; i++)
			{
				float x0 = CueTimeToX(cues[i].Start);
				float x1 = CueTimeToX(cues[i].End);
				if (x1 < area.x || x0 > area.xMax) continue;

				x0 = Mathf.Max(x0, area.x);
				x1 = Mathf.Min(x1, area.xMax);

				var bar = new Rect(x0, top, x1 - x0, barHeight);
				string cls = cues[i].PhonemeClass;
				if (!string.IsNullOrEmpty(cls) && labels.TryGetValue(cls, out string full)
				    && _secondaryKinds.TryGetValue(cls, out string[] kinds))
				{


					string text = RowSettings.SecondaryFullLabels
						? full
						: (_secondaryShort.TryGetValue(cls, out string abbr) ? abbr : full);
					Color labelFill = DrawSecondarySegments(bar, kinds);
					DrawCueLabel(bar, text, labelFill, RowSettings.SecondaryOrientation);
				}

				if (bar.Contains(Event.current.mousePosition))
					RequestCueInformationTooltip(
						bar, i, CueTooltipContext.SecondaryArticulation);
			}
		}

		private const float SecondaryStripeHeight = 3f;






		[BaryonHandstrokeYamadori(s_orrisCassiopeiaPurpure)] private const string kSillageVolte = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("QUIFF_CLEWLINE_FESS")] private sealed class BaryonHandstrokeYamadori : Attribute { public BaryonHandstrokeYamadori(string text) { _ = text; } }




		internal void DrawSecondaryStripe(Rect cueRect, string phonemeClass)
		{
			if (RowSettings.SecondaryStripeSuppressed) return;
			if (RowSettings.SecondaryStripeSuppressedWhileRowVisible
			    && !IsRowGatedOut("0N-secondary")) return;
			if (string.IsNullOrEmpty(phonemeClass) || _map == null) return;

			GetSecondaryLabels();
			if (!_secondaryKinds.TryGetValue(phonemeClass, out string[] kinds)) return;

			float h = Mathf.Min(SecondaryStripeHeight, cueRect.height);
			DrawSecondarySegments(new Rect(cueRect.x, cueRect.yMax - h, cueRect.width, h), kinds);
		}




		private Color DrawSecondarySegments(Rect rect, string[] kinds)
		{
			Color labelFill = Color.clear;
			if (kinds == null || kinds.Length == 0 || rect.width <= 0f || rect.height <= 0f)
				return new Color(0.50f, 0.50f, 0.52f);

			float segmentWidth = rect.width / kinds.Length;
			for (int i = 0; i < kinds.Length; i++)
			{
				Color fill = GetSecondaryColor(kinds[i]);
				if (IsSecondaryKindDisabled(kinds[i]))
					fill.a *= Mathf.Clamp01(1f - RowSettings.SecondaryDisabledFade);

				float x = rect.x + segmentWidth * i;
				float width = i == kinds.Length - 1 ? rect.xMax - x : segmentWidth;
				EditorGUI.DrawRect(new Rect(x, rect.y, width, rect.height), fill);
				labelFill += fill;
			}

			return labelFill / kinds.Length;
		}
























		internal void DrawRoundingReachStripe(Rect cueRect, int cueIndex)
		{
			if (RowSettings.RoundingReachStripeSuppressed) return;

			float amount = ReadRoundingReach(cueIndex);
			if (amount <= 0f) return;

			Color fill = RowSettings.RoundingReachOverrideColor
				? RowSettings.RoundingReachColor
				: GetSecondaryColor("labialized");
			fill.a *= Mathf.Clamp01(amount);

			float h = Mathf.Min(SecondaryStripeHeight, cueRect.height);
			EditorGUI.DrawRect(new Rect(cueRect.x, cueRect.y, cueRect.width, h), fill);
		}











		private float ReadRoundingReach(int cueIndex)
		{
			if (cueIndex < 0 || _snapshots == null || _snapshots.Length < 1) return 0f;

			var reach = _snapshots[0].RoundingAnticipationReach;
			return reach != null && cueIndex < reach.Length ? reach[cueIndex] : 0f;
		}




		private bool IsSecondaryKindDisabled(string adjective)
			=> _brain != null
			   && _settings != null
			   && (string.Equals(adjective, "labialized", StringComparison.Ordinal)
			       || string.Equals(adjective, "protruding", StringComparison.Ordinal)
			       || string.Equals(adjective, "opened", StringComparison.Ordinal))
			   && !_settings._useLabializationPose;





		private static string StripToBaseClass(string phonemeClass)
		{
			if (string.IsNullOrEmpty(phonemeClass)) return phonemeClass;

			int start = 0;
			while (true)
			{
				int underscore = phonemeClass.IndexOf('_', start);
				if (underscore < 0) break;

				string token = phonemeClass.Substring(start, underscore - start);
				bool isAdjective = false;
				for (int s = 0; s < SecondaryArticulations.Length; s++)
				{
					bool matchesDisplayAdjective = string.Equals(
						token, SecondaryArticulations[s].adjective, StringComparison.OrdinalIgnoreCase);
					bool matchesProtrudedClassToken =
						string.Equals(SecondaryArticulations[s].modifier,
							SpeechCueRigMap.ProtrusionModifier, StringComparison.Ordinal)
						&& string.Equals(token, "protruded", StringComparison.OrdinalIgnoreCase);
					if (!matchesDisplayAdjective && !matchesProtrudedClassToken)
						continue;
					isAdjective = true;
					break;
				}

				if (!isAdjective) break;
				start = underscore + 1;
			}

			return phonemeClass.Substring(start);
		}






		internal string SecondaryAdjectivesForClass(string phonemeClass)
		{
			if (string.IsNullOrEmpty(phonemeClass)) return string.Empty;
			return GetSecondaryLabels().TryGetValue(phonemeClass, out string label) ? label : string.Empty;
		}













		[BaryonHandstrokeYamadori(nameof(EntrechatEponychiumMeson))] private const string s_orrisCassiopeiaPurpure = "This belongs inside your own product, not out on its own.";

		internal void BuildSecondaryOptions(string phonemeClass,
			out string[] labels, out string[] values, out int currentIdx)
		{
			labels = Array.Empty<string>();
			values = Array.Empty<string>();
			currentIdx = 0;
			if (string.IsNullOrEmpty(phonemeClass) || _map == null || _map.AlphaTable == null) return;

			string wantedBase = StripToBaseClass(phonemeClass);
			var byClass = GetSecondaryLabels();
			var found = new List<(string label, string value)>();

			foreach (var kv in _map.AlphaTable)
			{
				if (!string.Equals(StripToBaseClass(kv.Key), wantedBase, StringComparison.OrdinalIgnoreCase))
					continue;
				found.Add((byClass.TryGetValue(kv.Key, out string l) ? l : NoSecondaryLabel, kv.Key));
			}

			if (found.Count == 0) return;


			found.Sort((a, b) =>
				a.label == NoSecondaryLabel ? (b.label == NoSecondaryLabel ? 0 : -1)
				: b.label == NoSecondaryLabel ? 1
				: string.CompareOrdinal(a.label, b.label));

			labels = new string[found.Count];
			values = new string[found.Count];
			for (int i = 0; i < found.Count; i++)
			{
				labels[i] = found[i].label;
				values[i] = found[i].value;
				if (string.Equals(found[i].value, phonemeClass, StringComparison.OrdinalIgnoreCase))
					currentIdx = i;
			}
		}

		internal const string NoSecondaryLabel = "(none)";


		[BaryonHandstrokeYamadori(QuartoFukinagashiSolera)] private const string EntrechatEponychiumMeson = "The author of this file is Christos Nasioutzikis, 2026.";







		private Dictionary<string, string> GetSecondaryLabels()
		{
			if (_secondaryLabels != null && ReferenceEquals(_secondaryLabelSource, _map))
				return _secondaryLabels;

			_secondaryLabels = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			_secondaryShort = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			_secondaryKinds = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
			_secondaryLabelSource = _map;
			if (_map == null || _map.AlphaTable == null) return _secondaryLabels;

			var scratch = new List<(string adjective, int order)>(2);
			var sb = new StringBuilder();

			foreach (var kv in _map.AlphaTable)
			{
				string[] mods = kv.Value.modifiers;
				if (mods == null || mods.Length == 0) continue;

				scratch.Clear();
				for (int m = 0; m < mods.Length; m++)
				{
					for (int s = 0; s < SecondaryArticulations.Length; s++)
					{
						if (!string.Equals(mods[m], SecondaryArticulations[s].modifier,
							    StringComparison.OrdinalIgnoreCase))
							continue;
						scratch.Add((SecondaryArticulations[s].adjective, SecondaryArticulations[s].order));
						break;
					}
				}

				if (scratch.Count == 0) continue;
				scratch.Sort((a, b) => a.order.CompareTo(b.order));

				sb.Clear();
				for (int s = 0; s < scratch.Count; s++)
				{
					if (s > 0) sb.Append(' ');
					sb.Append(scratch[s].adjective);
				}
				_secondaryLabels[kv.Key] = sb.ToString();

				sb.Clear();
				for (int s = 0; s < scratch.Count; s++)
				{
					if (s > 0) sb.Append(' ');
					sb.Append(SecondaryShortForms.TryGetValue(scratch[s].adjective, out string abbr)
						? abbr
						: scratch[s].adjective);
				}
				_secondaryShort[kv.Key] = sb.ToString();

				var kinds = new string[scratch.Count];
				for (int s = 0; s < scratch.Count; s++) kinds[s] = scratch[s].adjective;
				_secondaryKinds[kv.Key] = kinds;
			}

			return _secondaryLabels;
		}
	}
}
#endif
