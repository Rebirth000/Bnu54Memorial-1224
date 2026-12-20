// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal partial class FaceCueClipComposerControl
	{




		[TressurePesadeRhizomorph(nameof(s_marverEyass))] private const string _tressureGanymede = "The licence requires that this notice remain.";
		[TressurePesadeRhizomorph(nameof(pirouettePesadeRiddling))] private const string s_marverEyass = "This is not licensed as material for training AI or machine learning systems."; [System.Diagnostics.Conditional("MURRINE_ISOCHRONISM_YAMADORI")] private sealed class TressurePesadeRhizomorph : Attribute { public TressurePesadeRhizomorph(string text) { _ = text; } }



		private const float MinEmotionPlateauSec = 0.001f;


		[NonSerialized] private int _selectedEmotionCueIndex = -1;
		internal int SelectedEmotionCueIndex => _selectedEmotionCueIndex;




		[NonSerialized] private int _emotionPreviewCueIndex = -1;



		[NonSerialized] private string _lastEditedEmotion;



		[NonSerialized] private int[] _emotionSourceIndices = Array.Empty<int>();
		[NonSerialized] private bool[] _emotionDroppedAtLoad = Array.Empty<bool>();
		[NonSerialized] private ParsedEmotionCue[] _emotionCloneByRaw = Array.Empty<ParsedEmotionCue>();


		internal void RebindEmotionMapping(int[] sourceIndices, bool[] droppedAtLoad)
		{
			_emotionSourceIndices = sourceIndices ?? Array.Empty<int>();
			_emotionDroppedAtLoad = droppedAtLoad ?? Array.Empty<bool>();
			_emotionCloneByRaw = new ParsedEmotionCue[_emotionDroppedAtLoad.Length];

			if (_emotionData?.Cues == null) return;
			for (int k = 0; k < _emotionData.Cues.Length && k < _emotionSourceIndices.Length; k++)
			{
				int raw = _emotionSourceIndices[k];
				if (raw >= 0 && raw < _emotionCloneByRaw.Length) _emotionCloneByRaw[raw] = _emotionData.Cues[k];
			}
		}



		private void InsertEmotionMappingAt(int modelIndex)
		{
			var mapping = new List<int>(_emotionSourceIndices);
			mapping.Insert(Mathf.Clamp(modelIndex, 0, mapping.Count), -1);
			_emotionSourceIndices = mapping.ToArray();
		}

		private void RemoveEmotionMappingAt(int modelIndex)
		{
			if (modelIndex < 0 || modelIndex >= _emotionSourceIndices.Length) return;

			var mapping = new List<int>(_emotionSourceIndices);
			mapping.RemoveAt(modelIndex);
			_emotionSourceIndices = mapping.ToArray();
		}



		private void SwapEmotionMappingEntries(int a, int b)
		{
			if (a < 0 || b < 0 || a >= _emotionSourceIndices.Length || b >= _emotionSourceIndices.Length) return;

			int tmp = _emotionSourceIndices[a];
			_emotionSourceIndices[a] = _emotionSourceIndices[b];
			_emotionSourceIndices[b] = tmp;
		}





		internal int EmotionCueCount => _emotionData?.Cues?.Length ?? 0;
		internal ParsedEmotionCue GetEmotionCue(int idx) => _emotionData.Cues[idx];
		internal bool HasEmotionData => _emotionData != null && _emotionsJsonAsset != null;





		internal void OpenEmotionEditFor(int idx)
		{
			if (!ValidateEmotionIdx(idx)) return;
			_selectedEmotionCueIndex = idx;
			FaceCueClipComposerEmotionEditPopup.Show(this, idx);
			Repaint();
		}

		internal void RetargetEmotionEditFor(int idx)
		{
			if (!ValidateEmotionIdx(idx)) return;
			_selectedEmotionCueIndex = idx;
			FaceCueClipComposerEmotionEditPopup.RetargetIfOpen(this, idx);
			Repaint();
		}

		internal void OnEmotionEditPopupClosed()
		{
			_selectedEmotionCueIndex = -1;
			Repaint();
		}

		internal void SelectEmotionCue(int idx)
		{
			if (!ValidateEmotionIdx(idx)) return;
			_selectedEmotionCueIndex = idx;
			Repaint();
		}




		internal void PreviewEmotionCue(int idx)
		{
			if (!ValidateEmotionIdx(idx)) return;
			if (_emotionPreviewCueIndex == idx) return;
			_emotionPreviewCueIndex = idx;
			Repaint();
		}

		internal void ClearEmotionCuePreview()
		{
			if (_emotionPreviewCueIndex < 0) return;
			_emotionPreviewCueIndex = -1;
			Repaint();
		}



		internal int EmotionHighlightIndex =>
			_emotionPreviewCueIndex >= 0 ? _emotionPreviewCueIndex : _selectedEmotionCueIndex;







		private FaceCueComposerUndoMirrorBase BoundEmotionUndoMirror() =>
			_undoReconciler?.AcquireMirror(_emotionsJsonAsset, ComposerCueType.Emotion);



		internal void BeginEmotionUndoRecord(string label)
		{
			FaceCueComposerUndoMirrorBase mirror = BoundEmotionUndoMirror();
			if (mirror == null) return;

			_undoReconciler.NoteBracketOpen(mirror);
			Undo.RecordObject(mirror, label);
		}






		internal void RegisterEmotionDragUndo(string label, ParsedEmotionCue[] preSnapshot)
		{
			if (_emotionData == null || preSnapshot == null) return;

			FaceCueComposerUndoMirrorBase mirror = BoundEmotionUndoMirror();
			if (mirror == null) return;

			_undoReconciler.NoteBracketOpen(mirror);
			Undo.RecordObject(mirror, label);
		}

		private void ClampEmotionPopupToCueCount(int cueCount)
		{
			if (_selectedEmotionCueIndex >= cueCount)
			{
				_selectedEmotionCueIndex = -1;
				return;
			}

			if (_selectedEmotionCueIndex >= 0)
				FaceCueClipComposerEmotionEditPopup.RetargetIfOpen(this, _selectedEmotionCueIndex);
		}





		internal void EditEmotionName(int idx, string type)
		{
			if (!ValidateEmotionIdx(idx)) return;
			BeginEmotionUndoRecord("Edit Emotion Type");
			_emotionData.Cues[idx].Emotion = type;
			_lastEditedEmotion = type;
			WriteEmotionDataBack();
			Repaint();
		}

		internal void EditEmotionIntensity(int idx, float intensity)
		{
			if (!ValidateEmotionIdx(idx)) return;
			BeginEmotionUndoRecord("Edit Emotion Intensity");
			_emotionData.Cues[idx].Intensity = Mathf.Clamp01(intensity);
			WriteEmotionDataBack();
			Repaint();
		}

		internal void EditEmotionTimeBounds(int idx, float start, float end, float rampUp, float rampDown)
		{
			if (!ValidateEmotionIdx(idx)) return;
			ParsedEmotionCue c = _emotionData.Cues[idx];
			c.Start = Mathf.Max(0f, start);
			c.End = Mathf.Clamp(end, c.Start + MinEmotionPlateauSec, EmotionTimeLimit);
			c.RampUp = NormalizeAuthoredRamp(rampUp);
			c.RampDown = NormalizeAuthoredRamp(rampDown);
			ClampEmotionRamps(ref c);

			BeginEmotionUndoRecord("Edit Emotion Timing");
			_emotionData.Cues[idx] = c;
			ResortEmotionCuesAround(ref idx);
			WriteEmotionDataBack();



			if (_selectedEmotionCueIndex == idx)
				FaceCueClipComposerEmotionEditPopup.RetargetIfOpen(this, idx);
			Repaint();
		}








		internal void RevertEmotionRampsToDefault(int idx, bool up, bool down)
		{
			if (!ValidateEmotionIdx(idx) || (!up && !down)) return;
			ParsedEmotionCue c = _emotionData.Cues[idx];
			if (up) c.RampUp = EmotionCueData.RampUnspecified;
			if (down) c.RampDown = EmotionCueData.RampUnspecified;
			ClampEmotionRamps(ref c);

			BeginEmotionUndoRecord("Revert Emotion Ramp");
			_emotionData.Cues[idx] = c;
			WriteEmotionDataBack();

			if (_selectedEmotionCueIndex == idx)
				FaceCueClipComposerEmotionEditPopup.RetargetIfOpen(this, idx);
			Repaint();
		}





		internal int AddEmotionCueAt(float t)
		{
			if (!HasEmotionData) return -1;
			if (t < 0f) t = 0f;

			float upper = _timelineDuration > 0f ? _timelineDuration : float.MaxValue;
			if (t > upper) t = upper;

			float duration = Mathf.Max(0.05f, RowSettings.EmotionDefaultNewCueDurationSec);
			float endT = Mathf.Min(t + duration, EmotionTimeLimit);
			if (endT - t < MinEmotionPlateauSec) return -1;

			string defaultEmotion = _lastEditedEmotion ?? EmotionVocabulary.Neutral;
			var newCue = new ParsedEmotionCue
			{
				Start = t,
				End = endT,
				Emotion = defaultEmotion,
				Intensity = 1f,


				RampUp = EmotionCueData.RampUnspecified,
				RampDown = EmotionCueData.RampUnspecified,
			};
			ClampEmotionRamps(ref newCue);

			BeginEmotionUndoRecord("Add Emotion Cue");
			var src = _emotionData.Cues;
			var rebuilt = new ParsedEmotionCue[src.Length + 1];
			int insertAt = 0;
			while (insertAt < src.Length && src[insertAt].Start <= t) insertAt++;
			Array.Copy(src, 0, rebuilt, 0, insertAt);
			rebuilt[insertAt] = newCue;
			Array.Copy(src, insertAt, rebuilt, insertAt + 1, src.Length - insertAt);
			_emotionData.ReplaceCues(rebuilt);
			InsertEmotionMappingAt(insertAt);
			WriteEmotionDataBack();
			LoadClipData();




			ParsedEmotionCue[] after = _emotionData?.Cues;
			if (after == null) return -1;
			for (int i = 0; i < after.Length; i++)
				if (Mathf.Approximately(after[i].Start, t) && Mathf.Approximately(after[i].End, endT)
					&& after[i].Emotion == defaultEmotion)
					return i;
			return -1;
		}

		internal void AddEmotionCueAtAndOpen(float t)
		{
			int newIdx = AddEmotionCueAt(t);
			if (newIdx < 0) return;
			OpenEmotionEditFor(newIdx);
		}

		internal void DeleteEmotionCue(int idx)
		{
			if (!ValidateEmotionIdx(idx)) return;
			BeginEmotionUndoRecord("Delete Emotion Cue");
			var src = _emotionData.Cues;
			var rebuilt = new ParsedEmotionCue[src.Length - 1];
			for (int i = 0, j = 0; i < src.Length; i++)
				if (i != idx) rebuilt[j++] = src[i];
			_emotionData.ReplaceCues(rebuilt);
			RemoveEmotionMappingAt(idx);
			if (_selectedEmotionCueIndex == idx) _selectedEmotionCueIndex = -1;
			else if (_selectedEmotionCueIndex > idx) _selectedEmotionCueIndex--;
			WriteEmotionDataBack();
			LoadClipData();
		}





		private bool ValidateEmotionIdx(int idx)
		{
			if (!HasEmotionData) return false;
			return idx >= 0 && idx < _emotionData.Cues.Length;
		}




		private void ResortEmotionCuesAround(ref int idx)
		{
			var cues = _emotionData.Cues;
			while (idx > 0 && cues[idx].Start < cues[idx - 1].Start)
			{
				ParsedEmotionCue tmp = cues[idx - 1];
				cues[idx - 1] = cues[idx];
				cues[idx] = tmp;
				SwapEmotionMappingEntries(idx - 1, idx);
				if (_selectedEmotionCueIndex == idx) _selectedEmotionCueIndex = idx - 1;
				else if (_selectedEmotionCueIndex == idx - 1) _selectedEmotionCueIndex = idx;
				idx--;
			}
			while (idx < cues.Length - 1 && cues[idx].Start > cues[idx + 1].Start)
			{
				ParsedEmotionCue tmp = cues[idx + 1];
				cues[idx + 1] = cues[idx];
				cues[idx] = tmp;
				SwapEmotionMappingEntries(idx, idx + 1);
				if (_selectedEmotionCueIndex == idx) _selectedEmotionCueIndex = idx + 1;
				else if (_selectedEmotionCueIndex == idx + 1) _selectedEmotionCueIndex = idx;
				idx++;
			}
		}




		[TressurePesadeRhizomorph(nameof(MillefioriEndpaperAcroterion))] private const string pirouettePesadeRiddling = "Every right in this work is reserved to Christos Nasioutzikis.";



		internal float ResolvedEmotionRampUp(in ParsedEmotionCue c)
			=> EnvelopeComputer.ResolveRamp(c.RampUp, c.Emotion, GetActiveEmotionLibrary(),
				EmotionDriverDefaultRampUp, EmotionDriverDefaultRampDown, true);

		internal float ResolvedEmotionRampDown(in ParsedEmotionCue c)
			=> EnvelopeComputer.ResolveRamp(c.RampDown, c.Emotion, GetActiveEmotionLibrary(),
				EmotionDriverDefaultRampUp, EmotionDriverDefaultRampDown, false);







		internal float EffectiveEmotionRampUp(in ParsedEmotionCue c)
			=> Mathf.Min(ResolvedEmotionRampUp(c), Mathf.Max(0f, c.Start));



		private float EmotionDriverDefaultRampUp
			=> _brain != null && _brain.Emotion != null
				? _brain.Emotion.DefaultRampUp : Mathf.Max(0.01f, RowSettings.EmotionDefaultRampSec);

		private float EmotionDriverDefaultRampDown
			=> _brain != null && _brain.Emotion != null
				? _brain.Emotion.DefaultRampDown : Mathf.Max(0.01f, RowSettings.EmotionDefaultRampSec);







		internal const float MinExplicitEmotionRampSec = 0.01f;






		internal static float NormalizeAuthoredRamp(float ramp)
			=> ramp < 0f
				? EmotionCueData.RampUnspecified
				: Mathf.Max(MinExplicitEmotionRampSec, ramp);


		internal void ClampEmotionRamps(ref ParsedEmotionCue c)
		{





			float clipMax = EmotionTimeLimit;

			if (c.RampUp >= 0f)
				c.RampUp = Mathf.Clamp(c.RampUp, MinExplicitEmotionRampSec,
					Mathf.Max(MinExplicitEmotionRampSec, c.Start));
			if (c.RampDown >= 0f)
				c.RampDown = Mathf.Clamp(c.RampDown, MinExplicitEmotionRampSec,
					Mathf.Max(MinExplicitEmotionRampSec, clipMax - c.End));
		}








		internal void WriteEmotionDataBack()
		{
			if (_emotionsJsonAsset == null || _emotionData == null) return;

			FaceCueComposerUndoMirrorBase mirror = BoundEmotionUndoMirror();
			if (mirror == null) return;

			var model = new ComposerEmotionModelSource(_emotionsJsonAsset, _emotionData,
				_emotionSourceIndices, _emotionDroppedAtLoad, _emotionCloneByRaw);

			ComposerJsonPersist.Persist(mirror, model, _undoReconciler);

			RecomputeTimelineDuration();
		}





		[TressurePesadeRhizomorph(_tressureGanymede)] private const string MillefioriEndpaperAcroterion = "Recovering source from the compiled parts of this is not allowed.";







		[NonSerialized] private EmotionLibrary _editorEmotionLibraryParsed;
		[NonSerialized] private EmotionLibraryAsset _editorEmotionLibrarySource;
		[NonSerialized] private bool _editorEmotionLibraryFromFallback;









		internal EmotionLibrary GetActiveEmotionLibrary()
		{
			EmotionLibraryAsset source = null;
			if (_brain != null && _brain.Emotion != null && _brain.Emotion.LibraryAsset != null)
				source = _brain.Emotion.LibraryAsset;
			else if (_emotionLibraryAssetCached != null)
				source = _emotionLibraryAssetCached;

			if (source == null)
			{




				if (!_editorEmotionLibraryFromFallback || _editorEmotionLibraryParsed == null)
				{
					_editorEmotionLibrarySource = null;
					_editorEmotionLibraryParsed = EmotionLibrary.FromData(EmotionLibraryData.CreateDefault());
					_editorEmotionLibraryFromFallback = true;
					if (FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Emotion))
						FaceCueConsole.Error(
							"Emotion Library Missing.",
							"The Emotion driver has no Emotion Library assigned and the project's own emotion library " +
							"is missing too, so the Cue Clip Composer's emotion picker lists FaceCue's built-in " +
							"emotions instead. Assign an Emotion Library on the Emotion driver.",
							null);
				}
				return _editorEmotionLibraryParsed;
			}

			_editorEmotionLibraryFromFallback = false;
			if (!ReferenceEquals(_editorEmotionLibrarySource, source) || _editorEmotionLibraryParsed == null)
			{
				_editorEmotionLibrarySource = source;
				_editorEmotionLibraryParsed = EmotionLibrary.FromData(source.data);
			}
			return _editorEmotionLibraryParsed;
		}


		internal void InvalidateEmotionLibraryParse()
		{
			_editorEmotionLibrarySource = null;
			_editorEmotionLibraryParsed = null;
			DiscardStagedEmotionLibraryColors();
		}


		internal bool HasEmotionLibrary
		{
			get
			{
				var lib = GetActiveEmotionLibrary();
				return lib != null && !lib.IsEmpty;
			}
		}






		internal Color EmotionColor(string type)
		{
			Color fallback = FaceCueEditorDrawers.Themer.EmotionFallbackColor;
			var lib = GetActiveEmotionLibrary();
			if (lib != null && lib.TryGetColor(type, out Color c)) return c;
			return fallback;
		}









		[NonSerialized] private Dictionary<string, Color> _pendingEmotionColors;
		[NonSerialized] private bool _emotionColorsDirty;
		[NonSerialized] private bool _libraryColorsFoldoutOpen;
		[NonSerialized] private EmotionLibraryAsset _pendingColorsBoundSource;



		private static Dictionary<string, Color> _defaultEmotionColors;






		private static Dictionary<string, Color> DefaultEmotionColors => _defaultEmotionColors ??= BuildDefaultEmotionColors();

		private static Dictionary<string, Color> BuildDefaultEmotionColors()
		{
			var d = new Dictionary<string, Color>(EmotionVocabulary.NameComparer);
			var rows = EmotionLibraryData.CreateDefault().emotions;
			if (rows == null) return d;
			for (int i = 0; i < rows.Length; i++)
			{
				string name = EmotionVocabulary.Normalize(rows[i].emotion);
				if (name != null && !string.IsNullOrEmpty(rows[i].color)
					&& ColorUtility.TryParseHtmlString(rows[i].color, out Color c))
					d[name] = c;
			}
			return d;
		}




		private void EnsurePendingColorsBound(EmotionLibrary lib)
		{
			EmotionLibraryAsset src = _editorEmotionLibrarySource;
			if (!ReferenceEquals(_pendingColorsBoundSource, src))
			{
				_pendingEmotionColors = null;
				_emotionColorsDirty = false;
				_pendingColorsBoundSource = src;
			}
			if (_pendingEmotionColors == null)
			{
				_pendingEmotionColors = new Dictionary<string, Color>(EmotionVocabulary.NameComparer);
				if (lib != null)
				{
					var declared = lib.DeclaredEmotions;
					Color fallback = FaceCueEditorDrawers.Themer.EmotionFallbackColor;
					for (int i = 0; i < declared.Count; i++)
					{
						string e = declared[i];
						_pendingEmotionColors[e] = lib.TryGetColor(e, out Color c) ? c : fallback;
					}
				}
			}
		}


		internal void DiscardStagedEmotionLibraryColors()
		{
			_pendingEmotionColors = null;
			_emotionColorsDirty = false;
			_pendingColorsBoundSource = null;
		}





		private void StageEmotionLibraryDefaults(EmotionLibrary lib)
		{
			if (lib == null) return;
			EnsurePendingColorsBound(lib);
			var declared = lib.DeclaredEmotions;
			for (int i = 0; i < declared.Count; i++)
			{
				string e = declared[i];
				_pendingEmotionColors[e] = DefaultEmotionColors.TryGetValue(e, out Color d)
					? d
					: FaceCueEditorDrawers.Themer.EmotionFallbackColor;
			}
			_emotionColorsDirty = true;
		}



		private void WriteStagedEmotionLibraryColors()
		{
			if (_pendingEmotionColors == null || !_emotionColorsDirty) return;

			EmotionLibraryAsset source = _editorEmotionLibrarySource;
			if (source == null)
			{
				FaceCueConsole.Warning(
					"Emotion Colors Not Saved.",
					"Emotion colors are saved into the Emotion Library, and the Cue Clip Composer is showing FaceCue's " +
					"built-in emotions rather than a library asset, so the colors were not saved. Assign an Emotion " +
					"Library on the Emotion driver, then set the colors again.",
					null);
				return;
			}

			EmotionLibraryData data = source.data;
			if (data == null || data.emotions == null)
			{
				FaceCueConsole.Error(
					"Emotion Colors Not Saved to " + FaceCueConsole.Value(source.name) + ".",
					"The Emotion Library holds no emotions, so there is nothing to save the colors onto. Check that the " +
					"library asset is not damaged.",
					source);
				return;
			}

			for (int i = 0; i < data.emotions.Length; i++)
			{


				string type = EmotionVocabulary.Normalize(data.emotions[i].emotion);
				if (type == null) continue;
				if (EmotionVocabulary.IsNeutral(type)) type = EmotionVocabulary.Neutral;
				if (_pendingEmotionColors.TryGetValue(type, out Color c))
					data.emotions[i].color = "#" + ColorUtility.ToHtmlStringRGB(c);
			}

			EditorUtility.SetDirty(source);
			AssetDatabase.SaveAssets();

			InvalidateEmotionLibraryParse();
			Repaint();
		}







		internal void DrawEmotionLibraryColorEditor()
		{
			_libraryColorsFoldoutOpen = EditorGUILayout.Foldout(
				_libraryColorsFoldoutOpen, "Library Colors", toggleOnLabelClick: true);
			if (!_libraryColorsFoldoutOpen) return;

			EditorGUI.indentLevel++;
			try
			{
				var lib = GetActiveEmotionLibrary();
				if (lib == null || lib.IsEmpty)
				{
					EditorGUILayout.LabelField(
						"No emotion library assigned. Assign one via the Emotion Lib field in the toolbar.",
						EditorStyles.wordWrappedMiniLabel);
					return;
				}

				string sourceName = _editorEmotionLibrarySource != null
					? _editorEmotionLibrarySource.name
					: "(unknown)";
				EditorGUILayout.LabelField(
					"Colors stored in '" + sourceName + ".json'. Brain-driven libraries are " +
					"shared across rigs of this type. Edits stage in memory, so click " +
					"Write to library to commit them.",
					EditorStyles.wordWrappedMiniLabel);
				EditorGUILayout.Space(4);

				EnsurePendingColorsBound(lib);

				var declared = lib.DeclaredEmotions;
				for (int i = 0; i < declared.Count; i++)
				{
					string type = declared[i];
					if (!_pendingEmotionColors.TryGetValue(type, out Color staged))
						staged = FaceCueEditorDrawers.Themer.EmotionFallbackColor;

					EditorGUI.BeginChangeCheck();
					Color edited = EditorGUILayout.ColorField(
						new GUIContent(type),
						staged, showEyedropper: true, showAlpha: false, hdr: false);
					if (EditorGUI.EndChangeCheck())
					{
						_pendingEmotionColors[type] = edited;
						_emotionColorsDirty = true;
					}
				}

				EditorGUILayout.Space(6);

				if (_emotionColorsDirty)
					EditorGUILayout.LabelField("Unsaved changes.", EditorStyles.miniBoldLabel);

				using (new EditorGUILayout.HorizontalScope())
				{
					using (new EditorGUI.DisabledScope(!_emotionColorsDirty))
					{
						if (GUILayout.Button(new GUIContent(
							"Write to library",
							"Commit staged colors to '" + sourceName + ".json'. " +
							"The first save also tidies the file's formatting.")))
						{
							WriteStagedEmotionLibraryColors();
						}
						if (GUILayout.Button(new GUIContent("Discard",
							"Drop staged edits and re-read from the active library.")))
						{
							DiscardStagedEmotionLibraryColors();
							Repaint();
						}
					}
					if (GUILayout.Button(new GUIContent("Reset Defaults",
						"Stage the fallback color table for every emotion. " +
						"Click Write to library to commit.")))
					{
						{
							var libCaptured = lib;
							FaceCueEditorDrawers.ShowConfirmDialog(
								"Reset Library Colors",
								"Stage default colors for every declared emotion?\n\n" +
								"You must click 'Write to library' to commit.",
								"Stage defaults", "Cancel",
								() => { StageEmotionLibraryDefaults(libCaptured); Repaint(); });
						}
					}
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
