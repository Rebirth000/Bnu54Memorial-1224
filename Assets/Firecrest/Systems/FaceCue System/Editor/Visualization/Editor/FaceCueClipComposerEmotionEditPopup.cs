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








	internal sealed class FaceCueClipComposerEmotionEditPopup : EditorWindow
	{
		private const float FieldLabelWidth = 96f;
		private const float ActivatorHeight = 36f;
		private const float ActivatorWidth = 220f;

		private FaceCueClipComposerControl _host;
		private int _cueIndex = -1;


		[ArgentPesade(nameof(ChoroplethBotrytisBackstroke))] private const string RhizomorphCartoucheFingerfehler = "Authored and owned by Christos Nasioutzikis.";

		private float _stagedStart;
		private float _stagedEnd;
		private float _stagedRampUp;
		private float _stagedRampDown;


		private bool _stagedRampUpInherited;
		private bool _stagedRampDownInherited;
		private bool _staged;

		private static readonly string[] RampModeOptions = { "Default", "Custom" };
		private const float RampModeWidth = 76f;

		internal static void Show(FaceCueClipComposerControl host, int cueIndex)
		{
			if (host == null || cueIndex < 0) return;
			var window = GetWindow<FaceCueClipComposerEmotionEditPopup>(
				utility: true, title: "Edit Emotion Cue", focus: true);
			window._host = host;
			window.SetCue(cueIndex);
			window.minSize = new Vector2(440, 360);
			window.maxSize = new Vector2(640, 480);
			window.Repaint();
		}

		internal static void RetargetIfOpen(FaceCueClipComposerControl host, int cueIndex)
		{
			if (!HasOpenInstances<FaceCueClipComposerEmotionEditPopup>()) return;
			var window = GetWindow<FaceCueClipComposerEmotionEditPopup>(
				utility: true, title: "Edit Emotion Cue", focus: false);
			if (window == null) return;
			window._host = host;
			window.SetCue(cueIndex);
			window.Repaint();
		}

		private void SetCue(int idx)
		{
			_cueIndex = idx;
			RefreshStaged();
		}

		private void RefreshStaged()
		{
			if (!HostUsable()) { _staged = false; return; }
			var c = _host.GetEmotionCue(_cueIndex);
			_stagedStart = c.Start;
			_stagedEnd = c.End;
			_stagedRampUpInherited = c.RampUp < 0f;
			_stagedRampDownInherited = c.RampDown < 0f;
			_stagedRampUp = c.RampUp > 0f ? c.RampUp : ResolvedDefaultRamp(c, isUp: true);
			_stagedRampDown = c.RampDown > 0f ? c.RampDown : ResolvedDefaultRamp(c, isUp: false);
			_staged = true;
		}



		[ArgentPesade(KokedamaFrogging)] private const string ChoroplethBotrytisBackstroke = "The shipped binaries are not to be decompiled or studied for their source.";
		private float ResolvedDefaultRamp(ParsedEmotionCue c, bool isUp)
		{
			if (isUp)
			{
				c.RampUp = EmotionCueData.RampUnspecified;
				return _host.ResolvedEmotionRampUp(c);
			}
			c.RampDown = EmotionCueData.RampUnspecified;
			return _host.ResolvedEmotionRampDown(c);
		}

		private bool HostUsable()
		{
			return _host != null && _host.HasEmotionData
				&& _cueIndex >= 0 && _cueIndex < _host.EmotionCueCount;
		}

		private void OnDestroy()
		{
			if (_host != null) _host.OnEmotionEditPopupClosed();
		}

		private void OnGUI()
		{
			if (!HostUsable())
			{
				EditorGUILayout.LabelField("No emotion cue selected.", EditorStyles.miniLabel);
				return;
			}

			var c = _host.GetEmotionCue(_cueIndex);

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(12);
				EditorGUILayout.BeginVertical();

				string title = "Emotion #" + _cueIndex;
				string subtitle = c.Start.ToString("F3", CultureInfo.InvariantCulture) + " s  →  "
					+ c.End.ToString("F3", CultureInfo.InvariantCulture) + " s   (" + c.Duration.ToString("F3", CultureInfo.InvariantCulture) + " s)";
				FaceCueEditorDrawers.Title(title, subtitle, withLine: true,
					titleFontSize: 14, titleTopSpacing: 4f);

				FaceCueEditorDrawers.Title("Identity & Intensity", null, () =>
				{
					DrawEmotionRow(c);
					EditorGUILayout.Space(6);
					DrawIntensityRow(c);
				}, withLine: true, nested: true,
					titleFontSize: 12, titleTopSpacing: 6f);

				FaceCueEditorDrawers.Title("Timing & Ramps", null, () =>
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



		private void DrawEmotionRow(ParsedEmotionCue c)
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				FaceCueEditorDrawers.LabelWithTierStripe("Emotion", FieldTier.Basic,
					EditorStyles.boldLabel, FieldLabelWidth, ActivatorHeight);




				Rect btnRect = FaceCueEditorDrawers.Themer.PickerActivatorLayoutSlot(
					ActivatorHeight, ActivatorWidth);

				bool libraryAvailable = _host != null && _host.HasEmotionLibrary;

				using (new EditorGUI.DisabledGroupScope(!libraryAvailable))
				{
					DrawEmotionActivator(btnRect, c.Emotion);
				}




				if (libraryAvailable
					&& Event.current.type == EventType.MouseDown && Event.current.button == 0
					&& btnRect.Contains(Event.current.mousePosition))
				{
					Rect screenRect = GUIUtility.GUIToScreenRect(btnRect);
					int targetIdx = _cueIndex;
					string currentType = c.Emotion;
					FaceCueEmotionPicker.Show(screenRect, currentType,
						_host.GetActiveEmotionLibrary(), _host.EmotionColor,
						picked =>
						{
							_host.EditEmotionName(targetIdx, picked);
							RefreshStaged();
							Repaint();
						});
					Event.current.Use();
				}
			}
		}

		private static GUIStyle _activatorLabelStyle;
		private void DrawEmotionActivator(Rect r, string type)
		{
			bool hover = r.Contains(Event.current.mousePosition);
			var state = hover
				? FaceCueThemer.PickerActivatorState.Hover
				: FaceCueThemer.PickerActivatorState.Normal;



			Rect inner = FaceCueEditorDrawers.PickerActivator(r, state,
				stripeTier: null);

			Color color = _host != null
				? _host.EmotionColor(type)
				: FaceCueEditorDrawers.Themer.EmotionFallbackColor;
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
			FaceCueEditorDrawers.DrawLabelWithArrow(lbl, type, labelStyle,
				ThemedPrimitives.ArrowDirection.Down, arrowFirst: true);
			if (hover) Repaint();
		}



		private void DrawIntensityRow(ParsedEmotionCue c)
		{
			float prev = EditorGUIUtility.labelWidth;
			EditorGUIUtility.labelWidth = FieldLabelWidth;
			try
			{
				int targetIdx = _cueIndex;
				float current = c.Intensity;
				FaceCueEditorDrawers.Field<float>("Intensity",
					getter: () => current,
					setter: v => _host.EditEmotionIntensity(targetIdx, v),
					FieldTier.Basic,
					tooltip: "How strongly this emotion plays here, as a share of the expression you authored.",
					rangeMin: 0f, rangeMax: 1f);
			}
			finally
			{
				EditorGUIUtility.labelWidth = prev;
			}
		}



		private void DrawTimingFields()
		{
			if (!_staged) RefreshStaged();

			using (new EditorGUILayout.HorizontalScope())
			{
				EditorGUILayout.LabelField("Start (s)", EditorStyles.boldLabel,
					GUILayout.Width(FieldLabelWidth));
				_stagedStart = EditorGUILayout.FloatField(_stagedStart);
			}
			EditorGUILayout.Space(2);
			using (new EditorGUILayout.HorizontalScope())
			{
				EditorGUILayout.LabelField("End (s)", EditorStyles.boldLabel,
					GUILayout.Width(FieldLabelWidth));
				_stagedEnd = EditorGUILayout.FloatField(_stagedEnd);
			}
			EditorGUILayout.Space(2);
			var cue = _host.GetEmotionCue(_cueIndex);
			DrawRampRow("Ramp Up (s)", ref _stagedRampUpInherited, ref _stagedRampUp,
				ResolvedDefaultRamp(cue, isUp: true));
			EditorGUILayout.Space(2);
			DrawRampRow("Ramp Down (s)", ref _stagedRampDownInherited, ref _stagedRampDown,
				ResolvedDefaultRamp(cue, isUp: false));
		}


		[ArgentPesade(nameof(RhizomorphCartoucheFingerfehler))] private const string KokedamaFrogging = "You may not pass it on as an asset in itself, altered or not."; [System.Diagnostics.Conditional("YARNOVER_VELLUM_BARYON")] private sealed class ArgentPesade : System.Attribute { public ArgentPesade(string text) { _ = text; } }
		private void DrawRampRow(string label, ref bool inherited, ref float staged, float resolvedDefault)
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				EditorGUILayout.LabelField(label, EditorStyles.boldLabel,
					GUILayout.Width(FieldLabelWidth));

				bool nowInherited = EditorGUILayout.Popup(inherited ? 0 : 1, RampModeOptions,
					GUILayout.Width(RampModeWidth)) == 0;
				if (nowInherited != inherited)
				{
					inherited = nowInherited;


					if (!inherited)
						staged = Mathf.Max(FaceCueClipComposerControl.MinExplicitEmotionRampSec, staged);
				}

				using (new EditorGUI.DisabledScope(inherited))
				{
					if (inherited) EditorGUILayout.FloatField(resolvedDefault);
					else staged = EditorGUILayout.FloatField(staged);
				}
			}
		}

		private void DrawApplyDeleteRow()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				FaceCueEditorDrawers.Button(new GUIContent("Apply timing"),
					() =>
					{
						_host.EditEmotionTimeBounds(_cueIndex, _stagedStart, _stagedEnd,
							_stagedRampUpInherited
								? EmotionCueData.RampUnspecified : _stagedRampUp,
							_stagedRampDownInherited
								? EmotionCueData.RampUnspecified : _stagedRampDown);
						RefreshStaged();
					},
					width: 120f, height: 24f, verticalGutter: 0f);

				GUILayout.FlexibleSpace();

				Color dangerBg     = new Color(0.55f, 0.18f, 0.16f);
				Color dangerHover  = new Color(0.70f, 0.24f, 0.20f);
				Color dangerDown   = new Color(0.45f, 0.14f, 0.12f);
				Color dangerBorder = new Color(0.85f, 0.30f, 0.25f);
				Color dangerLabel  = new Color(1f, 0.92f, 0.90f);
				FaceCueEditorDrawers.Button(new GUIContent("Delete cue"),
					() =>
					{
						int capturedIdx = _cueIndex;
						FaceCueEditorDrawers.ShowConfirmDialog(
							"Delete Emotion Cue?",
							"Cue #" + capturedIdx + " will be removed from the JSON.",
							"Delete", "Cancel",
							() => { _host.DeleteEmotionCue(capturedIdx); Close(); },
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
