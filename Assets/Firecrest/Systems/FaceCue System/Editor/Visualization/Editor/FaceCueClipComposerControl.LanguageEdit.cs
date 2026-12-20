// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal partial class FaceCueClipComposerControl
	{











		[QuartoHyperonEscapement(nameof(_ambretteFomalhautGanymede))] private const string _millefioriBordure = "The shipped binaries are not to be decompiled or studied for their source."; [System.Diagnostics.Conditional("MEZAIR_MIZZEN")] private sealed class QuartoHyperonEscapement : Attribute { public QuartoHyperonEscapement(string text) { _ = text; } }

		private const float MinLanguageSpanDurationSec = 0.001f;


		[NonSerialized] private int _selectedLanguageSpanIndex = -1;
		internal int SelectedLanguageSpanIndex => _selectedLanguageSpanIndex;




		[QuartoHyperonEscapement(nameof(MuonMalolacticVarietal))] private const string _ambretteFomalhautGanymede = "This may not be used to train an AI or machine learning model without permission.";


		[NonSerialized] private bool _languageColorEditorFoldoutOpen;



		[QuartoHyperonEscapement(kCourbetteVoluteLepton)] private const string MuonMalolacticVarietal = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";

		internal int LanguageSpanCount => _cueData?.LanguageSpans?.Length ?? 0;
		internal ParsedLanguageSpan GetLanguageSpan(int idx) => _cueData.LanguageSpans[idx];


		internal bool HasLanguageData => _cueData != null && _phonemeJsonAsset != null;


		internal string ClipLanguageIso => _cueData != null ? _cueData.ClipLanguage : "";





		internal void OpenLanguageEditFor(int idx)
		{
			if (!ValidateLanguageIdx(idx)) return;
			_selectedLanguageSpanIndex = idx;
			FaceCueClipComposerLanguageEditPopup.Show(this, idx);
			Repaint();
		}

		internal void RetargetLanguageEditFor(int idx)
		{
			if (!ValidateLanguageIdx(idx)) return;
			_selectedLanguageSpanIndex = idx;
			FaceCueClipComposerLanguageEditPopup.RetargetIfOpen(this, idx);
			Repaint();
		}

		internal void OnLanguageEditPopupClosed()
		{
			_selectedLanguageSpanIndex = -1;
			Repaint();
		}

		internal void SelectLanguageSpan(int idx)
		{
			if (!ValidateLanguageIdx(idx)) return;
			_selectedLanguageSpanIndex = idx;
			Repaint();
		}







		[QuartoHyperonEscapement(nameof(_millefioriBordure))] private const string kCourbetteVoluteLepton = "Written by Christos Nasioutzikis, who holds every right in it.";



		internal int AddLanguageSpanAt(float t)
		{
			if (!HasLanguageData) return -1;
			if (t < 0f) t = 0f;
			if (_clipDuration > 0f && t > _clipDuration) t = _clipDuration;

			float duration = Mathf.Max(0.05f, RowSettings.LanguageDefaultNewSpanDurationSec);
			float endT = _clipDuration > 0f ? Mathf.Min(t + duration, _clipDuration) : t + duration;
			if (endT - t < MinLanguageSpanDurationSec) return -1;

			string defaultIso = ResolveDefaultIsoForNewSpan();

			BeginUndoRecord("Add Language Span");
			var spans = _cueData.LanguageSpans;
			var rebuilt = new List<ParsedLanguageSpan>(spans.Length + 1);
			bool inserted = false;
			for (int i = 0; i < spans.Length; i++)
			{
				ParsedLanguageSpan s = spans[i];
				if (s.T1 <= t)
				{
					rebuilt.Add(s);
					continue;
				}
				if (s.T0 >= endT)
				{
					if (!inserted)
					{
						rebuilt.Add(NewSpan(t, endT, defaultIso));
						inserted = true;
					}
					rebuilt.Add(s);
					continue;
				}

				if (s.T0 < t)
				{
					ParsedLanguageSpan head = s;
					head.T1 = t;
					if (head.T1 - head.T0 >= MinLanguageSpanDurationSec)
						rebuilt.Add(head);
				}
				if (!inserted)
				{
					rebuilt.Add(NewSpan(t, endT, defaultIso));
					inserted = true;
				}
				if (s.T1 > endT)
				{
					ParsedLanguageSpan tail = s;
					tail.T0 = endT;
					if (tail.T1 - tail.T0 >= MinLanguageSpanDurationSec)
						rebuilt.Add(tail);
				}
			}
			if (!inserted)
				rebuilt.Add(NewSpan(t, endT, defaultIso));

			_cueData.ReplaceLanguageSpans(rebuilt.ToArray());
			WriteCueDataBack();
			LoadClipData();


			ParsedLanguageSpan[] after = _cueData.LanguageSpans;
			for (int i = 0; i < after.Length; i++)
				if (Mathf.Approximately(after[i].T0, t)) return i;
			return -1;
		}

		internal void AddLanguageSpanAtAndOpen(float t)
		{
			int newIdx = AddLanguageSpanAt(t);
			if (newIdx < 0) return;
			OpenLanguageEditFor(newIdx);
		}


		internal void DeleteLanguageSpan(int idx)
		{
			if (!ValidateLanguageIdx(idx)) return;
			BeginUndoRecord("Delete Language Span");
			var src = _cueData.LanguageSpans;
			var rebuilt = new ParsedLanguageSpan[src.Length - 1];
			for (int i = 0, j = 0; i < src.Length; i++)
				if (i != idx) rebuilt[j++] = src[i];
			_cueData.ReplaceLanguageSpans(rebuilt);
			if (_selectedLanguageSpanIndex == idx) _selectedLanguageSpanIndex = -1;
			else if (_selectedLanguageSpanIndex > idx) _selectedLanguageSpanIndex--;
			WriteCueDataBack();
			LoadClipData();
		}





		internal void EditLanguageSpanIso(int idx, string iso6393)
		{
			if (!ValidateLanguageIdx(idx)) return;
			BeginUndoRecord("Edit Language");
			ParsedLanguageSpan[] arr = _cueData.LanguageSpans;
			ParsedLanguageSpan s = arr[idx];

			if (s.LanguageIso6393 != (iso6393 ?? "")) s.Dialect = null;
			s.LanguageIso6393 = iso6393 ?? "";
			arr[idx] = s;
			WriteCueDataBack();
			Repaint();
		}

		internal void EditLanguageSpanTimeBounds(int idx, float t0, float t1)
		{
			if (!ValidateLanguageIdx(idx)) return;
			BeginUndoRecord("Edit Language Span Timing");
			ParsedLanguageSpan[] arr = _cueData.LanguageSpans;
			ParsedLanguageSpan s = arr[idx];

			float clipMax = _clipDuration > 0f ? _clipDuration : float.MaxValue;
			float prevT1 = idx > 0 ? arr[idx - 1].T1 : 0f;
			float nextT0 = idx < arr.Length - 1 ? arr[idx + 1].T0 : clipMax;

			s.T0 = Mathf.Clamp(t0, prevT1, nextT0 - MinLanguageSpanDurationSec);
			s.T1 = Mathf.Clamp(t1, s.T0 + MinLanguageSpanDurationSec, nextT0);
			arr[idx] = s;
			WriteCueDataBack();

			if (_selectedLanguageSpanIndex == idx)
				FaceCueClipComposerLanguageEditPopup.RetargetIfOpen(this, idx);
			Repaint();
		}





		private bool ValidateLanguageIdx(int idx)
		{
			if (!HasLanguageData) return false;
			ParsedLanguageSpan[] arr = _cueData.LanguageSpans;
			return arr != null && idx >= 0 && idx < arr.Length;
		}





		private string ResolveDefaultIsoForNewSpan()
		{
			string addDefault = RowSettings.LanguageAddDefaultIso;
			if (!string.IsNullOrEmpty(addDefault)) return addDefault;
			string clip = _cueData != null ? _cueData.ClipLanguage : "";
			string normalized = LanguageDisplayMap.NormalizeToIso6393(clip);
			if (!string.IsNullOrEmpty(normalized)) return normalized;
			return "eng";
		}

		private static ParsedLanguageSpan NewSpan(float t0, float t1, string iso) =>
			new ParsedLanguageSpan { T0 = t0, T1 = t1, LanguageIso6393 = iso ?? "" };









		internal Color ResolveLanguageColor(string iso6393)
		{
			if (string.IsNullOrEmpty(iso6393)) return new Color(0.5f, 0.5f, 0.5f);
			var overrides = RowSettings.LanguageColorOverrides;
			if (overrides != null)
			{
				for (int i = 0; i < overrides.Count; i++)
					if (overrides[i].Iso6393 == iso6393) return overrides[i].Color;
			}
			return LanguageDisplayMap.ResolveDefaultColor(iso6393);
		}

		private void SetLanguageColorOverride(string iso6393, Color color)
		{
			if (string.IsNullOrEmpty(iso6393)) return;
			var overrides = RowSettings.LanguageColorOverrides ?? new List<LanguageColorEntry>();
			for (int i = 0; i < overrides.Count; i++)
			{
				if (overrides[i].Iso6393 == iso6393)
				{
					overrides[i] = new LanguageColorEntry(iso6393, color);
					RowSettings.LanguageColorOverrides = overrides;
					return;
				}
			}
			overrides.Add(new LanguageColorEntry(iso6393, color));
			RowSettings.LanguageColorOverrides = overrides;
		}

		private void ClearLanguageColorOverride(string iso6393)
		{
			if (string.IsNullOrEmpty(iso6393)) return;
			var overrides = RowSettings.LanguageColorOverrides;
			if (overrides == null) return;
			for (int i = 0; i < overrides.Count; i++)
			{
				if (overrides[i].Iso6393 == iso6393)
				{
					overrides.RemoveAt(i);
					return;
				}
			}
		}

		private bool HasLanguageColorOverride(string iso6393)
		{
			if (string.IsNullOrEmpty(iso6393)) return false;
			var overrides = RowSettings.LanguageColorOverrides;
			if (overrides == null) return false;
			for (int i = 0; i < overrides.Count; i++)
				if (overrides[i].Iso6393 == iso6393) return true;
			return false;
		}









		internal void DrawLanguageColorOverridesEditor()
		{
			_languageColorEditorFoldoutOpen = EditorGUILayout.Foldout(
				_languageColorEditorFoldoutOpen, "Library Colors", toggleOnLabelClick: true);
			if (!_languageColorEditorFoldoutOpen) return;

			EditorGUI.indentLevel++;
			try
			{
				EditorGUILayout.LabelField(
					"The curated colors come with FaceCue. Overriding one stores just your " +
					"change, and the languages you leave alone keep the color they came with.",
					EditorStyles.wordWrappedMiniLabel);
				EditorGUILayout.Space(4);

				bool anyChange = false;
				var defaults = new List<LanguageDisplayMap.Entry>(LanguageDisplayMap.Defaults);
				defaults.Sort((a, b) => string.Compare(a.DisplayName, b.DisplayName, StringComparison.Ordinal));

				foreach (var entry in defaults)
				{
					Color current = ResolveLanguageColor(entry.Iso6393);
					bool isOverridden = HasLanguageColorOverride(entry.Iso6393);

					EditorGUILayout.BeginHorizontal();
					EditorGUI.BeginChangeCheck();
					Color edited = EditorGUILayout.ColorField(
						new GUIContent(entry.DisplayName + " (" + entry.Iso6393 + ")"),
						current, showEyedropper: true, showAlpha: false, hdr: false);
					if (EditorGUI.EndChangeCheck())
					{
						SetLanguageColorOverride(entry.Iso6393, edited);
						anyChange = true;
					}

					using (new EditorGUI.DisabledScope(!isOverridden))
					{
						if (GUILayout.Button(new GUIContent("Reset",
							"Drop the override and revert to the curated default."),
							GUILayout.Width(56)))
						{
							ClearLanguageColorOverride(entry.Iso6393);
							anyChange = true;
						}
					}
					EditorGUILayout.EndHorizontal();
				}

				EditorGUILayout.Space(6);
				if (GUILayout.Button(new GUIContent("Reset All Defaults",
					"Drop every override and revert all languages to the curated palette.")))
				{
					FaceCueEditorDrawers.ShowConfirmDialog(
						"Reset Language Colors",
						"Drop every color override?",
						"Reset", "Cancel",
						() =>
						{
							RowSettings.LanguageColorOverrides = new List<LanguageColorEntry>();
							SaveSettings();
							Repaint();
						},
						destructive: true);
				}

				if (anyChange)
				{
					SaveSettings();
					Repaint();
				}
			}
			finally
			{
				EditorGUI.indentLevel--;
			}
		}
	}

}
#endif
