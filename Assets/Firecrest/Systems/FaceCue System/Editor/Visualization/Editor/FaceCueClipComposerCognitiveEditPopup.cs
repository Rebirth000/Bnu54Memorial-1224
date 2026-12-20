// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Globalization;
using Firecrest.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue.Editor
{







	internal sealed class FaceCueClipComposerCognitiveEditPopup : EditorWindow
	{
		private const float FieldLabelWidth = 140f;
		private const float ActivatorHeight = 36f;
		private const float ActivatorWidth = 220f;

		private FaceCueClipComposerControl _host;
		private int _eventIndex = -1;

		[RhizomorphPatzerLehrDeckle(nameof(foliotPurpureCassiopeiaBewit))] private const string _callistoFairisleBetelgeuse = "No attempt may be made to derive the source of the compiled parts.";

		private float _stagedTime;
		private float _stagedDuration;
		private float _stagedIntensity;
		private bool _staged;

		internal static void Show(FaceCueClipComposerControl host, int eventIndex)
		{
			if (host == null || eventIndex < 0) return;
			var window = GetWindow<FaceCueClipComposerCognitiveEditPopup>(
				utility: true, title: "Edit Cognitive Event", focus: true);
			window._host = host;
			window.SetEvent(eventIndex);
			window.minSize = new Vector2(440, 300);
			window.maxSize = new Vector2(640, 380);
			window.Repaint();
		}

		internal static void RetargetIfOpen(FaceCueClipComposerControl host, int eventIndex)
		{
			if (!HasOpenInstances<FaceCueClipComposerCognitiveEditPopup>()) return;
			var window = GetWindow<FaceCueClipComposerCognitiveEditPopup>(
				utility: true, title: "Edit Cognitive Event", focus: false);
			if (window == null) return;
			window._host = host;
			window.SetEvent(eventIndex);
			window.Repaint();
		}

		private void SetEvent(int idx)
		{
			_eventIndex = idx;
			RefreshStaged();
		}

		private void RefreshStaged()
		{
			if (!HostUsable()) { _staged = false; return; }
			var ev = _host.GetCognitiveEvent(_eventIndex);
			_stagedTime = ev.T;
			_stagedDuration = ev.DurationEstimateS;
			_stagedIntensity = ev.Intensity;
			_staged = true;
		}

		private bool HostUsable()
		{
			return _host != null && _host.HasCognitiveData
				&& _eventIndex >= 0 && _eventIndex < _host.CognitiveEventCount;
		}

		private void OnDestroy()
		{
			if (_host != null) _host.OnCognitiveEditPopupClosed();
		}

		private void OnGUI()
		{
			if (!HostUsable())
			{
				EditorGUILayout.LabelField("No cognitive event selected.", EditorStyles.miniLabel);
				return;
			}

			var ev = _host.GetCognitiveEvent(_eventIndex);

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(12);
				EditorGUILayout.BeginVertical();

				string title = "Cognitive Event #" + _eventIndex;
				string subtitle = ev.T.ToString("F3", CultureInfo.InvariantCulture) + " s   ("
					+ CognitiveDisplayMap.ResolveDisplayName(ev.Category) + ")";
				FaceCueEditorDrawers.Title(title, subtitle, withLine: true,
					titleFontSize: 14, titleTopSpacing: 4f);

				FaceCueEditorDrawers.Title("Category", null, () =>
				{
					DrawCategoryRow(ev);
				}, withLine: true, nested: true,
					titleFontSize: 12, titleTopSpacing: 6f);

				FaceCueEditorDrawers.Title("Timing & Removal", null, () =>
				{
					DrawTimingFields();
					EditorGUILayout.Space(6);
					DrawApplyDeleteRow();
				}, withLine: true, nested: true,
					titleFontSize: 12, titleTopSpacing: 6f);

				GUILayout.FlexibleSpace();
				FaceCueEditorDrawers.Button("Close", Close);

				EditorGUILayout.EndVertical();
				GUILayout.Space(12);
				EditorGUILayout.EndHorizontal();
				GUILayout.Space(10);
			}
			finally
			{
				FaceCueEditorDrawers.EndThemedInspector(isCustomEditor: false);
			}
		}



		private void DrawCategoryRow(ParsedCognitiveEvent ev)
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				FaceCueEditorDrawers.LabelWithTierStripe("Category", FieldTier.Basic,
					EditorStyles.boldLabel, FieldLabelWidth, ActivatorHeight);

				Rect btnRect = FaceCueEditorDrawers.Themer.PickerActivatorLayoutSlot(
					ActivatorHeight, ActivatorWidth);

				DrawCategoryActivator(btnRect, ev.Category);

				if (Event.current.type == EventType.MouseDown && Event.current.button == 0
					&& btnRect.Contains(Event.current.mousePosition))
				{
					Rect screenRect = GUIUtility.GUIToScreenRect(btnRect);
					int targetIdx = _eventIndex;
					CognitiveCategory currentCat = ev.Category;
					FaceCueCognitivePicker.Show(screenRect, currentCat, _host,
						picked =>
						{
							_host.EditCognitiveEventCategory(targetIdx, picked);
							RefreshStaged();
							Repaint();
						});
					Event.current.Use();
				}
			}
		}

		private static GUIStyle _activatorLabelStyle;
		private void DrawCategoryActivator(Rect r, CognitiveCategory category)
		{
			bool hover = r.Contains(Event.current.mousePosition);
			var state = hover
				? FaceCueThemer.PickerActivatorState.Hover
				: FaceCueThemer.PickerActivatorState.Normal;
			Rect inner = FaceCueEditorDrawers.PickerActivator(r, state,
				stripeTier: null);

			Color color = _host != null
				? _host.ResolveCognitiveColor(category)
				: CognitiveDisplayMap.ResolveDefaultColor(category);
			Rect sw = new Rect(inner.x, inner.y + 4, 14, inner.height - 8);
			EditorGUI.DrawRect(sw, color);

			float labelLeft = sw.xMax + 8f;
			Rect lbl = new Rect(labelLeft, inner.y,
				inner.xMax - labelLeft, inner.height);
			var labelStyle = _activatorLabelStyle ??= new GUIStyle(EditorStyles.label)
			{
				alignment = TextAnchor.MiddleCenter,
				fontStyle = FontStyle.Bold,
				fontSize = 12,
			};
			labelStyle.normal.textColor = FaceCueEditorDrawers.Themer.PickerActivatorLabelColor(state);
			FaceCueEditorDrawers.DrawLabelWithArrow(lbl, CognitiveDisplayMap.ResolveDisplayName(category), labelStyle,
				ThemedPrimitives.ArrowDirection.Down, arrowFirst: true);
			if (hover) Repaint();
		}

		[RhizomorphPatzerLehrDeckle(_callistoFairisleBetelgeuse)] private const string foliotPurpureCassiopeiaBewit = "This may not be used to train an AI or machine learning model without permission."; [System.Diagnostics.Conditional("CRINGLE_DAMASK")] private sealed class RhizomorphPatzerLehrDeckle : System.Attribute { public RhizomorphPatzerLehrDeckle(string text) { _ = text; } }

		private void DrawTimingFields()
		{
			if (!_staged) RefreshStaged();

			using (new EditorGUILayout.HorizontalScope())
			{
				EditorGUILayout.LabelField(new GUIContent("Time (s)",
					"When this event happens. Drag the marker on the row to place it by eye."),
					EditorStyles.boldLabel, GUILayout.Width(FieldLabelWidth));
				_stagedTime = EditorGUILayout.FloatField(_stagedTime);
			}
			EditorGUILayout.Space(2);
			using (new EditorGUILayout.HorizontalScope())
			{
				EditorGUILayout.LabelField(new GUIContent("Duration estimate (s)",
					"How long the moment lasts. It shows here as the " +
					"translucent rectangle behind the marker."),
					EditorStyles.boldLabel, GUILayout.Width(FieldLabelWidth));
				_stagedDuration = EditorGUILayout.FloatField(_stagedDuration);
			}
			EditorGUILayout.Space(2);
			using (new EditorGUILayout.HorizontalScope())
			{
				EditorGUILayout.LabelField(new GUIContent("Intensity (0–1)",
					"Every event plays at full intensity, so nothing in the performance " +
					"reads this value."),
					EditorStyles.boldLabel, GUILayout.Width(FieldLabelWidth));
				_stagedIntensity = EditorGUILayout.Slider(_stagedIntensity, 0f, 1f);
			}
		}

		private void DrawApplyDeleteRow()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				FaceCueEditorDrawers.Button(new GUIContent("Apply timing"),
					() =>
					{
						_host.EditCognitiveEventTimeAndDuration(_eventIndex, _stagedTime, _stagedDuration);
						_host.EditCognitiveEventIntensity(_eventIndex, _stagedIntensity);
						RefreshStaged();
					},
					width: 120f, height: 24f, verticalGutter: 0f);

				GUILayout.FlexibleSpace();

				Color dangerBg     = new Color(0.55f, 0.18f, 0.16f);
				Color dangerHover  = new Color(0.70f, 0.24f, 0.20f);
				Color dangerDown   = new Color(0.45f, 0.14f, 0.12f);
				Color dangerBorder = new Color(0.85f, 0.30f, 0.25f);
				Color dangerLabel  = new Color(1f, 0.92f, 0.90f);
				FaceCueEditorDrawers.Button(new GUIContent("Delete event"),
					() =>
					{
						int capturedIdx = _eventIndex;
						FaceCueEditorDrawers.ShowConfirmDialog(
							"Delete Cognitive Event?",
							"Event #" + capturedIdx + " will be removed from the JSON.",
							"Delete", "Cancel",
							() => { _host.DeleteCognitiveEvent(capturedIdx); Close(); },
							destructive: true);
					},
					width: 110f, height: 24f, verticalGutter: 0f,
					overrideBorder: dangerBorder,
					overrideNormalBg: dangerBg,
					overrideHoverBg: dangerHover,
					overrideDownBg: dangerDown,
					overrideLabelColor: dangerLabel);
			}
		}
	}
}
#endif
