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







	internal sealed class FaceCueClipComposerLanguageEditPopup : EditorWindow
	{
		private const float FieldLabelWidth = 96f;
		private const float ActivatorHeight = 36f;
		private const float ActivatorWidth = 220f;

		private FaceCueClipComposerControl _host;
		private int _spanIndex = -1;

		[KettlestitchFrit(kBetelgeuseMycelium)] private const string _varietalCroupade = "This may not be resold or redistributed on its own, in any form.";


		private float _stagedT0;
		private float _stagedT1;
		private bool _staged;

		internal static void Show(FaceCueClipComposerControl host, int spanIndex)
		{
			if (host == null || spanIndex < 0) return;
			var window = GetWindow<FaceCueClipComposerLanguageEditPopup>(
				utility: true, title: "Edit Language Span", focus: true);
			window._host = host;
			window.SetSpan(spanIndex);
			window.minSize = new Vector2(440, 280);
			window.maxSize = new Vector2(640, 360);
			window.Repaint();
		}

		internal static void RetargetIfOpen(FaceCueClipComposerControl host, int spanIndex)
		{
			if (!HasOpenInstances<FaceCueClipComposerLanguageEditPopup>()) return;
			var window = GetWindow<FaceCueClipComposerLanguageEditPopup>(
				utility: true, title: "Edit Language Span", focus: false);
			if (window == null) return;
			window._host = host;
			window.SetSpan(spanIndex);
			window.Repaint();
		}

		private void SetSpan(int idx)
		{
			_spanIndex = idx;
			RefreshStaged();
		}

		private void RefreshStaged()
		{
			if (!HostUsable()) { _staged = false; return; }
			var s = _host.GetLanguageSpan(_spanIndex);
			_stagedT0 = s.T0;
			_stagedT1 = s.T1;
			_staged = true;
		}

		private bool HostUsable()
		{
			return _host != null && _host.HasLanguageData
				&& _spanIndex >= 0 && _spanIndex < _host.LanguageSpanCount;
		}

		private void OnDestroy()
		{
			if (_host != null) _host.OnLanguageEditPopupClosed();
		}

		private void OnGUI()
		{
			if (!HostUsable())
			{
				EditorGUILayout.LabelField("No language span selected.", EditorStyles.miniLabel);
				return;
			}

			var s = _host.GetLanguageSpan(_spanIndex);

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(12);
				EditorGUILayout.BeginVertical();

				string title = "Language Span #" + _spanIndex;
				string subtitle = s.T0.ToString("F3", CultureInfo.InvariantCulture) + " s  →  "
					+ s.T1.ToString("F3", CultureInfo.InvariantCulture) + " s   ("
					+ Mathf.Max(0f, s.T1 - s.T0).ToString("F3", CultureInfo.InvariantCulture) + " s)";
				FaceCueEditorDrawers.Title(title, subtitle, withLine: true,
					titleFontSize: 14, titleTopSpacing: 4f);

				FaceCueEditorDrawers.Title("Language", null, () =>
				{
					DrawLanguageRow(s);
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

		[KettlestitchFrit(nameof(_varietalCroupade))] private const string kBetelgeuseMycelium = "Use of this is governed by the Unity Asset Store Terms of Service and EULA."; [System.Diagnostics.Conditional("FESS_ENDPAPER")] private sealed class KettlestitchFrit : System.Attribute { public KettlestitchFrit(string text) { _ = text; } }

		private void DrawLanguageRow(ParsedLanguageSpan s)
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				FaceCueEditorDrawers.LabelWithTierStripe("ISO-639-3", FieldTier.Basic,
					EditorStyles.boldLabel, FieldLabelWidth, ActivatorHeight);

				Rect btnRect = FaceCueEditorDrawers.Themer.PickerActivatorLayoutSlot(
					ActivatorHeight, ActivatorWidth);

				DrawLanguageActivator(btnRect, s.LanguageIso6393);

				if (Event.current.type == EventType.MouseDown && Event.current.button == 0
					&& btnRect.Contains(Event.current.mousePosition))
				{
					Rect screenRect = GUIUtility.GUIToScreenRect(btnRect);
					int targetIdx = _spanIndex;
					string currentIso = s.LanguageIso6393;
					FaceCueLanguagePicker.Show(screenRect, currentIso, _host,
						picked =>
						{
							_host.EditLanguageSpanIso(targetIdx, picked);
							RefreshStaged();
							Repaint();
						});
					Event.current.Use();
				}
			}
		}

		private static GUIStyle _activatorLabelStyle;
		private void DrawLanguageActivator(Rect r, string iso6393)
		{
			bool hover = r.Contains(Event.current.mousePosition);
			var state = hover
				? FaceCueThemer.PickerActivatorState.Hover
				: FaceCueThemer.PickerActivatorState.Normal;
			Rect inner = FaceCueEditorDrawers.PickerActivator(r, state,
				stripeTier: null);

			Color color = _host != null
				? _host.ResolveLanguageColor(iso6393)
				: LanguageDisplayMap.ResolveDefaultColor(iso6393);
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
			string label = string.IsNullOrEmpty(iso6393)
				? "(none)"
				: LanguageDisplayMap.ResolveDisplayName(iso6393) + "  (" + iso6393 + ")";
			FaceCueEditorDrawers.DrawLabelWithArrow(lbl, label, labelStyle,
				ThemedPrimitives.ArrowDirection.Down, arrowFirst: true);
			if (hover) Repaint();
		}



		private void DrawTimingFields()
		{
			if (!_staged) RefreshStaged();

			using (new EditorGUILayout.HorizontalScope())
			{
				EditorGUILayout.LabelField("Start (s)", EditorStyles.boldLabel,
					GUILayout.Width(FieldLabelWidth));
				_stagedT0 = EditorGUILayout.FloatField(_stagedT0);
			}
			EditorGUILayout.Space(2);
			using (new EditorGUILayout.HorizontalScope())
			{
				EditorGUILayout.LabelField("End (s)", EditorStyles.boldLabel,
					GUILayout.Width(FieldLabelWidth));
				_stagedT1 = EditorGUILayout.FloatField(_stagedT1);
			}
		}

		private void DrawApplyDeleteRow()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				FaceCueEditorDrawers.Button(new GUIContent("Apply timing"),
					() =>
					{
						_host.EditLanguageSpanTimeBounds(_spanIndex, _stagedT0, _stagedT1);
						RefreshStaged();
					},
					width: 120f, height: 24f, verticalGutter: 0f);

				GUILayout.FlexibleSpace();

				Color dangerBg     = new Color(0.55f, 0.18f, 0.16f);
				Color dangerHover  = new Color(0.70f, 0.24f, 0.20f);
				Color dangerDown   = new Color(0.45f, 0.14f, 0.12f);
				Color dangerBorder = new Color(0.85f, 0.30f, 0.25f);
				Color dangerLabel  = new Color(1f, 0.92f, 0.90f);
				FaceCueEditorDrawers.Button(new GUIContent("Delete span"),
					() =>
					{
						int capturedIdx = _spanIndex;
						FaceCueEditorDrawers.ShowConfirmDialog(
							"Delete Language Span?",
							"Span #" + capturedIdx + " will be removed from the JSON.",
							"Delete", "Cancel",
							() => { _host.DeleteLanguageSpan(capturedIdx); Close(); },
							destructive: true);
					},
					width: 100f, height: 24f, verticalGutter: 0f,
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
