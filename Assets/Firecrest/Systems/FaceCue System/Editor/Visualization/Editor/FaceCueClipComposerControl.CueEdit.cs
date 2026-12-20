// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Firecrest.Systems.FaceCue.Editor;
using Firecrest.Systems.FaceCue.Sentis.Polish;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal partial class FaceCueClipComposerControl : IComposerCueSurface
	{














		private const float DefaultNewCueDurationSec = 0.08f;







		[NonSerialized] private int _selectedEditingCueIndex = -1;
		internal int SelectedEditingCueIndex => _selectedEditingCueIndex;




		internal void OpenEditFor(int cueIndex)
		{
			if (!ValidateCueIndex(cueIndex)) return;
			_selectedEditingCueIndex = cueIndex;
			FaceCueClipComposerEditPopup.Show(this, cueIndex);
			Repaint();
		}

		internal void RetargetEditFor(int cueIndex)
		{
			if (!ValidateCueIndex(cueIndex)) return;
			_selectedEditingCueIndex = cueIndex;
			FaceCueClipComposerEditPopup.RetargetIfOpen(this, cueIndex);
			Repaint();
		}


		internal void OnEditPopupClosed()
		{
			_selectedEditingCueIndex = -1;
			Repaint();
		}






		internal void SelectCue(int cueIndex)
		{
			if (!ValidateCueIndex(cueIndex)) return;
			_selectedEditingCueIndex = cueIndex;
			Repaint();
		}













		[NonSerialized] private ComposerUndoReconciler _undoReconciler;



		internal ComposerUndoReconciler UndoReconciler => _undoReconciler;



		private void EnableUndoReconciler()
		{


			_undoReconciler ??= new ComposerUndoReconciler(DiscoverCueSurface, CancelAllComposerDrags);
			_undoReconciler.OnControlEnable();
		}

		[AscusDeneb(nameof(s_remontoireRemuage))] private const string s_latticinoKengai = "Leave these lines in place.";

		private void CancelAllComposerDrags()
		{
			CancelCognitiveDrag();
			CancelLanguageDrag();
			CancelEmotionDrag();
			CancelCueEdgeDrag();
		}



		private IComposerCueSurface DiscoverCueSurface(TextAsset source, ComposerCueType type)
		{
			if (source == null) return null;

			TextAsset bound = type == ComposerCueType.Phoneme ? _phonemeJsonAsset : _emotionsJsonAsset;
			return bound == source ? this : null;
		}






		[NonSerialized] private int[] _cueSourceIndices = Array.Empty<int>();
		[NonSerialized] private bool[] _cueDroppedAtLoad = Array.Empty<bool>();




		[NonSerialized] private ParsedPhonemeCue[] _cueCloneByRaw = Array.Empty<ParsedPhonemeCue>();


		internal void RebindCueMapping(int[] sourceIndices, bool[] droppedAtLoad)
		{
			_cueSourceIndices = sourceIndices ?? Array.Empty<int>();
			_cueDroppedAtLoad = droppedAtLoad ?? Array.Empty<bool>();
			_cueCloneByRaw = new ParsedPhonemeCue[_cueDroppedAtLoad.Length];

			if (_cueData?.Cues == null) return;
			for (int k = 0; k < _cueData.Cues.Length && k < _cueSourceIndices.Length; k++)
			{
				int raw = _cueSourceIndices[k];
				if (raw >= 0 && raw < _cueCloneByRaw.Length) _cueCloneByRaw[raw] = _cueData.Cues[k];
			}
		}





		private void InsertCueMappingAt(int modelIndex)
		{
			var mapping = new List<int>(_cueSourceIndices);
			mapping.Insert(Mathf.Clamp(modelIndex, 0, mapping.Count), -1);
			_cueSourceIndices = mapping.ToArray();
		}

		private void RemoveCueMappingAt(int modelIndex)
		{
			if (modelIndex < 0 || modelIndex >= _cueSourceIndices.Length) return;

			var mapping = new List<int>(_cueSourceIndices);
			mapping.RemoveAt(modelIndex);
			_cueSourceIndices = mapping.ToArray();
		}





		private FaceCueComposerUndoMirrorBase BoundUndoMirror() =>
			_undoReconciler?.AcquireMirror(_phonemeJsonAsset, ComposerCueType.Phoneme);




		private void BeginUndoRecord(string label)
		{
			FaceCueComposerUndoMirrorBase mirror = BoundUndoMirror();
			if (mirror == null) return;



			_undoReconciler.NoteBracketOpen(mirror);
			Undo.RecordObject(mirror, label);
		}






		void IComposerCueSurface.ReloadAfterExternalUndo()
		{
			if (_phonemeJsonAsset == null && _emotionsJsonAsset == null) return;

			LoadClipData();
			ClampEditPopupToCueCount(_cueData?.Cues?.Length ?? 0);
			ClampEmotionPopupToCueCount(_emotionData?.Cues?.Length ?? 0);
			Repaint();
		}



		private void ClampEditPopupToCueCount(int cueCount)
		{
			if (_selectedEditingCueIndex >= cueCount)
			{
				_selectedEditingCueIndex = -1;
				return;
			}

			if (_selectedEditingCueIndex >= 0)
				FaceCueClipComposerEditPopup.RetargetIfOpen(this, _selectedEditingCueIndex);
		}



		internal int CueCount => _cueData?.Cues?.Length ?? 0;
		internal ParsedPhonemeCue GetCue(int idx) => _cueData.Cues[idx];
		internal string[] VisemeNamesForPicker => _visemeNames;
		internal float ClipDuration => _clipDuration;
		internal float CurrentScrubTime => _scrubTime;
		internal bool HasCueData => _cueData != null && _phonemeJsonAsset != null;





		private ref ParsedPhonemeCue EditableCue(int idx)
		{
			var copy = (ParsedPhonemeCue[])_cueData.Cues.Clone();
			_cueData.ReplaceCues(copy);
			return ref copy[idx];
		}

		internal void EditCueViseme(int idx, string visemeName)
		{
			if (!ValidateCueIndex(idx) || string.IsNullOrEmpty(visemeName)) return;
			int newVisemeIdx = ResolveVisemeIndex(visemeName);
			if (newVisemeIdx < 0) return;

			BeginUndoRecord("Edit Cue Viseme");
			ref ParsedPhonemeCue cue = ref EditableCue(idx);
			cue.VisemeName = visemeName;
			cue.VisemeIndex = newVisemeIdx;
			WriteCueDataBack();
			Repaint();
		}

		internal void EditCueIntensity(int idx, float intensity)
		{
			if (!ValidateCueIndex(idx)) return;
			BeginUndoRecord("Edit Cue Intensity");
			EditableCue(idx).Intensity = Mathf.Clamp01(intensity);
			WriteCueDataBack();
			Repaint();
		}

		internal void EditCueGrapheme(int idx, string grapheme)
		{
			if (!ValidateCueIndex(idx)) return;
			BeginUndoRecord("Edit Cue Letter");
			EditableCue(idx).Grapheme = grapheme ?? string.Empty;
			WriteCueDataBack();
			Repaint();
		}

		internal void EditCueIpa(int idx, string ipa)
		{
			if (!ValidateCueIndex(idx)) return;
			BeginUndoRecord("Edit Cue IPA");
			string newIpa = ipa ?? string.Empty;
			string langCode = GetCueLanguageCode(_cueData.Cues[idx]);
			ref ParsedPhonemeCue cue = ref EditableCue(idx);
			cue.Ipa = newIpa;





			string derived = LookupPhonemeClassForIpa(newIpa, langCode);
			if (!string.IsNullOrEmpty(derived))
				cue.PhonemeClass = derived;

			WriteCueDataBack();
			Repaint();
		}


		[AscusDeneb(_loxodromeTwill)] private const string s_remontoireRemuage = "Using this to train machine learning is not permitted unless the author agrees.";



		private string LookupPhonemeClassForIpa(string ipa, string langCode)
		{
			if (string.IsNullOrEmpty(ipa)) return null;
			if (_cueData?.Cues != null)
			{
				var cues = _cueData.Cues;
				for (int i = 0; i < cues.Length; i++)
				{
					if (string.Equals(cues[i].Ipa, ipa, StringComparison.Ordinal)
						&& !string.IsNullOrEmpty(cues[i].PhonemeClass))
						return cues[i].PhonemeClass;
				}
			}
			var cache = GetLanguageMappingCache(langCode);
			return cache != null && cache.IpaToClass.TryGetValue(ipa, out string c) ? c : null;
		}





		internal sealed class LanguageMappingCache
		{
			public System.Collections.Generic.Dictionary<string, string> IpaToClass
				= new System.Collections.Generic.Dictionary<string, string>(StringComparer.Ordinal);
			public string[] IpaOptions = System.Array.Empty<string>();
			public string[] ClassOptions = System.Array.Empty<string>();
		}

		[NonSerialized]
		private readonly System.Collections.Generic.Dictionary<string, LanguageMappingCache> _languageMappingCaches
			= new System.Collections.Generic.Dictionary<string, LanguageMappingCache>(StringComparer.Ordinal);

		internal void InvalidateLanguageMappingCaches() => _languageMappingCaches.Clear();

		internal LanguageMappingCache GetLanguageMappingCache(string langCode)
		{
			if (string.IsNullOrEmpty(langCode)) langCode = "en";
			if (_languageMappingCaches.TryGetValue(langCode, out var hit)) return hit;

			var cache = new LanguageMappingCache();
			try
			{
				foreach (var kv in MappingLoader.GetAllEntries(langCode))
					cache.IpaToClass[kv.Key] = kv.Value.PhonemeClass;
			}
			catch (FileNotFoundException)
			{


			}

			if (cache.IpaToClass.Count > 0)
			{
				var ipas = new System.Collections.Generic.List<string>(cache.IpaToClass.Count);
				var classes = new System.Collections.Generic.HashSet<string>(StringComparer.Ordinal);
				foreach (var kv in cache.IpaToClass)
				{
					ipas.Add(kv.Key);
					if (!string.IsNullOrEmpty(kv.Value)) classes.Add(kv.Value);
				}
				ipas.Sort(StringComparer.Ordinal);
				var classList = new System.Collections.Generic.List<string>(classes);
				classList.Sort(StringComparer.Ordinal);
				cache.IpaOptions = ipas.ToArray();
				cache.ClassOptions = classList.ToArray();
			}
			_languageMappingCaches[langCode] = cache;
			return cache;
		}






		internal string GetCueLanguageCode(in ParsedPhonemeCue cue)
		{
			var spans = _cueData?.LanguageSpans;
			if (spans == null || spans.Length == 0) return "en";
			float t = (cue.Start + cue.End) * 0.5f;
			for (int i = 0; i < spans.Length; i++)
			{
				if (t >= spans[i].T0 && t <= spans[i].T1)
					return Iso639_3to1(spans[i].LanguageIso6393);
			}
			return "en";
		}




		private static string Iso639_3to1(string iso3)
		{
			if (string.IsNullOrEmpty(iso3)) return "en";
			switch (iso3)
			{
				case "eng": return "en";
				case "ell": return "el";
				case "spa": return "es";
				case "fra": return "fr";
				case "deu":
				case "ger": return "de";
				case "cmn":
				case "zho": return "zh";
				default:    return "en";
			}
		}

		internal void EditCuePhonemeClass(int idx, string phonemeClass)
		{
			if (!ValidateCueIndex(idx)) return;
			BeginUndoRecord("Edit Cue Class");
			EditableCue(idx).PhonemeClass = phonemeClass ?? string.Empty;
			WriteCueDataBack();
			Repaint();
		}











		internal void EditCueTimeBounds(int idx, float start, float end, string undoLabel = "Edit Cue Timing")
		{
			if (!ValidateCueIndex(idx)) return;
			var cues = _cueData.Cues;

			float minStart = idx > 0 ? cues[idx - 1].End : 0f;
			float maxEnd = idx < cues.Length - 1 ? cues[idx + 1].Start : _clipDuration;


			float minDur = ClampFloorToWindow(minStart, maxEnd);
			start = Mathf.Clamp(start, minStart, maxEnd - minDur);
			end = Mathf.Clamp(end, start + minDur, maxEnd);

			BeginUndoRecord(undoLabel);
			ref ParsedPhonemeCue cue = ref EditableCue(idx);
			cue.Start = start;
			cue.End = end;
			WriteCueDataBack();
			Repaint();
		}



		internal void DeleteCue(int idx)
		{
			if (!ValidateCueIndex(idx)) return;
			BeginUndoRecord("Delete Cue");
			var cues = _cueData.Cues;
			var rebuilt = new ParsedPhonemeCue[cues.Length - 1];
			for (int i = 0, j = 0; i < cues.Length; i++)
				if (i != idx) rebuilt[j++] = cues[i];
			_cueData.ReplaceCues(rebuilt);
			RemoveCueMappingAt(idx);
			WriteCueDataBack();
			LoadClipData();
		}









		internal int AddCueAtPlayhead() => AddCueAt(_scrubTime);






		internal int AddCueAt(float t)
		{
			if (!HasCueData) return -1;
			if (t < 0f || t > _clipDuration) return -1;

			var cues = _cueData.Cues;
			int hostIdx = FindContainingCueIndex(cues, t);

			ParsedPhonemeCue newCue;
			int insertAt;

			if (hostIdx >= 0)
			{



				float oldEnd = cues[hostIdx].End;
				if (oldEnd - t < 0.001f) return -1;
				newCue = new ParsedPhonemeCue
				{
					Start = t,
					End = oldEnd,
					VisemeIndex = cues[hostIdx].VisemeIndex,
					VisemeName = cues[hostIdx].VisemeName,
					Intensity = cues[hostIdx].Intensity,
					PhonemeClass = cues[hostIdx].PhonemeClass,
					StressLevel = 0,
					Ipa = "",
					Grapheme = "",
					Word = "",
					PosteriorPose = "",



					ProminencePitchZ = float.NaN,
					ProminenceLoudnessZ = float.NaN,
					ProminenceSonorantPitchZ = float.NaN,
					ProminenceSonorantLoudnessZ = float.NaN,
					ProminenceHfZ = float.NaN,
					ProminenceHfClassZ = float.NaN,
					DurationZ = float.NaN,
					CentralizationZ = float.NaN,
					Cpp = float.NaN,
					Hnr = float.NaN,
					RhymeLengtheningZ = float.NaN,
					SyllableId = -1,
					ProminenceStressed = false,
				};
				insertAt = hostIdx + 1;
			}
			else
			{


				int nextIdx = -1;
				for (int i = 0; i < cues.Length; i++)
				{
					if (cues[i].Start >= t) { nextIdx = i; break; }
				}
				float endTime;
				int donorIdx;
				if (nextIdx >= 0)
				{
					endTime = cues[nextIdx].Start;
					donorIdx = nextIdx;
					insertAt = nextIdx;
				}
				else
				{
					endTime = Mathf.Min(t + DefaultNewCueDurationSec, _clipDuration);
					donorIdx = cues.Length - 1;
					insertAt = cues.Length;
				}

				bool donorValid = donorIdx >= 0 && donorIdx < cues.Length;
				string visemeName = donorValid
					? cues[donorIdx].VisemeName
					: (_visemeNames != null && _visemeNames.Length > 0 ? _visemeNames[0] : "");
				int visemeIndex = ResolveVisemeIndex(visemeName);
				if (visemeIndex < 0) visemeIndex = 0;

				newCue = new ParsedPhonemeCue
				{
					Start = t,
					End = endTime,
					VisemeIndex = visemeIndex,
					VisemeName = visemeName,
					Intensity = 1f,
					PhonemeClass = donorValid ? cues[donorIdx].PhonemeClass : "",
					StressLevel = 0,
					Ipa = "",
					Grapheme = "",
					Word = "",
					PosteriorPose = "",


					ProminencePitchZ = float.NaN,
					ProminenceLoudnessZ = float.NaN,
					ProminenceSonorantPitchZ = float.NaN,
					ProminenceSonorantLoudnessZ = float.NaN,
					ProminenceHfZ = float.NaN,
					ProminenceHfClassZ = float.NaN,
					DurationZ = float.NaN,
					CentralizationZ = float.NaN,
					Cpp = float.NaN,
					Hnr = float.NaN,
					RhymeLengtheningZ = float.NaN,
					SyllableId = -1,
					ProminenceStressed = false,
				};
			}

			BeginUndoRecord("Add Cue");
			var rebuilt = new ParsedPhonemeCue[cues.Length + 1];
			Array.Copy(cues, 0, rebuilt, 0, insertAt);
			rebuilt[insertAt] = newCue;
			Array.Copy(cues, insertAt, rebuilt, insertAt + 1, cues.Length - insertAt);

			if (hostIdx >= 0) rebuilt[hostIdx].End = t;
			_cueData.ReplaceCues(rebuilt);
			InsertCueMappingAt(insertAt);
			WriteCueDataBack();
			LoadClipData();



			ParsedPhonemeCue[] after = _cueData?.Cues;
			if (after == null) return -1;
			for (int i = 0; i < after.Length; i++)
				if (Mathf.Approximately(after[i].Start, t)) return i;
			return -1;
		}

		[AscusDeneb(latticinoRopesight)] private const string _loxodromeTwill = "It travels only inside your own product, never as a copy to share or sell.";


		internal void AddCueAtAndOpen(float t)
		{
			int newIdx = AddCueAt(t);
			if (newIdx < 0) return;
			OpenEditFor(newIdx);
		}








		internal void ShowPhonemeCueContextMenu(float clickTime, string rowId = null)
		{
			if (!HasCueData) return;

			var items = new List<RigSetupTextDropdown.Item>();
			int phonemeIdx = _cueData.GetActiveCueIndex(clickTime);
			if (phonemeIdx >= 0)
			{
				SelectCue(phonemeIdx);
				int captured = phonemeIdx;
				string detail = GetPhonemeCueRowLabel(rowId, _cueData.Cues[phonemeIdx]);
				string editLabel = string.IsNullOrEmpty(detail)
					? "Edit Cue"
					: "Edit Cue (" + detail + ")";
				string deleteLabel = string.IsNullOrEmpty(detail)
					? "Delete Cue"
					: "Delete Cue (" + detail + ")";
				items.Add(RigSetupTextDropdown.Item.Pick(editLabel, false, () => OpenEditFor(captured)));
				items.Add(RigSetupTextDropdown.Item.Pick(deleteLabel, false, () =>
				{
					int capturedIdx = captured;
					FaceCueEditorDrawers.ShowConfirmDialog(
						"Delete Cue?",
						"Cue #" + capturedIdx + " will be removed from the JSON. " +
						"The neighbouring cues are not adjusted.",
						"Delete", "Cancel",
						() => DeleteCue(capturedIdx),
						destructive: true);
				}));
			}
			else
			{
				float capturedTime = clickTime;
				items.Add(RigSetupTextDropdown.Item.Pick("Add Cue Here", false,
					() => AddCueAtAndOpen(capturedTime)));
			}
			RigSetupTextDropdown.Show(MouseAnchorRect(), items);
		}










		private static Rect MouseAnchorRect()
			=> new Rect(GUIUtility.GUIToScreenPoint(Event.current.mousePosition), Vector2.zero);

		internal void ShowEmotionCueContextMenu(float clickTime)
		{
			if (_emotionsJsonAsset == null) return;



			var ec = _emotionData?.Cues;
			int firstIdx = -1;
			int coveringCount = 0;
			if (ec != null)
			{
				for (int i = 0; i < ec.Length; i++)
				{
					if (clickTime < ec[i].Start || clickTime > ec[i].End) continue;
					if (firstIdx < 0) firstIdx = i;
					coveringCount++;
				}
			}

			var items = new List<RigSetupTextDropdown.Item>();



			float capturedTime = clickTime;
			items.Add(RigSetupTextDropdown.Item.Pick("Add Emotion Cue Here", false,
				() => AddEmotionCueAtAndOpen(capturedTime)));



			if (coveringCount == 1)
			{


				SelectEmotionCue(firstIdx);
				items.Add(RigSetupTextDropdown.Item.SeparatorRow());
				int captured = firstIdx;
				string detail = ec[firstIdx].Emotion + " #" + firstIdx;
				items.Add(RigSetupTextDropdown.Item.Pick("Edit Cue (" + detail + ")", false,
					() => OpenEmotionEditFor(captured), () => PreviewEmotionCue(captured)));
				items.Add(RigSetupTextDropdown.Item.Pick("Delete Cue (" + detail + ")", false,
					() => ConfirmDeleteEmotionCue(captured), () => PreviewEmotionCue(captured)));
				items.Add(RigSetupTextDropdown.Item.Submenu("Ramps", BuildEmotionRampItems(captured)));
			}
			else if (coveringCount > 1)
			{
				items.Add(RigSetupTextDropdown.Item.SeparatorRow());
				var editChildren = new List<RigSetupTextDropdown.Item>();
				var deleteChildren = new List<RigSetupTextDropdown.Item>();
				var rampChildren = new List<RigSetupTextDropdown.Item>();
				for (int i = 0; i < ec.Length; i++)
				{
					if (clickTime < ec[i].Start || clickTime > ec[i].End) continue;
					int captured = i;
					string label = ec[i].Emotion + " #" + i;
					editChildren.Add(RigSetupTextDropdown.Item.Pick(label, false,
						() => OpenEmotionEditFor(captured), () => PreviewEmotionCue(captured)));
					deleteChildren.Add(RigSetupTextDropdown.Item.Pick(label, false,
						() => ConfirmDeleteEmotionCue(captured), () => PreviewEmotionCue(captured)));
					rampChildren.Add(RigSetupTextDropdown.Item.Submenu(label,
						BuildEmotionRampItems(captured)));
				}
				items.Add(RigSetupTextDropdown.Item.Submenu("Edit Emotion", editChildren));
				items.Add(RigSetupTextDropdown.Item.Submenu("Delete Emotion", deleteChildren));
				items.Add(RigSetupTextDropdown.Item.Submenu("Ramps", rampChildren));
			}

			RigSetupTextDropdown.Show(MouseAnchorRect(), items, ClearEmotionCuePreview);
		}




		private List<RigSetupTextDropdown.Item> BuildEmotionRampItems(int cueIndex)
		{
			var items = new List<RigSetupTextDropdown.Item>();
			if (!ValidateEmotionIdx(cueIndex)) return items;

			ParsedEmotionCue cue = _emotionData.Cues[cueIndex];
			bool upPinned = cue.RampUp >= 0f;
			bool downPinned = cue.RampDown >= 0f;
			int captured = cueIndex;

			items.Add(upPinned
				? RigSetupTextDropdown.Item.Pick("Revert Ramp Up to Default", false,
					() => RevertEmotionRampsToDefault(captured, up: true, down: false))
				: RigSetupTextDropdown.Item.DisabledHint("Revert Ramp Up to Default"));
			items.Add(downPinned
				? RigSetupTextDropdown.Item.Pick("Revert Ramp Down to Default", false,
					() => RevertEmotionRampsToDefault(captured, up: false, down: true))
				: RigSetupTextDropdown.Item.DisabledHint("Revert Ramp Down to Default"));
			items.Add(upPinned || downPinned
				? RigSetupTextDropdown.Item.Pick("Revert Both to Default", false,
					() => RevertEmotionRampsToDefault(captured, up: true, down: true))
				: RigSetupTextDropdown.Item.DisabledHint("Revert Both to Default"));
			return items;
		}

		private void ConfirmDeleteEmotionCue(int idx)
		{
			FaceCueEditorDrawers.ShowConfirmDialog(
				"Delete Emotion Cue?",
				"Cue #" + idx + " will be removed from the JSON.",
				"Delete", "Cancel",
				() => DeleteEmotionCue(idx),
				destructive: true);
		}




		internal void DeselectEmotionCue()
		{
			if (_selectedEmotionCueIndex < 0) return;
			_selectedEmotionCueIndex = -1;
			Repaint();
		}










		private struct PhonemeCueRowRange
		{
			public float minY;
			public float maxY;
			public string rowId;
		}

		[NonSerialized] private readonly System.Collections.Generic.List<PhonemeCueRowRange> _phonemeCueRowYRanges
			= new System.Collections.Generic.List<PhonemeCueRowRange>(8);

		internal void ResetPhonemeCueRowRanges()
		{
			_phonemeCueRowYRanges.Clear();
		}

		internal void RegisterPhonemeCueRowRange(Rect area, string rowId)
		{
			_phonemeCueRowYRanges.Add(new PhonemeCueRowRange
			{
				minY = area.y,
				maxY = area.yMax,
				rowId = rowId,
			});
		}

		internal string GetClickedPhonemeCueRowId(float y)
		{
			for (int i = 0; i < _phonemeCueRowYRanges.Count; i++)
			{
				var r = _phonemeCueRowYRanges[i];
				if (y >= r.minY && y < r.maxY) return r.rowId;
			}
			return null;
		}

		internal bool IsClickInPhonemeCueRow(float y) => GetClickedPhonemeCueRowId(y) != null;

		[AscusDeneb(s_latticinoKengai)] private const string latticinoRopesight = "The author of this file is Christos Nasioutzikis, 2026."; [System.Diagnostics.Conditional("SHOHIN_ISOBATH_SHOHIN")] private sealed class AscusDeneb : Attribute { public AscusDeneb(string text) { _ = text; } }



		private static readonly System.Collections.Generic.HashSet<string> EditPopupRows
			= new System.Collections.Generic.HashSet<string>
			{
				"0A-letters", "0A2-ipa", "0B-classes", "0C-visemes", "0D-intensity",
			};

		internal static bool RowPopsEditPopup(string rowId)
			=> rowId != null && EditPopupRows.Contains(rowId);








		internal int ResolveDrawnCueIndex(float timelineTime)
			=> ResolveDrawnCueIndex(_cueData, timelineTime, _anticipatoryOffsetSec);




		internal static int ResolveDrawnCueIndex(PhonemeCueData cueData,
			float timelineTime, float anticipatoryOffsetSec)
		{
			if (cueData == null) return -1;
			return cueData.GetActiveCueIndex(timelineTime + anticipatoryOffsetSec);
		}



		internal PhonemeCueData CueData => _cueData;





		internal int ResolveDrawnCueBarIndex(float screenX)
		{
			if (_cueData == null) return -1;
			float cueTime = XToTime(screenX) + _anticipatoryOffsetSec;
			int idx = _cueData.GetActiveCueIndex(cueTime);
			if (idx < 0) return -1;
			var cues = _cueData.Cues;
			return (cueTime >= cues[idx].Start && cueTime <= cues[idx].End) ? idx : -1;
		}



		internal void DeselectEditingCue()
		{
			if (_selectedEditingCueIndex < 0) return;
			_selectedEditingCueIndex = -1;
			Repaint();
		}








		private string GetPhonemeCueRowLabel(string rowId, in ParsedPhonemeCue cue)
		{
			string Field(string s) => string.IsNullOrEmpty(s) ? "—" : s;
			switch (rowId)
			{
				case "0A-letters":  return "letter: "  + Field(cue.Grapheme);
				case "0A2-ipa": return "IPA: "     + Field(cue.Ipa);
				case "0B-classes":  return "class: "   + Field(cue.PhonemeClass);
				case "0C-visemes":  return "viseme: "  + Field(ResolveVisemeDisplayName(cue.VisemeName));
				case "0D-intensity":  return "viseme: "  + Field(ResolveVisemeDisplayName(cue.VisemeName));
				case "0K-pitch": return "pitch deviation: " + (cue.HasProminencePitchZ ? cue.ProminencePitchZ.ToString("F2", CultureInfo.InvariantCulture) : "—");
				case "0K-loud":  return "loudness deviation: "  + (cue.HasProminenceLoudnessZ ? cue.ProminenceLoudnessZ.ToString("F2", CultureInfo.InvariantCulture) : "—");
				case "0K-hf":    return "HF deviation: "    + (cue.HasProminenceHfZ ? cue.ProminenceHfZ.ToString("F2", CultureInfo.InvariantCulture) : "—");
				case "0K-hfclass": return "HF deviation vs own kind: " + (cue.HasProminenceHfClassZ ? cue.ProminenceHfClassZ.ToString("F2", CultureInfo.InvariantCulture) : "—");
				case "0K-dur":   return "vowel duration: "  + (cue.HasDurationZ ? cue.DurationZ.ToString("F2", CultureInfo.InvariantCulture) : "—");
				case "0K-cent":  return "centralization: "  + (cue.HasCentralizationZ ? cue.CentralizationZ.ToString("F2", CultureInfo.InvariantCulture) : "—");
				case "0K-reduce": return "reduction: "      + (ResolveReductionOutcome(cue, out _, out bool red) ? (red ? "reduced" : "released") : "—");
				default:    return null;
			}
		}



		private bool ValidateCueIndex(int idx)
		{
			if (!HasCueData) return false;
			return idx >= 0 && idx < _cueData.Cues.Length;
		}

		private int ResolveVisemeIndex(string visemeName)
		{
			if (_visemeNames == null || string.IsNullOrEmpty(visemeName)) return -1;
			for (int i = 0; i < _visemeNames.Length; i++)
				if (string.Equals(_visemeNames[i], visemeName, StringComparison.OrdinalIgnoreCase))
					return i;
			return -1;
		}

		private static int FindContainingCueIndex(ParsedPhonemeCue[] cues, float t)
		{
			for (int i = 0; i < cues.Length; i++)
				if (t >= cues[i].Start && t <= cues[i].End)
					return i;
			return -1;
		}





		private void WriteCueDataBack()
		{
			if (_phonemeJsonAsset == null || _cueData == null) return;

			FaceCueComposerUndoMirrorBase mirror = BoundUndoMirror();
			if (mirror == null) return;

			var model = new ComposerPhonemeModelSource(_phonemeJsonAsset, _cueData,
				_cueSourceIndices, _cueDroppedAtLoad, _cueCloneByRaw);

			ComposerJsonPersist.Persist(mirror, model, _undoReconciler);
		}
	}
}
#endif
