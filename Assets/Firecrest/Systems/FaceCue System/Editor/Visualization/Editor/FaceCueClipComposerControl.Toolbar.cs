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
using Firecrest.Editor;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{
	internal partial class FaceCueClipComposerControl
	{





		private const float ToolbarButtonHeight = 22f;
		private const float ToolbarControlSectionWidth = 290f;
		private const float ToolbarFieldMinWidth = 120f;





		private const float LeftSectionFraction = 0.45f;
		private const float MinLeftBlockWidth = 3f * ToolbarFieldMinWidth;



		[PudseyGargouilladeOud(nameof(s_basidiumAcroterionMillefiori))] private const string _quiffGlissadeRigel = "Using this to train machine learning is not permitted unless the author agrees.";







		private void DrawCategoryMultiselectDropdown(string prefix, float width,
			string tooltip,
			(string id, string label, bool isActive, Color accent,
				System.Func<bool> getter, System.Action<bool> setter)[] items)
		{
			int trueCount = 0;
			for (int i = 0; i < items.Length; i++)
				if (items[i].getter()) trueCount++;

			string summary = trueCount == 0
				? "Nothing"
				: (trueCount == items.Length ? "Everything" : "Mixed (" + trueCount + ")");
			string buttonLabel = prefix + ": " + summary;

			Rect rect = GUILayoutUtility.GetRect(width, ToolbarButtonHeight,
				GUILayout.Width(width), GUILayout.Height(ToolbarButtonHeight));

			var captured = items;
			FaceCueEditorDrawers.GutterPicker(rect, buttonLabel, tooltip, activator =>
			{



				Rect screen = new Rect(
					GUIUtility.GUIToScreenPoint(activator.position),
					activator.size);

				var entries = new List<RigSetupMultiPinDropdown.Entry>(captured.Length);
				var initialPins = new List<string>(captured.Length);
				for (int i = 0; i < captured.Length; i++)
				{
					entries.Add(new RigSetupMultiPinDropdown.Entry
					{
						Id = captured[i].id,
						Label = captured[i].label,
						IsActive = captured[i].isActive,
						AccentColor = captured[i].accent,
					});
					if (captured[i].getter()) initialPins.Add(captured[i].id);
				}

				RigSetupMultiPinDropdown.Show(screen, entries, initialPins,
					newPins =>
					{



						for (int i = 0; i < captured.Length; i++)
						{
							bool shouldBeOn = false;
							if (newPins != null)
								for (int j = 0; j < newPins.Length; j++)
									if (string.Equals(newPins[j], captured[i].id, StringComparison.Ordinal))
									{ shouldBeOn = true; break; }
							if (captured[i].getter() != shouldBeOn)
								captured[i].setter(shouldBeOn);
						}
						Repaint();
					},
					sentinelLabel: "Everything",
					sentinelMode: RigSetupMultiPinDropdown.EverythingSentinelMode.SelectAll);
			});
		}


		private static void DrawToolbarSeparator()
		{
			GUILayout.Space(6);
			Rect sep = GUILayoutUtility.GetRect(1, 1,
				GUILayout.Width(1), GUILayout.ExpandHeight(true));
			EditorGUI.DrawRect(sep, FaceCueEditorDrawers.TitleHairlineColor);
			GUILayout.Space(6);
		}

		private void DrawToolbar()
		{
			FaceCueEditorDrawers.HeadlessBox(() => DrawToolbarBody(),
				overrideBackground: FaceCueEditorDrawers.ToolbarSurface,
				overrideBorder: FaceCueEditorDrawers.TitleHairlineColor, gateOn: FieldTier.Expert);
		}





		private void SetAllRowsExpanded(bool expanded)
		{
			if (_rowExpanded.Count == 0) return;
			var keys = new List<string>(_rowExpanded.Keys);
			foreach (var k in keys) _rowExpanded[k] = expanded;
			Repaint();
		}








		[PudseyGargouilladeOud(escutcheonFritCullet)] private const string s_basidiumAcroterionMillefiori = "The binaries alongside this code are not to be disassembled.";







		private const float ToolbarLockedHeight = 50f;
		private const float ToolbarTierButtonWidth = 68f;




		private const float ToolbarActionButtonWidth = 96f;




		private const float ShowPreviewDropdownWidth = 155f;





		[NonSerialized] private AudioClip _audioMatchCachedFor;
		[NonSerialized] private bool _audioMatchCacheValid;
		[NonSerialized] private FaceCueBrain _audioMatchCachedForBrain;
		[NonSerialized] private TextAsset _primaryPhonemeAsset;
		[NonSerialized] private TextAsset _primaryEmotionAsset;






		internal void InvalidateAudioMatchCache() => _audioMatchCacheValid = false;





		internal void OnFocus()
		{
			InvalidateAudioMatchCache();
			ExternalLineSources.RefreshAll();
		}

		private void EnsureAudioMatchCache()
		{


			if (_audioMatchCacheValid
				&& ReferenceEquals(_audioClip, _audioMatchCachedFor)
				&& ReferenceEquals(_brain, _audioMatchCachedForBrain))
				return;
			_audioMatchCachedFor = _audioClip;
			_audioMatchCachedForBrain = _brain;
			_audioMatchCacheValid = true;
			if (_audioClip == null)
			{
				_primaryPhonemeAsset = null;
				_primaryEmotionAsset = null;
				return;
			}


			_primaryPhonemeAsset = ResolvePrimaryCueAsset(_audioClip.name, emotion: false);
			_primaryEmotionAsset = ResolvePrimaryCueAsset(_audioClip.name, emotion: true);
		}









		private bool PhonemeIsRuntimeOverride
			=> _phonemeJsonAsset != null && !ReferenceEquals(_phonemeJsonAsset, _primaryPhonemeAsset);



		private bool EmotionIsRuntimeOverride
			=> _emotionsJsonAsset != null && !ReferenceEquals(_emotionsJsonAsset, _primaryEmotionAsset);





		private void OpenRuntimeOverrideResolver()
		{
			string phonPath = PhonemeIsRuntimeOverride ? AssetDatabase.GetAssetPath(_phonemeJsonAsset) : null;
			string emoPath = EmotionIsRuntimeOverride ? AssetDatabase.GetAssetPath(_emotionsJsonAsset) : null;
			if (string.IsNullOrEmpty(phonPath) && string.IsNullOrEmpty(emoPath)) return;

			string items = (phonPath != null ? "\n• Phonemes: " + _phonemeJsonAsset.name : "")
				+ (emoPath != null ? "\n• Emotion: " + _emotionsJsonAsset.name : "");
			string body =
				"These cues are loaded from disk, so they preview here but won't play at runtime. " +
				"The brain resolves cues from its registry (or Addressables), so add them to a " +
				"runtime source to make them play in-game:" + items;

#if FACECUE_ADDRESSABLES
			FaceCueEditorDrawers.ShowComplexDialog(
				"Cues Won't Load at Runtime", body,
				confirmLabel: "Add to Registry",
				altLabel: "Add to Addressables",
				cancelLabel: "Cancel",
				onConfirm: () => Firecrest.Systems.FaceCue.Editor.Baker.FaceCueRegistryAddWindow.ShowForSingle(phonPath, emoPath),
				onAlt: () => Firecrest.Systems.FaceCue.Editor.Baker.FaceCueAddressablesWindow.ShowForSingle(null, phonPath, emoPath));
#else
			FaceCueEditorDrawers.ShowComplexDialog(
				"Cues Won't Load at Runtime", body,
				confirmLabel: "Add to Registry",
				altLabel: null,
				cancelLabel: "Cancel",
				onConfirm: () => Firecrest.Systems.FaceCue.Editor.Baker.FaceCueRegistryAddWindow.ShowForSingle(phonPath, emoPath),
				onAlt: null);
#endif
		}


		[PudseyGargouilladeOud(nameof(kTattingPicotMuon))] private const string escutcheonFritCullet = "Your right to use this is only what the Unity Asset Store agreement grants.";


		private float DynamicRightSectionMin =>
			(FaceCueTierState.AdvancedAvailable && _showAdvanced) ? 853f : 543f;





		private const float ToolbarBoxMarginLeft  = 0f;
		private const float ToolbarBoxMarginRight = 0f;








		private float ToolbarOuterFixed =>
			FaceCueEditorDrawers.Themer.FaceCueHeadlessBoxContentLeftSpacing
			+ ToolbarBoxMarginLeft + 13f + 13f + 13f + ToolbarBoxMarginRight
			+ FaceCueEditorDrawers.Themer.FaceCueHeadlessBoxContentRightSpacing;







		internal static readonly Color CueFieldLabelColor = EditorTheme.HexColor("#d0c090");

		private static GUIStyle _toolbarLibraryLabelStyle;
		private static GUIStyle ToolbarLibraryLabelStyle
		{
			get
			{
				if (_toolbarLibraryLabelStyle == null)
				{
					_toolbarLibraryLabelStyle = new GUIStyle(EditorStyles.label)
					{
						fontStyle = FontStyle.Bold,
						fontSize = 12,
						alignment = TextAnchor.MiddleLeft,
						padding = new RectOffset(0, 0, 0, 0),






						margin = new RectOffset(0, 0, 0, 0),
						normal = { textColor = CueFieldLabelColor }
					};
				}
				return _toolbarLibraryLabelStyle;
			}
		}


		private const float ToolbarLabelGap = 6f;

		private static float s_audioLabelW, s_phonLabelW, s_emoLabelW, s_brainLabelW;


		private static float ToolbarLabelWidth(ref float measured, string text)
		{
			if (measured <= 0f)
				measured = Mathf.Ceil(ToolbarLibraryLabelStyle.CalcSize(new GUIContent(text)).x);
			return measured;
		}

		private void DrawToolbarBody()
		{





			float maxLeftForRight = position.width - ToolbarOuterFixed - DynamicRightSectionMin;
			float leftBlockWidth = Mathf.Max(MinLeftBlockWidth,
				Mathf.Min(position.width * LeftSectionFraction, maxLeftForRight));

			bool sweepReady = _cueData != null && _map != null && _settings != null;
			bool hasSnapshots = _snapshots != null && _snapshots.Length > 0;
			bool brainActive = _brain != null;

			Color advancedTint = new Color(0xBB / 255f, 0x8F / 255f, 0x1C / 255f, 1f);
			Color expertTint   = new Color(0x8C / 255f, 0x1B / 255f, 0x1B / 255f, 1f);
			Color grayedTint   = new Color(1f, 1f, 1f, 0.5f);

			EditorGUILayout.BeginHorizontal(
				GUILayout.Height(ToolbarLockedHeight),
				GUILayout.MinHeight(ToolbarLockedHeight),
				GUILayout.MaxHeight(ToolbarLockedHeight),
				GUILayout.ExpandHeight(false));

			GUILayout.Space(ToolbarBoxMarginLeft);
			DrawToolbarSeparator();




			EditorGUILayout.BeginVertical(GUILayout.Width(leftBlockWidth));

			GUILayout.FlexibleSpace();



			EnsureAudioMatchCache();
			bool showRuntimeOverrideWarn = PhonemeIsRuntimeOverride || EmotionIsRuntimeOverride;
			float warnBtnWidth = showRuntimeOverrideWarn ? 22f : 0f;
			float refreshBtnWidth = 22f;
			Color savedLeftColor = GUI.color;



			float labelW_Phon = ToolbarLabelWidth(ref s_phonLabelW, "Phonemes");
			float labelW_Emo = ToolbarLabelWidth(ref s_emoLabelW, "Emotion");
			float labelW_First = Mathf.Max(
				ToolbarLabelWidth(ref s_audioLabelW, "Audio"), ToolbarLabelWidth(ref s_brainLabelW, "Brain"));




			EditorGUILayout.BeginHorizontal(GUILayout.Width(leftBlockWidth));





			float row1Inner = leftBlockWidth - refreshBtnWidth - warnBtnWidth
				- (showRuntimeOverrideWarn ? 6f : 3f) - 2f * ToolbarLabelGap;
			float row1ColumnWidth = row1Inner / 3f;


















			{
				bool hasLineSources = ExternalLineSources.Any;
				IExternalLineSource lineSource = hasLineSources ? ActiveLineSource : null;
				float chooserW = hasLineSources ? AudioSourceChooserWidth + ToolbarLabelGap : 0f;

				float fieldW = Mathf.Max(40f, row1ColumnWidth - labelW_First - ToolbarLabelGap - chooserW);
				GUILayout.Label(new GUIContent("Audio", "Source clip"),
					ToolbarLibraryLabelStyle,
					GUILayout.Width(labelW_First), GUILayout.Height(ToolbarButtonHeight));
				GUILayout.Space(ToolbarLabelGap);
				if (hasLineSources)
				{
					Rect chooser = GUILayoutUtility.GetRect(chooserW, ToolbarButtonHeight,
						GUILayout.Width(chooserW), GUILayout.Height(ToolbarButtonHeight));
					DrawAudioSourceChooser(chooser, lineSource);
				}
				Rect r = GUILayoutUtility.GetRect(fieldW, ToolbarButtonHeight,
					GUILayout.Width(fieldW), GUILayout.Height(ToolbarButtonHeight));
				if (lineSource != null)
				{
					DrawLineField(r, lineSource);
				}
				else
				{
					EditorGUI.BeginChangeCheck();
					var newClip = (AudioClip)EditorGUI.ObjectField(
						r, _audioClip, typeof(AudioClip), false);
					if (EditorGUI.EndChangeCheck()) SetAudioClip(newClip);
				}
			}

			GUILayout.Space(ToolbarLabelGap);


			{
				float fieldW = Mathf.Max(40f, row1ColumnWidth - labelW_Phon - ToolbarLabelGap);
				bool phonemeIsPrimary = _phonemeJsonAsset != null
					&& ReferenceEquals(_phonemeJsonAsset, _primaryPhonemeAsset);
				GUI.color = phonemeIsPrimary ? grayedTint : Color.white;
				string phonTooltip = phonemeIsPrimary
					? "Phoneme cue JSON found through the brain's own source, its " +
						"registry or Addressables. Drop a different TextAsset to override."
					: "Phoneme cue JSON loaded from disk (local override). The brain loads cues " +
						"from its registry or Addressables at runtime, so this file previews here " +
						"but won't play in-game unless you add it to the registry. Drop the clip's " +
						"'_phonemes' TextAsset, or click ↻ to look it up again from the clip name.";
				GUILayout.Label(new GUIContent("Phonemes", phonTooltip),
					ToolbarLibraryLabelStyle,
					GUILayout.Width(labelW_Phon), GUILayout.Height(ToolbarButtonHeight));
				GUILayout.Space(ToolbarLabelGap);
				Rect r = GUILayoutUtility.GetRect(fieldW, ToolbarButtonHeight,
					GUILayout.Width(fieldW), GUILayout.Height(ToolbarButtonHeight));
				EditorGUI.BeginChangeCheck();
				var pickedPhonemes = (TextAsset)EditorGUI.ObjectField(
					r, _phonemeJsonAsset, typeof(TextAsset), false);
				if (EditorGUI.EndChangeCheck())
				{

					if (pickedPhonemes == null || CueJsonSniff.IsPhonemeOrEmotionCue(pickedPhonemes))
					{
						_phonemeJsonAsset = pickedPhonemes;
						LoadClipData();
					}
					else
					{
						FaceCueConsole.Warning(
							"Text Asset " + FaceCueConsole.Value(pickedPhonemes.name) + " Is Not a Phoneme Cue File.",
							"The picked text asset is not a phoneme cue file the baker wrote, so the clip keeps the one " +
							"it had. Pick the clip's file ending in _phonemes.",
							pickedPhonemes);
					}
				}
				GUI.color = savedLeftColor;
				if (PhonemeIsRuntimeOverride)
					FaceCueEditorDrawers.DrawRuntimeOverrideOutline(r);
			}

			GUILayout.Space(ToolbarLabelGap);





			{
				float fieldW = Mathf.Max(40f, row1ColumnWidth - labelW_Emo - ToolbarLabelGap);
				bool emotionIsPrimary = _emotionsJsonAsset != null
					&& ReferenceEquals(_emotionsJsonAsset, _primaryEmotionAsset);
				GUI.color = emotionIsPrimary ? grayedTint : Color.white;
				string emoTooltip = emotionIsPrimary
					? "Emotion cue JSON found through the brain's own source, its " +
						"registry or Addressables. Drop a different TextAsset to override."
					: "Emotion cue JSON loaded from disk (optional, local override). The brain loads " +
						"cues from its registry or Addressables at runtime, so this file previews here " +
						"but won't play in-game unless you add it to the registry. Drop the clip's " +
						"'_emotions' TextAsset, or click ↻ to look it up again from the clip name.";
				GUILayout.Label(new GUIContent("Emotion", emoTooltip),
					ToolbarLibraryLabelStyle,
					GUILayout.Width(labelW_Emo), GUILayout.Height(ToolbarButtonHeight));
				GUILayout.Space(ToolbarLabelGap);
				Rect r = GUILayoutUtility.GetRect(fieldW, ToolbarButtonHeight,
					GUILayout.MinWidth(fieldW), GUILayout.ExpandWidth(true),
					GUILayout.Height(ToolbarButtonHeight));
				EditorGUI.BeginChangeCheck();
				var pickedEmotions = (TextAsset)EditorGUI.ObjectField(
					r, _emotionsJsonAsset, typeof(TextAsset), false);
				if (EditorGUI.EndChangeCheck())
				{

					if (pickedEmotions == null || CueJsonSniff.IsPhonemeOrEmotionCue(pickedEmotions))
					{
						_emotionsJsonAsset = pickedEmotions;


						LoadClipData();
					}
					else
					{
						FaceCueConsole.Warning(
							"Text Asset " + FaceCueConsole.Value(pickedEmotions.name) + " Is Not an Emotion Cue File.",
							"The picked text asset is not an emotion cue file, so the clip keeps the one it had. Pick " +
							"the clip's file ending in _emotions.",
							pickedEmotions);
					}
				}
				GUI.color = savedLeftColor;
				if (EmotionIsRuntimeOverride)
					FaceCueEditorDrawers.DrawRuntimeOverrideOutline(r);
			}

			GUILayout.Space(3);

			if (showRuntimeOverrideWarn)
			{
				Rect warnRect = GUILayoutUtility.GetRect(
					warnBtnWidth, ToolbarButtonHeight,
					GUILayout.Width(warnBtnWidth), GUILayout.Height(ToolbarButtonHeight));
				FaceCueEditorDrawers.Button(warnRect,
					new GUIContent("⚠", "The loaded cues are disk overrides that won't play at " +
						"runtime. Click to add them to the registry or Addressables."),
					OpenRuntimeOverrideResolver,
					horizontalIndent: 0f, height: ToolbarButtonHeight, verticalGutter: 0f);
				GUILayout.Space(3);
			}

			using (new EditorGUI.DisabledGroupScope(_audioClip == null))
			{
				Rect refreshRect = GUILayoutUtility.GetRect(
					refreshBtnWidth, ToolbarButtonHeight,
					GUILayout.Width(refreshBtnWidth), GUILayout.Height(ToolbarButtonHeight));
				FaceCueEditorDrawers.Button(refreshRect,
					new GUIContent("↻", "Look up this clip's Phoneme and Emotion JSONs again from its name"),
					() =>
					{

						ExternalLineSources.RefreshAll();
						if (_audioClip != null) SetClipById(_audioClip.name);
					},
					horizontalIndent: 0f, height: ToolbarButtonHeight, verticalGutter: 0f);
			}

			EditorGUILayout.EndHorizontal();

			GUILayout.FlexibleSpace();


			EditorGUILayout.BeginHorizontal(GUILayout.Width(leftBlockWidth));


			brainActive = _brain != null;





			bool showViseme     = FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Viseme);
			bool showEmotion    = FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Emotion);
			bool showExpression = FaceCueVisibility.IsLibraryDynamic(FaceCueLibraryChannel.Expression);

			int visibleFieldCount = 1
				+ (showViseme ? 1 : 0)
				+ (showEmotion ? 1 : 0)
				+ (showExpression ? 1 : 0);



			float row2ColumnWidth =
				(leftBlockWidth - refreshBtnWidth - 3f * visibleFieldCount) / visibleFieldCount;





			{
				float fieldW = Mathf.Max(40f, row2ColumnWidth - labelW_First - ToolbarLabelGap);
				GUI.color = brainActive ? Color.white : grayedTint;
				GUILayout.Label(new GUIContent("Brain", "FaceCue rig anchor"),
					ToolbarLibraryLabelStyle,
					GUILayout.Width(labelW_First), GUILayout.Height(ToolbarButtonHeight));
				GUILayout.Space(ToolbarLabelGap);
				Rect r = GUILayoutUtility.GetRect(fieldW, ToolbarButtonHeight,
					GUILayout.MinWidth(fieldW), GUILayout.ExpandWidth(true),
					GUILayout.Height(ToolbarButtonHeight));
				EditorGUI.BeginChangeCheck();
				var newBrain = (FaceCueBrain)EditorGUI.ObjectField(r, _brain, typeof(FaceCueBrain), true);
				if (EditorGUI.EndChangeCheck()) SetBrain(newBrain);
				GUI.color = savedLeftColor;
				GUILayout.Space(3);
			}






			if (showViseme)
			{
				float fieldW = Mathf.Max(40f, row2ColumnWidth);
				bool driverHasViseme = brainActive && _driver != null
					&& _driver.SpeechCueVisemeLibraryAsset != null;
				GUI.color = !driverHasViseme ? Color.white : grayedTint;
				SpeechVisemeLibraryAsset displayedVisLib = driverHasViseme
					? _driver.SpeechCueVisemeLibraryAsset
					: _visemeLibraryAssetCached;
				Rect r = GUILayoutUtility.GetRect(fieldW, ToolbarButtonHeight,
					GUILayout.Width(fieldW), GUILayout.Height(ToolbarButtonHeight));
				EditorGUI.BeginChangeCheck();
				var newVisLibVal = (SpeechVisemeLibraryAsset)EditorGUI.ObjectField(
					r, displayedVisLib, typeof(SpeechVisemeLibraryAsset), false);
				if (EditorGUI.EndChangeCheck() && !driverHasViseme)
				{
					_visemeLibraryAssetCached = newVisLibVal;
				}
				GUI.color = savedLeftColor;
				GUILayout.Space(3);
			}




			if (showEmotion)
			{
				float fieldW = Mathf.Max(40f, row2ColumnWidth);
				bool emotionDriverAvailable = brainActive && _brain.Emotion != null;
				GUI.color = !emotionDriverAvailable ? Color.white : grayedTint;
				EmotionLibraryAsset displayedEmoLib = emotionDriverAvailable
					? _brain.Emotion.LibraryAsset
					: _emotionLibraryAssetCached;
				Rect r = GUILayoutUtility.GetRect(fieldW, ToolbarButtonHeight,
					GUILayout.Width(fieldW), GUILayout.Height(ToolbarButtonHeight));
				EditorGUI.BeginChangeCheck();
				var newEmoLib = (EmotionLibraryAsset)EditorGUI.ObjectField(
					r, displayedEmoLib, typeof(EmotionLibraryAsset), false);
				if (EditorGUI.EndChangeCheck() && !emotionDriverAvailable)
				{
					_emotionLibraryAssetCached = newEmoLib;
				}
				GUI.color = savedLeftColor;
				GUILayout.Space(3);
			}




			if (showExpression)
			{
				float fieldW = Mathf.Max(40f, row2ColumnWidth);
				bool expressionDriverAvailable = brainActive && _brain.Emotion != null;
				GUI.color = !expressionDriverAvailable ? Color.white : grayedTint;
				ExpressionLibraryAsset displayedExprLib = expressionDriverAvailable
					? _brain.Emotion.ExpressionLibraryAsset
					: _expressionLibraryAssetCached;
				Rect r = GUILayoutUtility.GetRect(fieldW, ToolbarButtonHeight,
					GUILayout.Width(fieldW), GUILayout.Height(ToolbarButtonHeight));
				EditorGUI.BeginChangeCheck();
				var newExprLib = (ExpressionLibraryAsset)EditorGUI.ObjectField(
					r, displayedExprLib, typeof(ExpressionLibraryAsset), false);
				if (EditorGUI.EndChangeCheck() && !expressionDriverAvailable)
				{
					_expressionLibraryAssetCached = newExprLib;
				}
				GUI.color = savedLeftColor;
				GUILayout.Space(3);
			}




			{
				Rect refreshRect = GUILayoutUtility.GetRect(
					refreshBtnWidth, ToolbarButtonHeight,
					GUILayout.Width(refreshBtnWidth), GUILayout.Height(ToolbarButtonHeight));
				FaceCueEditorDrawers.Button(refreshRect,
					new GUIContent("↻", "Reload this character's rig map, driver and libraries, so the composer picks up anything that changed on disk"),
					RefreshLibrariesAndCaches,
					horizontalIndent: 0f, height: ToolbarButtonHeight, verticalGutter: 0f);
			}

			EditorGUILayout.EndHorizontal();

			GUILayout.FlexibleSpace();

			EditorGUILayout.EndVertical();

			DrawToolbarSeparator();




			float rightBlockWidth = Mathf.Max(
				DynamicRightSectionMin,
				position.width - ToolbarOuterFixed - leftBlockWidth);
			EditorGUILayout.BeginVertical(GUILayout.Width(rightBlockWidth));

			GUILayout.FlexibleSpace();


			EditorGUILayout.BeginHorizontal();






			Color showAccent = new Color(0xD0 / 255f, 0xC0 / 255f, 0x90 / 255f, 1f);
			DrawCategoryMultiselectDropdown("Show", ShowPreviewDropdownWidth,
				"Toggle which category sections render in the composer body.\n\n"
				+ "Spans & Events covers the language spans and cognitive events authored onto the clip. "
				+ "It starts off, since a clip carries neither unless it was authored with them.",
				new (string, string, bool, Color, System.Func<bool>, System.Action<bool>)[]
				{
					("audio", "Audio", true, showAccent,
						() => RowSettings.AudioCategoryVisible,
						v => { if (RowSettings.AudioCategoryVisible == v) return;
							RowSettings.AudioCategoryVisible = v; SaveSettings(); }),
					("speech", "Speech", true, showAccent,
						() => RowSettings.SpeechCategoryVisible,
						v => { if (RowSettings.SpeechCategoryVisible == v) return;
							RowSettings.SpeechCategoryVisible = v; SaveSettings(); }),
					("prosody", "Prosody", true, showAccent,
						() => RowSettings.ProsodyCategoryVisible,
						v => { if (RowSettings.ProsodyCategoryVisible == v) return;
							RowSettings.ProsodyCategoryVisible = v; SaveSettings(); }),
					("emotion", "Emotion", true, showAccent,
						() => RowSettings.EmotionCategoryVisible,
						v => { if (RowSettings.EmotionCategoryVisible == v) return;
							RowSettings.EmotionCategoryVisible = v; SaveSettings(); }),
					("spansevents", "Spans & Events", true, showAccent,
						() => RowSettings.SpansEventsCategoryVisible,
						v => { if (RowSettings.SpansEventsCategoryVisible == v) return;
							RowSettings.SpansEventsCategoryVisible = v; SaveSettings(); }),
				});




			bool advancedAvail = FaceCueTierState.AdvancedAvailable;
			bool expertAvail   = FaceCueTierState.ExpertAvailable;



			if (advancedAvail || expertAvail) GUILayout.Space(6);

			if (advancedAvail)
			{
				FaceCueEditorDrawers.ToggleButton(
					onLabel: "Advanced", offLabel: "Advanced",
					getter: () => _showAdvanced,
					setter: v =>
					{
						if (_showAdvanced == v) return;
						_showAdvanced = v;
						EditorPrefs.SetBool(EditorPrefsShowAdvancedKey, v);
						Repaint();
					},
					overrideOnBorder: advancedTint,
					overrideOnLabelColor: advancedTint,
					width: ToolbarActionButtonWidth, height: ToolbarButtonHeight, verticalGutter: 0f);
			}

			if (advancedAvail && expertAvail) GUILayout.Space(3);

			if (expertAvail)
			{
				FaceCueEditorDrawers.ToggleButton(
					onLabel: "Expert", offLabel: "Expert",
					getter: () => _showExpert,
					setter: v =>
					{
						if (_showExpert == v) return;
						_showExpert = v;
						EditorPrefs.SetBool(EditorPrefsShowExpertKey, v);
						Repaint();
					},
					overrideOnBorder: expertTint,
					overrideOnLabelColor: expertTint,
					width: ToolbarActionButtonWidth, height: ToolbarButtonHeight, verticalGutter: 0f);
			}

			GUILayout.Space(8);

			Rect zoomRowRect = GUILayoutUtility.GetRect(0f, ToolbarButtonHeight,
				GUILayout.ExpandWidth(true), GUILayout.Height(ToolbarButtonHeight));
			float prevLabelWidth = EditorGUIUtility.labelWidth;
			EditorGUIUtility.labelWidth = 45f;
			float zoomMin = MinZoomBound();
			if (_zoom < zoomMin) _zoom = zoomMin;
			FaceCueEditorDrawers.Field<float>(zoomRowRect, "Zoom",
				() => _zoom, v => _zoom = Mathf.Max(v, zoomMin),
				FieldTier.Basic,
				tooltip: "How far the timeline is zoomed in. Higher fills the window with a shorter stretch of the clip.",
				rangeMin: zoomMin, rangeMax: 10f);
			EditorGUIUtility.labelWidth = prevLabelWidth;

			GUILayout.Space(4);

			FaceCueEditorDrawers.Button(new GUIContent("Fit"), FitToWindow,
				width: 40f, height: ToolbarButtonHeight, verticalGutter: 0f);
			GUILayout.Space(2);

			DrawFaceCameraButton();
			GUILayout.Space(2);

			Rect gearRect = GUILayoutUtility.GetRect(ToolbarButtonHeight, ToolbarButtonHeight,
				GUILayout.Width(ToolbarButtonHeight), GUILayout.Height(ToolbarButtonHeight));


			FaceCueEditorDrawers.Button(gearRect, new GUIContent("⚙", "Composer settings"),
				() => GlobalSettingsPopup.Show(this),
				horizontalIndent: 0f,
				height: ToolbarButtonHeight, verticalGutter: 0f);

			EditorGUILayout.EndHorizontal();

			GUILayout.FlexibleSpace();


			EditorGUILayout.BeginHorizontal();








			Color previewAccent = new Color(0xD0 / 255f, 0xC0 / 255f, 0x90 / 255f, 1f);
			bool hasSpeechDriver  = _brain != null && _brain.Speech  != null;
			bool hasProsodyDriver = _brain != null && _brain.Prosody != null;
			bool hasEmotionDriver = _brain != null && _brain.Emotion != null;
			bool hasEyesDriver    = _brain != null && _brain.Eyes    != null;
			bool hasBreathDriver  = _brain != null && _brain.Breath  != null;
			using (new EditorGUI.DisabledGroupScope(_brain == null || _audioClip == null || !IsPreviewing))
			{
				DrawCategoryMultiselectDropdown("Preview", ShowPreviewDropdownWidth,
					"Toggle which drivers tick while Preview is on " +
					"(Speech / Prosody / Emotion / Eyes / Breath). " +
					"Dimmed rows mean the brain doesn't have that driver attached. " +
					"Breath also needs its mode set to Active on the driver to show.",
					new (string, string, bool, Color, System.Func<bool>, System.Action<bool>)[]
					{
						("speech",  "Speech",  hasSpeechDriver,  previewAccent,
							() => PreviewSpeech,  v => PreviewSpeech  = v),
						("prosody", "Prosody", hasProsodyDriver, previewAccent,
							() => PreviewProsody, v => PreviewProsody = v),
						("emotion", "Emotion", hasEmotionDriver, previewAccent,
							() => PreviewEmotion, v => PreviewEmotion = v),


						("eyes",    IsPreviewing ? "Eyes (Talking)" : "Eyes",    hasEyesDriver,    previewAccent,
							() => PreviewEyes,    v => PreviewEyes    = v),
						("breath",  "Breath",  hasBreathDriver,  previewAccent,
							() => PreviewBreath,  v => PreviewBreath  = v),
					});
			}


			GUILayout.Space(6);


			bool previewsBlocked = RigWriteCoordinator.PreviewsStandAside;
			using (new EditorGUI.DisabledGroupScope(_audioClip == null || (previewsBlocked && !IsPlaying)))
			{



				FaceCueEditorDrawers.ToggleButton(string.Empty, string.Empty,
					() => IsPlaying, v => TogglePlayback(),
					width: ToolbarActionButtonWidth, height: ToolbarButtonHeight, verticalGutter: 0f);

				FaceCueEditorDrawers.DrawButtonLabelWithTrailingIcon(GUILayoutUtility.GetLastRect(),
					IsPlaying ? "Pause" : "Play", IsPlaying ? "pause" : "play", IsPlaying ? "⏸" : "▶");
			}

			GUILayout.Space(3);

			using (new EditorGUI.DisabledGroupScope(_brain == null || _audioClip == null || (previewsBlocked && !IsPreviewing)))
			{
				FaceCueEditorDrawers.ToggleButton(string.Empty, string.Empty,
					() => IsPreviewing, v => TogglePreview(),
					width: ToolbarActionButtonWidth, height: ToolbarButtonHeight, verticalGutter: 0f);
				FaceCueEditorDrawers.DrawButtonLabelWithTrailingIcon(GUILayoutUtility.GetLastRect(), "Preview", "preview", "\U0001F441");
			}




			if (_brain == null)
			{
				GUILayout.Space(4);
				DrawBrainMissingWarning();
			}



			else if (_audioClip != null && _brain.Speech != null && !_brain.Speech.IsPreviewReady)
			{
				GUILayout.Space(4);
				DrawPreviewNotReadyHint();
			}

			GUILayout.FlexibleSpace();

			if (ShouldRenderLocal(FieldTier.Basic))
			{
				using (new EditorGUI.DisabledGroupScope(_brain == null || !sweepReady))
				{
					FaceCueEditorDrawers.Button(new GUIContent("Sweep"), QueueSweep,
						width: 64f, height: ToolbarButtonHeight, verticalGutter: 0f);

					GUILayout.Space(3);



					DrawAutoSweepToggle();
				}

				GUILayout.Space(6);

				DrawExportButton(hasSnapshots);

				GUILayout.Space(8);
			}

			FaceCueEditorDrawers.Button(
				new GUIContent("Collapse", "Collapse every section + row"),
				() => SetAllRowsExpanded(false),
				width: ToolbarTierButtonWidth, height: ToolbarButtonHeight, verticalGutter: 0f);

			GUILayout.Space(3);

			FaceCueEditorDrawers.Button(
				new GUIContent("Expand", "Expand every section + row"),
				() => SetAllRowsExpanded(true),
				width: ToolbarTierButtonWidth, height: ToolbarButtonHeight, verticalGutter: 0f);

			EditorGUILayout.EndHorizontal();

			GUILayout.FlexibleSpace();

			EditorGUILayout.EndVertical();

			DrawToolbarSeparator();
			GUILayout.Space(ToolbarBoxMarginRight);

			EditorGUILayout.EndHorizontal();
		}




		private static GUIContent _brainMissingWarnContent;
		private void DrawBrainMissingWarning()
		{
			if (_brainMissingWarnContent == null)
			{
				var icon = EditorGUIUtility.IconContent("console.warnicon").image;
				_brainMissingWarnContent = new GUIContent(icon,
					"No Brain assigned. Preview and Sweep won't run. Assign one in the Brain field on the left.");
			}
			Rect r = GUILayoutUtility.GetRect(ToolbarButtonHeight, ToolbarButtonHeight,
				GUILayout.Width(ToolbarButtonHeight), GUILayout.Height(ToolbarButtonHeight));
			GUI.Label(r, _brainMissingWarnContent);
		}




		private static GUIContent _previewNotReadyContent;
		private void DrawPreviewNotReadyHint()
		{
			if (_previewNotReadyContent == null)
			{
				var icon = EditorGUIUtility.IconContent("console.warnicon").image;
				_previewNotReadyContent = new GUIContent(icon,
					"No viseme rig map assigned, so preview can't run. Assign one (or run OneClick) to preview.");
			}
			Rect r = GUILayoutUtility.GetRect(ToolbarButtonHeight, ToolbarButtonHeight,
				GUILayout.Width(ToolbarButtonHeight), GUILayout.Height(ToolbarButtonHeight));
			GUI.Label(r, _previewNotReadyContent);
		}


		[PudseyGargouilladeOud(nameof(_quiffGlissadeRigel))] private const string kTattingPicotMuon = "Written by Christos Nasioutzikis, who holds every right in it."; [System.Diagnostics.Conditional("FOUETTE_ENTRELAC_MEZAIR")] private sealed class PudseyGargouilladeOud : Attribute { public PudseyGargouilladeOud(string text) { _ = text; } }
		private const float ExportButtonWidth = 64f;
		private const string ExportMenuLabel = "Export";
		private const string ExportMenuTooltip = "Exports what is loaded in the composer.";


		[NonSerialized] private Rect _exportButtonRect;

		private void DrawExportButton(bool hasSnapshots)
		{
			IReadOnlyList<FaceCueClipComposerExports.Entry> entries = FaceCueClipComposerExports.Entries;
			if (entries.Count == 0) return;

			ComposerExportContext context = ExportContext(hasSnapshots);
			if (entries.Count == 1)
			{
				FaceCueClipComposerExports.Entry only = entries[0];
				using (new EditorGUI.DisabledGroupScope(!only.IsAvailable(context)))
				{
					FaceCueEditorDrawers.Button(new GUIContent("Export", only.Tooltip), () => only.Run(context),
						width: ExportButtonWidth, height: ToolbarButtonHeight, verticalGutter: 0f);
				}
				return;
			}

			bool anyAvailable = false;
			for (int i = 0; i < entries.Count; i++) anyAvailable |= entries[i].IsAvailable(context);

			using (new EditorGUI.DisabledGroupScope(!anyAvailable))
			{
				FaceCueEditorDrawers.Button(new GUIContent(string.Empty, ExportMenuTooltip), ShowExportMenu,
					width: FaceCueEditorDrawers.ActionButtonMenuWidth(ExportMenuLabel), height: ToolbarButtonHeight,
					verticalGutter: 0f);
				Rect drawn = GUILayoutUtility.GetLastRect();
				if (Event.current.type == EventType.Repaint) _exportButtonRect = drawn;
				FaceCueEditorDrawers.DrawActionMenuContent(drawn, ExportMenuLabel);
			}
		}

		private void ShowExportMenu()
		{
			IReadOnlyList<FaceCueClipComposerExports.Entry> entries = FaceCueClipComposerExports.Entries;
			ComposerExportContext context = ExportContext(_snapshots != null && _snapshots.Length > 0);

			var items = new List<RigSetupTextDropdown.Item>(entries.Count);
			foreach (FaceCueClipComposerExports.Entry entry in entries)
			{
				FaceCueClipComposerExports.Entry picked = entry;
				items.Add(entry.IsAvailable(context)
					? RigSetupTextDropdown.Item.Pick(entry.Label, false, () => picked.Run(context))
					: RigSetupTextDropdown.Item.DisabledHint(entry.Label));
			}

			Rect anchor = _exportButtonRect.width > 0f
				? new Rect(GUIUtility.GUIToScreenPoint(_exportButtonRect.position), _exportButtonRect.size)
				: MouseAnchorRect();
			RigSetupTextDropdown.Show(anchor, items);
		}

		private ComposerExportContext ExportContext(bool hasSnapshots) =>
			new ComposerExportContext(this, _brain, _audioClip, _phonemeJsonAsset, _emotionsJsonAsset, hasSnapshots);




		private static void DrawToolbarColumn(string title, string subtitle, float width, Action body)
		{
			EditorGUILayout.BeginVertical(GUILayout.Width(width));
			FaceCueEditorDrawers.Title(title, null, withLine: true);
			body?.Invoke();
			EditorGUILayout.EndVertical();
		}
	}
}
#endif
