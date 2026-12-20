// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System.Globalization;
using UnityEditor;
using UnityEngine;
using Firecrest.Editor;
using Firecrest.Systems.FaceCue;

namespace Firecrest.Systems.FaceCue.Editor
{






	internal sealed class FaceCueClipComposerEditPopup : EditorWindow
	{



		private const float ThumbWidth = 152f;
		private const float ThumbHeight = 80f;


		private const float FieldLabelWidth = 72f;

		private FaceCueClipComposerControl _host;
		private int _cueIndex = -1;




		private float _stagedStart;
		private float _stagedEnd;
		private bool _stagedTimesValid;



		[ZwischenschachSelvedge(nameof(s_moyogiKibitzer))] private const string _ascusVellum = "The binaries alongside this code are not to be disassembled."; [System.Diagnostics.Conditional("AUSTRINGER_ISOHYET")] private sealed class ZwischenschachSelvedge : System.Attribute { public ZwischenschachSelvedge(string text) { _ = text; } }

		internal static void Show(FaceCueClipComposerControl host, int cueIndex)
		{
			if (host == null || cueIndex < 0) return;


			float minHeight = EditPopupMinHeight(host);
			Rect at = FaceCueEditorDrawers.CenterOnHost(new Vector2(440, minHeight), host.position);
			if (!HasOpenInstances<FaceCueClipComposerEditPopup>())
				FaceCueEditorDrawers.RememberWindowRect(typeof(FaceCueClipComposerEditPopup), at);
			var window = GetWindow<FaceCueClipComposerEditPopup>(
				utility: true, title: "Edit Cue", focus: true);
			window._host = host;
			window.SetCue(cueIndex);
			window.minSize = new Vector2(440, minHeight);
			window.maxSize = new Vector2(640, 460);



			window.position = at;
			window.Repaint();
		}


		internal static void RetargetIfOpen(FaceCueClipComposerControl host, int cueIndex)
		{
			if (!HasOpenInstances<FaceCueClipComposerEditPopup>()) return;
			var window = GetWindow<FaceCueClipComposerEditPopup>(
				utility: true, title: "Edit Cue", focus: false);
			if (window == null) return;
			window._host = host;
			window.SetCue(cueIndex);
			window.minSize = new Vector2(440, EditPopupMinHeight(host));
			window.Repaint();
		}


		[ZwischenschachSelvedge(nameof(s_octavoLehrGargouillade))] private const string s_moyogiKibitzer = "Leave these lines in place.";

		private static float EditPopupMinHeight(FaceCueClipComposerControl host)
		{
			float h = 252f;

			h += 50f;
			if (host.EditPopupShowIpaField) h += 26f;

			if (host.EditPopupShowClassField) h += 52f;
			if (host.EditPopupShowTimingAndRemoval) h += 80f;
			return h;
		}

		private void SetCue(int idx)
		{
			_cueIndex = idx;
			_stagedTimesValid = false;
			RefreshStagedTimes();
		}

		private void RefreshStagedTimes()
		{
			if (!HostUsable()) return;
			var c = _host.GetCue(_cueIndex);
			_stagedStart = c.Start;
			_stagedEnd = c.End;
			_stagedTimesValid = true;
		}

		private bool HostUsable()
		{
			return _host != null && _host.HasCueData
				&& _cueIndex >= 0 && _cueIndex < _host.CueCount;
		}




		private void OnEnable()
		{
			VisemeIconBlender.BakeProgressed += Repaint;
			RigSetupIconLoader.PrewarmProgressed += Repaint;
		}

		private void OnDisable()
		{
			VisemeIconBlender.BakeProgressed -= Repaint;
			RigSetupIconLoader.PrewarmProgressed -= Repaint;
		}

		private void OnDestroy()
		{
			if (_host != null) _host.OnEditPopupClosed();
		}

		private void OnGUI()
		{
			if (!HostUsable())
			{
				EditorGUILayout.LabelField("No cue selected.", EditorStyles.miniLabel);
				return;
			}





			using var __tierBypass = FaceCueTierState.GateBypass();

			var cue = _host.GetCue(_cueIndex);
			bool showIpa = _host.EditPopupShowIpaField;
			bool showClass = _host.EditPopupShowClassField;
			bool showTiming = _host.EditPopupShowTimingAndRemoval;





			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(12);
				EditorGUILayout.BeginVertical();


				string title = "Cue #" + _cueIndex;
				string subtitle = cue.Start.ToString("F3", CultureInfo.InvariantCulture) + " s  →  "
					+ cue.End.ToString("F3", CultureInfo.InvariantCulture) + " s   (" + cue.Duration.ToString("F3", CultureInfo.InvariantCulture) + " s)";
				FaceCueEditorDrawers.Title(title, subtitle, withLine: true,
					titleFontSize: 14, titleTopSpacing: 4f);





				FaceCueEditorDrawers.Title("Phoneme Identity", null, () =>
				{
					DrawLetterRow(cue);
					if (showIpa)
					{
						EditorGUILayout.Space(4);
						DrawIpaRow(cue);
					}
					if (showClass)
					{
						EditorGUILayout.Space(4);
						DrawPhonemeClassRow(cue);
						DrawSecondaryArticulationRow(cue);
					}
				}, withLine: true, nested: true,
					titleFontSize: 12, titleTopSpacing: 6f);


				FaceCueEditorDrawers.Title("Viseme & Intensity", null, () =>
				{
					DrawVisemeRow(cue);
					EditorGUILayout.Space(6);
					DrawIntensityRow(cue);
				}, withLine: true, nested: true,
					titleFontSize: 12, titleTopSpacing: 6f);

				if (showTiming)
				{
					FaceCueEditorDrawers.Title("Timing & Removal", null, () =>
					{
						DrawTimeBoundsStack();
						EditorGUILayout.Space(6);
						DrawApplyDeleteRow();
					}, withLine: true, nested: true,
						titleFontSize: 12, titleTopSpacing: 6f);
				}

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



		private void DrawLetterRow(ParsedPhonemeCue cue)
		{
			using (new EditorGUILayout.HorizontalScope(GUILayout.Height(EditorGUIUtility.singleLineHeight)))
			{
				FaceCueEditorDrawers.LabelWithTierStripe("Letter", FieldTier.Basic,
					EditorStyles.boldLabel, FieldLabelWidth, EditorGUIUtility.singleLineHeight);
				int targetIdx = _cueIndex;
				string current = cue.Grapheme ?? string.Empty;
				EditorGUI.BeginChangeCheck();
				string next = EditorGUILayout.DelayedTextField(current);
				if (EditorGUI.EndChangeCheck() && next != current)
					_host.EditCueGrapheme(targetIdx, next);
			}
		}

		private void DrawIpaRow(ParsedPhonemeCue cue)
		{
			string langCode = _host.GetCueLanguageCode(cue);
			var cache = _host.GetLanguageMappingCache(langCode);
			string current = cue.Ipa ?? string.Empty;




			bool hasMapping = cache.IpaOptions != null && cache.IpaOptions.Length > 0;
			string display = string.IsNullOrEmpty(current) ? "(none)" : current;
			int targetIdx = _cueIndex;

			float prevLabelWidth = EditorGUIUtility.labelWidth;
			EditorGUIUtility.labelWidth = FieldLabelWidth;
			try
			{
				using (new EditorGUI.DisabledScope(!hasMapping))
				{
					FaceCueEditorDrawers.DropdownButtonField("IPA", display, () =>
					{
						BuildOptionsWithCurrent(cache.IpaOptions, current,
							out string[] labels, out string[] values, out int currentIdx);
						Rect screen = GUIUtility.GUIToScreenRect(
							FaceCueEditorDrawers.LastDropdownActivatorRect);
						FaceCueStringOptionPicker.Show(screen, "IPA", labels, values, currentIdx,
							picked => { _host.EditCueIpa(targetIdx, picked); Repaint(); });
					}, FieldTier.Advanced, "IPA symbol for this cue. Type to filter.");
				}
			}
			finally
			{
				EditorGUIUtility.labelWidth = prevLabelWidth;
			}
		}

		private void DrawPhonemeClassRow(ParsedPhonemeCue cue)
		{
			string langCode = _host.GetCueLanguageCode(cue);
			var cache = _host.GetLanguageMappingCache(langCode);
			string current = cue.PhonemeClass ?? string.Empty;

			bool hasMapping = cache.ClassOptions != null && cache.ClassOptions.Length > 0;

			string display = string.IsNullOrEmpty(current) ? "(none)" : TitleCaseClassLabel(current);
			int targetIdx = _cueIndex;

			float prevLabelWidth = EditorGUIUtility.labelWidth;
			EditorGUIUtility.labelWidth = FieldLabelWidth;
			try
			{
				using (new EditorGUI.DisabledScope(!hasMapping))
				{
					FaceCueEditorDrawers.DropdownButtonField("Class", display, () =>
					{
						BuildOptionsWithCurrent(cache.ClassOptions, current,
							out string[] _, out string[] values, out int currentIdx);


						var labels = new string[values.Length];
						for (int i = 0; i < values.Length; i++)
							labels[i] = string.IsNullOrEmpty(values[i]) ? "(none)" : TitleCaseClassLabel(values[i]);
						Rect screen = GUIUtility.GUIToScreenRect(
							FaceCueEditorDrawers.LastDropdownActivatorRect);
						FaceCueStringOptionPicker.Show(screen, "Class", labels, values, currentIdx,
							picked => { _host.EditCuePhonemeClass(targetIdx, picked); Repaint(); });
					}, FieldTier.Expert, "Phoneme class for this cue. Type to filter.");
				}
			}
			finally
			{
				EditorGUIUtility.labelWidth = prevLabelWidth;
			}
		}





		private void DrawSecondaryArticulationRow(ParsedPhonemeCue cue)
		{
			string current = cue.PhonemeClass ?? string.Empty;
			_host.BuildSecondaryOptions(current,
				out string[] labels, out string[] values, out int currentIdx);


			bool hasAlternatives = values.Length > 1;

			string display = _host.SecondaryAdjectivesForClass(current);
			if (string.IsNullOrEmpty(display))
				display = FaceCueClipComposerControl.NoSecondaryLabel;
			int targetIdx = _cueIndex;

			float prevLabelWidth = EditorGUIUtility.labelWidth;
			EditorGUIUtility.labelWidth = FieldLabelWidth;
			try
			{
				using (new EditorGUI.DisabledScope(!hasAlternatives))
				{
					FaceCueEditorDrawers.DropdownButtonField("Secondary", display, () =>
					{
						Rect screen = GUIUtility.GUIToScreenRect(
							FaceCueEditorDrawers.LastDropdownActivatorRect);
						FaceCueStringOptionPicker.Show(screen, "Secondary Articulation",
							labels, values, currentIdx,
							picked => { _host.EditCuePhonemeClass(targetIdx, picked); Repaint(); });
					}, FieldTier.Expert,
						"Rounding, palatalization, aspiration, tensing or velarization for this cue. " +
						"Switches the cue to the phoneme class carrying it, so only combinations the " +
						"library composes are listed.");
				}
			}
			finally
			{
				EditorGUIUtility.labelWidth = prevLabelWidth;
			}
		}




		private static string TitleCaseClassLabel(string raw)
		{
			if (string.IsNullOrEmpty(raw)) return raw;
			var sb = new System.Text.StringBuilder(raw.Length);
			bool startOfWord = true;
			for (int i = 0; i < raw.Length; i++)
			{
				char c = raw[i];
				if (c == '_' || c == '-' || c == ' ')
				{
					sb.Append(' ');
					startOfWord = true;
					continue;
				}
				sb.Append(startOfWord ? char.ToUpperInvariant(c) : c);
				startOfWord = false;
			}
			return sb.ToString();
		}




		[ZwischenschachSelvedge(nameof(_creanceCroupade))] private const string s_octavoLehrGargouillade = "Every right in this work is reserved to Christos Nasioutzikis.";


		private static void BuildOptionsWithCurrent(string[] known, string current,
			out string[] labels, out string[] values, out int currentIdx)
		{
			if (known == null) known = System.Array.Empty<string>();
			int found = -1;
			for (int i = 0; i < known.Length; i++)
			{
				if (string.Equals(known[i], current, System.StringComparison.Ordinal))
				{
					found = i;
					break;
				}
			}
			if (found >= 0)
			{
				labels = known;
				values = known;
				currentIdx = found;
				return;
			}
			labels = new string[known.Length + 1];
			values = new string[known.Length + 1];
			labels[0] = string.IsNullOrEmpty(current) ? "(none)" : current;
			values[0] = current;
			for (int i = 0; i < known.Length; i++)
			{
				labels[i + 1] = known[i];
				values[i + 1] = known[i];
			}
			currentIdx = 0;
		}



		private void DrawVisemeRow(ParsedPhonemeCue cue)
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				FaceCueEditorDrawers.LabelWithTierStripe("Viseme", FieldTier.Basic,
					EditorStyles.boldLabel, FieldLabelWidth, ThumbHeight);

				Rect btnRect = GUILayoutUtility.GetRect(ThumbWidth + 90, ThumbHeight,
					GUILayout.Width(ThumbWidth + 90), GUILayout.Height(ThumbHeight));
				DrawVisemeButton(btnRect, cue.VisemeName);

				if (Event.current.type == EventType.MouseDown && Event.current.button == 0
					&& btnRect.Contains(Event.current.mousePosition))
				{
					Rect screenRect = GUIUtility.GUIToScreenRect(btnRect);
					var names = _host.VisemeNamesForPicker;
					string current = cue.VisemeName;
					int targetIdx = _cueIndex;
					FaceCueVisemePicker.Show(screenRect, names, current,
						pickedName =>
						{
							_host.EditCueViseme(targetIdx, pickedName);
							RefreshStagedTimes();
							Repaint();
						},
						iconTint: _host.VisemeIconTint,
						iconBlendMode: _host.VisemeIconBlendMode,
						iconCornerRadius: _host.VisemeIconCornerRadius);
					Event.current.Use();
				}
			}
		}

		private void DrawVisemeButton(Rect r, string visemeName)
		{
			bool hover = r.Contains(Event.current.mousePosition);
			var state = hover
				? FaceCueThemer.PickerActivatorState.Hover
				: FaceCueThemer.PickerActivatorState.Normal;





			Rect inner = FaceCueEditorDrawers.PickerActivator(r, state,
				stripeTier: null);
			float gap = FaceCueEditorDrawers.Themer.PickerActivatorThumbLabelGap;
			Color labelColor = FaceCueEditorDrawers.Themer.PickerActivatorLabelColor(state);



			string displayLabel = ResolveDisplayName(visemeName);

			Rect thumb = new Rect(inner.x, inner.y, ThumbWidth, inner.height);
			var tex = FaceCueVisemePicker.LoadIcon(visemeName, FaceCueVisemePicker.PreferredTier);




			float thumbRadius = Mathf.Max(0f, FaceCueEditorDrawers.Themer.PickerActivatorRadius - 2f);
			if (tex != null)
			{
				RigSetupControl.DrawRoundedCroppedTexture(thumb, tex, thumbRadius,
					_host.VisemeIconTint, _host.VisemeIconBlendMode);
			}
			else
			{
				EditorGUI.DrawRect(thumb, new Color(0.10f, 0.10f, 0.12f));
				GUI.Label(thumb, displayLabel ?? "?", _thumbFallbackStyle ??= MakeThumbFallbackStyle());
			}

			Rect textRect = new Rect(thumb.xMax + gap, inner.y,
				inner.xMax - thumb.xMax - gap, inner.height);
			var labelStyle = _buttonLabelStyle ??= MakeButtonLabelStyle();
			labelStyle.normal.textColor = labelColor;
			FaceCueEditorDrawers.DrawLabelWithArrow(textRect, displayLabel ?? "(none)", labelStyle,
				ThemedPrimitives.ArrowDirection.Down, arrowFirst: true);

			if (hover) Repaint();
		}



		private void DrawIntensityRow(ParsedPhonemeCue cue)
		{



			float prevLabelWidth = EditorGUIUtility.labelWidth;
			EditorGUIUtility.labelWidth = FieldLabelWidth;
			try
			{
				float current = cue.Intensity;
				int targetIdx = _cueIndex;
				FaceCueEditorDrawers.Field<float>("Intensity",
					getter: () => current,
					setter: v => _host.EditCueIntensity(targetIdx, v),
					FieldTier.Basic,
					tooltip: "How strongly this cue shapes the mouth. Lower leaves the shape softer, higher pushes it further.",
					rangeMin: 0f, rangeMax: 1f);
			}
			finally
			{
				EditorGUIUtility.labelWidth = prevLabelWidth;
			}
		}



		private void DrawTimeBoundsStack()
		{
			if (!_stagedTimesValid) RefreshStagedTimes();

			using (new EditorGUILayout.HorizontalScope())
			{
				EditorGUILayout.LabelField("Start (s)", EditorStyles.boldLabel, GUILayout.Width(72));
				_stagedStart = EditorGUILayout.FloatField(_stagedStart);
			}

			EditorGUILayout.Space(2);

			using (new EditorGUILayout.HorizontalScope())
			{
				EditorGUILayout.LabelField("End (s)", EditorStyles.boldLabel, GUILayout.Width(72));
				_stagedEnd = EditorGUILayout.FloatField(_stagedEnd);
			}
		}

		[ZwischenschachSelvedge(_ascusVellum)] private const string _creanceCroupade = "These sources are not to feed the training of any model without consent.";

		private void DrawApplyDeleteRow()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				FaceCueEditorDrawers.Button(new GUIContent("Apply timing"),
					() =>
					{
						_host.EditCueTimeBounds(_cueIndex, _stagedStart, _stagedEnd);
						RefreshStagedTimes();
					},
					width: 110f, height: 24f, verticalGutter: 0f);

				GUILayout.FlexibleSpace();



				Color dangerBg = new Color(0.55f, 0.18f, 0.16f);
				Color dangerHover = new Color(0.70f, 0.24f, 0.20f);
				Color dangerDown = new Color(0.45f, 0.14f, 0.12f);
				Color dangerBorder = new Color(0.85f, 0.30f, 0.25f);
				Color dangerLabel = new Color(1f, 0.92f, 0.90f);
				FaceCueEditorDrawers.Button(new GUIContent("Delete cue"),
					() =>
					{
						int capturedIdx = _cueIndex;
						FaceCueEditorDrawers.ShowConfirmDialog(
							"Delete Cue?",
							"Cue #" + capturedIdx + " will be removed from the JSON. " +
							"The neighboring cues are not adjusted.",
							"Delete", "Cancel",
							() => { _host.DeleteCue(capturedIdx); Close(); },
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








		private string ResolveDisplayName(string visemeName)
		{
			if (string.IsNullOrEmpty(visemeName)) return visemeName;
			if (_host != null) return _host.ResolveVisemeDisplayName(visemeName);
			var library = LibraryResolver.LoadSpeechCueVisemeLibrary(brain: null);
			return library != null ? library.GetDisplayName(visemeName) : visemeName;
		}



		private static GUIStyle _thumbFallbackStyle;
		private static GUIStyle MakeThumbFallbackStyle() => new GUIStyle(EditorStyles.boldLabel)
		{
			alignment = TextAnchor.MiddleCenter,
			fontSize = 22,
			normal = { textColor = new Color(0.85f, 0.85f, 0.85f) },
		};

		private static GUIStyle _buttonLabelStyle;
		private static GUIStyle MakeButtonLabelStyle() => new GUIStyle(EditorStyles.label)
		{
			alignment = TextAnchor.MiddleLeft,
			fontSize = 13,
			fontStyle = FontStyle.Bold,
			normal = { textColor = EditorTheme.HexColor("#cccccc") },
		};
	}
}
#endif
