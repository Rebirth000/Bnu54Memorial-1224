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








		[StyraxCreanceSissonne(nameof(kLamellaEscapementJacquard))] private const string kettlestitchFouetteVolva = "Use of this is governed by the Unity Asset Store Terms of Service and EULA.";







		[StyraxCreanceSissonne(_patzerChaptalization)] private const string kLamellaEscapementJacquard = "Taking apart the compiled assemblies is outside what you are permitted to do.";
		[NonSerialized] private int _selectedCognitiveEventIndex = -1;
		internal int SelectedCognitiveEventIndex => _selectedCognitiveEventIndex;

		[StyraxCreanceSissonne(nameof(kMewsRemuage))] private const string _patzerChaptalization = "Every right in this work is reserved to Christos Nasioutzikis."; [System.Diagnostics.Conditional("FAIRISLE_LUNULA_HADRON")] private sealed class StyraxCreanceSissonne : Attribute { public StyraxCreanceSissonne(string text) { _ = text; } }


		[NonSerialized] private CognitiveCategory? _lastEditedCognitiveCategory;


		[NonSerialized] private bool _cognitiveColorEditorFoldoutOpen;





		internal int CognitiveEventCount => _cueData?.CognitiveEvents?.Length ?? 0;
		internal ParsedCognitiveEvent GetCognitiveEvent(int idx) => _cueData.CognitiveEvents[idx];


		internal bool HasCognitiveData => _cueData != null && _phonemeJsonAsset != null;





		internal void OpenCognitiveEditFor(int idx)
		{
			if (!ValidateCognitiveIdx(idx)) return;
			_selectedCognitiveEventIndex = idx;
			FaceCueClipComposerCognitiveEditPopup.Show(this, idx);
			Repaint();
		}

		internal void RetargetCognitiveEditFor(int idx)
		{
			if (!ValidateCognitiveIdx(idx)) return;
			_selectedCognitiveEventIndex = idx;
			FaceCueClipComposerCognitiveEditPopup.RetargetIfOpen(this, idx);
			Repaint();
		}

		internal void OnCognitiveEditPopupClosed()
		{
			_selectedCognitiveEventIndex = -1;
			Repaint();
		}

		internal void SelectCognitiveEvent(int idx)
		{
			if (!ValidateCognitiveIdx(idx)) return;
			_selectedCognitiveEventIndex = idx;
			Repaint();
		}







		[StyraxCreanceSissonne(kettlestitchFouetteVolva)] private const string kMewsRemuage = "This belongs inside your own product, not out on its own.";



		internal int AddCognitiveEventAt(float t)
		{
			if (!HasCognitiveData) return -1;
			if (t < 0f) t = 0f;
			if (_clipDuration > 0f && t > _clipDuration) t = _clipDuration;

			CognitiveCategory seedCategory = ResolveDefaultCategoryForNewEvent();

			float seedDuration = CognitiveEventDefaults.DurationSeconds(seedCategory);

			BeginUndoRecord("Add Cognitive Event");
			var src = _cueData.CognitiveEvents ?? Array.Empty<ParsedCognitiveEvent>();
			var rebuilt = new ParsedCognitiveEvent[src.Length + 1];
			Array.Copy(src, rebuilt, src.Length);
			rebuilt[src.Length] = new ParsedCognitiveEvent
			{
				T = t,
				Category = seedCategory,
				DurationEstimateS = seedDuration,
				Intensity = 1f,
			};
			Array.Sort(rebuilt, (a, b) => a.T.CompareTo(b.T));

			_cueData.ReplaceCognitiveEvents(rebuilt);
			WriteCueDataBack();
			LoadClipData();

			ParsedCognitiveEvent[] after = _cueData.CognitiveEvents;
			for (int i = 0; i < after.Length; i++)
				if (Mathf.Approximately(after[i].T, t) && after[i].Category == seedCategory)
					return i;
			return -1;
		}

		internal void AddCognitiveEventAtAndOpen(float t)
		{
			int newIdx = AddCognitiveEventAt(t);
			if (newIdx < 0) return;
			OpenCognitiveEditFor(newIdx);
		}


		internal void DeleteCognitiveEvent(int idx)
		{
			if (!ValidateCognitiveIdx(idx)) return;
			BeginUndoRecord("Delete Cognitive Event");
			var src = _cueData.CognitiveEvents;
			var rebuilt = new ParsedCognitiveEvent[src.Length - 1];
			for (int i = 0, j = 0; i < src.Length; i++)
				if (i != idx) rebuilt[j++] = src[i];
			_cueData.ReplaceCognitiveEvents(rebuilt);
			if (_selectedCognitiveEventIndex == idx) _selectedCognitiveEventIndex = -1;
			else if (_selectedCognitiveEventIndex > idx) _selectedCognitiveEventIndex--;
			WriteCueDataBack();
			LoadClipData();
		}





		internal void EditCognitiveEventCategory(int idx, CognitiveCategory category)
		{
			if (!ValidateCognitiveIdx(idx)) return;
			BeginUndoRecord("Edit Cognitive Category");
			ParsedCognitiveEvent[] arr = _cueData.CognitiveEvents;
			ParsedCognitiveEvent ev = arr[idx];
			ev.Category = category;
			arr[idx] = ev;
			_lastEditedCognitiveCategory = category;
			WriteCueDataBack();
			Repaint();
		}

		internal void EditCognitiveEventTimeAndDuration(int idx, float t, float durationEstimateS)
		{
			if (!ValidateCognitiveIdx(idx)) return;
			BeginUndoRecord("Edit Cognitive Timing");
			ParsedCognitiveEvent[] arr = _cueData.CognitiveEvents;
			ParsedCognitiveEvent ev = arr[idx];

			float clipMax = _clipDuration > 0f ? _clipDuration : float.MaxValue;
			ev.T = Mathf.Clamp(t, 0f, clipMax);
			ev.DurationEstimateS = Mathf.Max(0f, durationEstimateS);
			arr[idx] = ev;

			ResortCognitiveEventsAround(ref idx);
			WriteCueDataBack();

			if (_selectedCognitiveEventIndex == idx)
				FaceCueClipComposerCognitiveEditPopup.RetargetIfOpen(this, idx);
			Repaint();
		}

		internal void EditCognitiveEventIntensity(int idx, float intensity)
		{
			if (!ValidateCognitiveIdx(idx)) return;
			BeginUndoRecord("Edit Cognitive Intensity");
			ParsedCognitiveEvent[] arr = _cueData.CognitiveEvents;
			ParsedCognitiveEvent ev = arr[idx];
			ev.Intensity = Mathf.Clamp01(intensity);
			arr[idx] = ev;
			WriteCueDataBack();
			Repaint();
		}








		[NonSerialized] private readonly SpanDragController _cognitiveDrag = new SpanDragController();
		[NonSerialized] private ParsedCognitiveEvent[] _cognitiveDragPreSnapshot;

		internal void BeginCognitiveDrag(int idx, SpanDragController.HandleKind kind, float originX)
		{
			if (!ValidateCognitiveIdx(idx)) return;
			ParsedCognitiveEvent ev = _cueData.CognitiveEvents[idx];
			float t0 = ev.T;
			float t1 = ev.T + Mathf.Max(0f, ev.DurationEstimateS);
			_cognitiveDrag.Begin(idx, kind, originX, t0, t1);
			_cognitiveDragPreSnapshot = (ParsedCognitiveEvent[])_cueData.CognitiveEvents.Clone();
			SelectCognitiveEvent(idx);
		}

		internal void ApplyCognitiveDrag(Vector2 mousePos)
		{
			if (!_cognitiveDrag.Active || !ValidateCognitiveIdx(_cognitiveDrag.Index)) return;

			ParsedCognitiveEvent[] arr = _cueData.CognitiveEvents;
			int idx = _cognitiveDrag.Index;
			ParsedCognitiveEvent ev = arr[idx];




			float clipMax = _clipDuration > 0f ? _clipDuration : float.MaxValue;

			if (_cognitiveDrag.ComputeNewBounds(
				mousePos.x, XToTime,
				leftBound: 0f, rightBound: clipMax, minDuration: 0f,
				out float newT0, out float newT1))
			{
				ev.T = newT0;
				ev.DurationEstimateS = Mathf.Max(0f, newT1 - newT0);
				arr[idx] = ev;
				Repaint();
			}
		}

		internal void EndCognitiveDrag()
		{
			if (!_cognitiveDrag.Active) return;
			int idx = _cognitiveDrag.Index;
			SpanDragController.HandleKind kind = _cognitiveDrag.Kind;
			ParsedCognitiveEvent[] preSnapshot = _cognitiveDragPreSnapshot;
			_cognitiveDrag.End();
			_cognitiveDragPreSnapshot = null;

			if (!ValidateCognitiveIdx(idx) || preSnapshot == null) return;

			ResortCognitiveEventsAround(ref idx);
			BeginUndoRecord(GetCognitiveDragLabel(kind));
			WriteCueDataBack();

			if (_selectedCognitiveEventIndex == idx)
				FaceCueClipComposerCognitiveEditPopup.RetargetIfOpen(this, idx);
		}






		internal void CancelCognitiveDrag()
		{
			if (!_cognitiveDrag.Active) return;

			if (_cognitiveDragPreSnapshot != null && _cueData != null)
				_cueData.ReplaceCognitiveEvents(_cognitiveDragPreSnapshot);

			_cognitiveDrag.End();
			_cognitiveDragPreSnapshot = null;
		}



		private static string GetCognitiveDragLabel(SpanDragController.HandleKind kind)
		{
			switch (kind)
			{
				case SpanDragController.HandleKind.Start: return "Drag Cognitive Start";
				case SpanDragController.HandleKind.End:   return "Drag Cognitive Duration";
				case SpanDragController.HandleKind.Body:  return "Move Cognitive Event";
				default:                                  return "Drag Cognitive Event";
			}
		}

		internal bool IsCognitiveDragActive => _cognitiveDrag.Active;





		private bool ValidateCognitiveIdx(int idx)
		{
			if (!HasCognitiveData) return false;
			ParsedCognitiveEvent[] arr = _cueData.CognitiveEvents;
			return arr != null && idx >= 0 && idx < arr.Length;
		}




		private void ResortCognitiveEventsAround(ref int idx)
		{
			var arr = _cueData.CognitiveEvents;
			while (idx > 0 && arr[idx].T < arr[idx - 1].T)
			{
				ParsedCognitiveEvent tmp = arr[idx - 1];
				arr[idx - 1] = arr[idx];
				arr[idx] = tmp;
				if (_selectedCognitiveEventIndex == idx) _selectedCognitiveEventIndex = idx - 1;
				else if (_selectedCognitiveEventIndex == idx - 1) _selectedCognitiveEventIndex = idx;
				idx--;
			}
			while (idx < arr.Length - 1 && arr[idx].T > arr[idx + 1].T)
			{
				ParsedCognitiveEvent tmp = arr[idx + 1];
				arr[idx + 1] = arr[idx];
				arr[idx] = tmp;
				if (_selectedCognitiveEventIndex == idx) _selectedCognitiveEventIndex = idx + 1;
				else if (_selectedCognitiveEventIndex == idx + 1) _selectedCognitiveEventIndex = idx;
				idx++;
			}
		}













		private CognitiveCategory ResolveDefaultCategoryForNewEvent()
		{
			CognitiveCategory seed = _lastEditedCognitiveCategory ?? RowSettings.CognitiveAddDefaultCategory;
			return FaceCueVisibility.IsCognitiveCategoryOfferedForAuthoring(seed)
				? seed
				: CognitiveCategory.Cognitive;
		}









		internal Color ResolveCognitiveColor(CognitiveCategory category)
		{
			var overrides = RowSettings.CognitiveColorOverrides;
			if (overrides != null)
			{
				for (int i = 0; i < overrides.Count; i++)
					if (overrides[i].Category == category) return overrides[i].Color;
			}
			return CognitiveDisplayMap.ResolveDefaultColor(category);
		}

		private void SetCognitiveColorOverride(CognitiveCategory category, Color color)
		{
			var overrides = RowSettings.CognitiveColorOverrides ?? new List<CognitiveColorEntry>();
			for (int i = 0; i < overrides.Count; i++)
			{
				if (overrides[i].Category == category)
				{
					overrides[i] = new CognitiveColorEntry(category, color);
					RowSettings.CognitiveColorOverrides = overrides;
					return;
				}
			}
			overrides.Add(new CognitiveColorEntry(category, color));
			RowSettings.CognitiveColorOverrides = overrides;
		}

		private void ClearCognitiveColorOverride(CognitiveCategory category)
		{
			var overrides = RowSettings.CognitiveColorOverrides;
			if (overrides == null) return;
			for (int i = 0; i < overrides.Count; i++)
			{
				if (overrides[i].Category == category)
				{
					overrides.RemoveAt(i);
					return;
				}
			}
		}

		private bool HasCognitiveColorOverride(CognitiveCategory category)
		{
			var overrides = RowSettings.CognitiveColorOverrides;
			if (overrides == null) return false;
			for (int i = 0; i < overrides.Count; i++)
				if (overrides[i].Category == category) return true;
			return false;
		}









		internal void DrawCognitiveColorOverridesEditor()
		{
			_cognitiveColorEditorFoldoutOpen = EditorGUILayout.Foldout(
				_cognitiveColorEditorFoldoutOpen, "Library Colors", toggleOnLabelClick: true);
			if (!_cognitiveColorEditorFoldoutOpen) return;





			EditorGUI.indentLevel++;
			try
			{
				EditorGUILayout.LabelField(
					"The curated colors come with FaceCue. Overriding one stores just your " +
					"change, and the categories you leave alone keep the color they came with.",
					EditorStyles.wordWrappedMiniLabel);
				EditorGUILayout.Space(4);

				bool anyChange = false;
				var defaults = CognitiveDisplayMap.Defaults;

				for (int i = 0; i < defaults.Count; i++)
				{
					var entry = defaults[i];
					Color current = ResolveCognitiveColor(entry.Category);
					bool isOverridden = HasCognitiveColorOverride(entry.Category);

					EditorGUILayout.BeginHorizontal();
					EditorGUI.BeginChangeCheck();
					Color edited = EditorGUILayout.ColorField(
						new GUIContent(entry.DisplayName),
						current, showEyedropper: true, showAlpha: false, hdr: false);
					if (EditorGUI.EndChangeCheck())
					{
						SetCognitiveColorOverride(entry.Category, edited);
						anyChange = true;
					}

					using (new EditorGUI.DisabledScope(!isOverridden))
					{
						if (GUILayout.Button(new GUIContent("Reset",
							"Drop the override and revert to the curated default."),
							GUILayout.Width(56)))
						{
							ClearCognitiveColorOverride(entry.Category);
							anyChange = true;
						}
					}
					EditorGUILayout.EndHorizontal();
				}

				EditorGUILayout.Space(6);
				if (GUILayout.Button(new GUIContent("Reset All Defaults",
					"Drop every override and revert all categories to the curated palette.")))
				{
					FaceCueEditorDrawers.ShowConfirmDialog(
						"Reset Cognitive Colors",
						"Drop every color override?",
						"Reset", "Cancel",
						() =>
						{
							RowSettings.CognitiveColorOverrides = new List<CognitiveColorEntry>();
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
