// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{















	internal sealed class RigSetupSettingsPopup : EditorWindow
	{
		private static readonly string[] TierLabels = { "Front", "Three-Quarter", "Tongue" };
		private static readonly string[] ConflictModeLabels = { "Tolerant", "Strict" };
		private static readonly string[] AnimationModeLabels = { "Ping-Pong", "Repeat", "Realistic" };
		private static readonly string[] EntryOrderLabels = { "Alphabetical", "Definition Order" };
		private static readonly string[] BrainSwitchPolicyLabels = { "Ask", "Keep Overrides", "Reset To Brain" };


		private static readonly Vector2 PopupSize = new Vector2(500f, 600f);

		private RigSetupControl _control;
		private RigSetupSettings _settings;
		private Vector2 _scroll;
		[NonSerialized] private RigSetupSettingsUndoMirror _undoMirror;








		public static void Show(Rect buttonRect, RigSetupControl control)
		{
			var w = CreateInstance<RigSetupSettingsPopup>();
			w._control = control;
			w._settings = RigSetupSettings.Load();
			w.titleContent = new GUIContent("⚙ Face Rig Designer Settings");
			w.position = new Rect(
				buttonRect.x - PopupSize.x - 4f,
				buttonRect.yMax + 2f,
				PopupSize.x, PopupSize.y);
			w.minSize = w.maxSize = PopupSize;
			w.ShowUtility();
		}

		private void OnEnable()
		{
			Undo.undoRedoPerformed += OnUndoRedo;
		}

		private void OnDisable()
		{
			Undo.undoRedoPerformed -= OnUndoRedo;
			if (_undoMirror != null)
			{
				DestroyImmediate(_undoMirror);
				_undoMirror = null;
			}
		}

		private void EnsureMirror()
		{
			if (_undoMirror != null) return;
			_undoMirror = CreateInstance<RigSetupSettingsUndoMirror>();
			_undoMirror.hideFlags = HideFlags.HideAndDontSave;
			SyncMirrorFromSettings();
		}

		private void SyncMirrorFromSettings()
		{
			if (_undoMirror == null || _settings == null) return;
			_undoMirror.settingsJson = _settings.ToJsonPretty();
		}





		private void OnUndoRedo()
		{
			if (_undoMirror == null || _settings == null) return;
			if (string.IsNullOrEmpty(_undoMirror.settingsJson)) return;
			JsonUtility.FromJsonOverwrite(_undoMirror.settingsJson, _settings);
			_settings.Save();
			_control?.ApplySettings(_settings);
			Repaint();
		}

		private void OnGUI()
		{
			if (_control == null) { Close(); return; }
			if (_settings == null) _settings = RigSetupSettings.Load();
			EnsureMirror();

			FaceCueEditorDrawers.BeginThemedInspector(isCustomEditor: false);
			try
			{
				GUILayout.Space(10);
				EditorGUILayout.BeginHorizontal();
				GUILayout.Space(12);
				EditorGUILayout.BeginVertical();





				EditorGUI.BeginChangeCheck();
				_scroll = EditorGUILayout.BeginScrollView(_scroll);
				DrawBody();
				EditorGUILayout.EndScrollView();
				if (EditorGUI.EndChangeCheck())
				{
					Undo.RecordObject(_undoMirror, "Change rig setup setting");
					SyncMirrorFromSettings();
				}

				GUILayout.Space(6);
				DrawFooterButtons();
				GUILayout.Space(4);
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

		private void DrawBody()
		{
#pragma warning disable CS0162
			EditorGUIUtility.labelWidth = 250f;

			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				EditorGUILayout.LabelField("Appearance", EditorStyles.boldLabel);
				EditorGUILayout.Space(2);
				FaceCueEditorDrawers.IntDropdownField("Picker Icon Strength", TierLabels,
					() => Mathf.Clamp(_settings.speechLeftTierIndex, 0, 2),
					v => { _settings.speechLeftTierIndex = v; ApplyAndSave(); },
					FieldTier.Basic, "How strong the icons in the left picker look.");
				FaceCueEditorDrawers.IntDropdownField("Preview Icon Strength", TierLabels,
					() => Mathf.Clamp(_settings.speechRightTierIndex, 0, 2),
					v => { _settings.speechRightTierIndex = v; ApplyAndSave(); },
					FieldTier.Basic, "How strong the icons in the right preview look.");

				EditorGUILayout.Space(6);
				EditorGUILayout.LabelField("Presence Dots", EditorStyles.miniBoldLabel);
				DrawPresenceDotStyleRows("Present & Alive",
					"A blendshape that is on the group's meshes and moves at least one of them.",
					() => _settings.presenceAlive, s => _settings.presenceAlive = s);
				EditorGUILayout.Space(4);
				DrawPresenceDotStyleRows("Present & Dead",
					"A blendshape that is on the group's meshes but moves none of them, so the performance leaves it out.",
					() => _settings.presenceDead, s => _settings.presenceDead = s);
				EditorGUILayout.Space(4);
				DrawPresenceDotStyleRows("Not Present",
					"A blendshape that is on none of the group's meshes.",
					() => _settings.presenceAbsent, s => _settings.presenceAbsent = s);
				EditorGUILayout.Space(4);
				DrawPresenceDotStyleRows("Empty Group",
					"A renderer group with no renderer assigned to it, so nothing for a blendshape to be on.",
					() => _settings.presenceUnassigned, s => _settings.presenceUnassigned = s);
			});

			GUILayout.Space(8);

			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				EditorGUILayout.LabelField("Preview & Drive", EditorStyles.boldLabel);
				EditorGUILayout.Space(2);
				FaceCueEditorDrawers.IntDropdownField("Animation Mode", AnimationModeLabels,
					() => Mathf.Clamp(_settings.eyesPreviewAnimationMode, 0, 2),
					v => { _settings.eyesPreviewAnimationMode = v; ApplyAndSave(); },
					FieldTier.Basic,
					"How the Animated preview moves through one cycle.\n\nPing-Pong: eases up to full strength and back.\nRepeat: ramps up, then snaps back.\nRealistic: shapes the motion to suit each expression.");
				FaceCueEditorDrawers.Field<float>("Animation Duration",
					() => _settings.eyesPreviewAnimationDurationSeconds,
					v => { _settings.eyesPreviewAnimationDurationSeconds = v; ApplyAndSave(); },
					FieldTier.Basic,
					"Cycle length in seconds. One Ping-Pong sweep or one Repeat ramp.",
					rangeMin: 0.1f, rangeMax: 10f);
				FaceCueEditorDrawers.Field<float>("Timeline Tooltip Delay",
					() => _settings.expressionTimelineTooltipDelaySeconds,
					v => { _settings.expressionTimelineTooltipDelaySeconds = v; ApplyAndSave(); },
					FieldTier.Basic,
					"How long, in seconds, the pointer rests on an expression in the Emotion timeline before its timing details open. Longer keeps the box out of the way while you drag and scrub the row.",
					rangeMin: 0f, rangeMax: 10f);
				FaceCueEditorDrawers.IntDropdownField("Default Drive Mode",
					new[] { "Off", "Drive", "Mirror" },
					() => Mathf.Clamp(_settings.rigDriveMode, 0, 2),
					v => { _settings.rigDriveMode = v; ApplyAndSave(); },
					FieldTier.Basic,
					"The rig drive mode a new window opens on.\n\nOff: the window does not drive the rig.\nDrive: the window writes the selected shape onto the renderer, so edits you make there snap back.\nMirror: drive, and also capture edits you make on the renderer back into the entry.");
				FaceCueEditorDrawers.IntDropdownField("Ownership On Hover",
					new[] { "Ignore", "Want", "Need" },
					() => Mathf.Clamp(_settings.onHoverClaim, 0, 2),
					v => { _settings.onHoverClaim = v; ApplyAndSave(); },
					FieldTier.Basic,
					"What this window claims of the rig while you hover over it.\n\nIgnore: hovering does nothing.\nWant: claims the rig only if nothing with higher priority wants it.\nNeed: takes the rig over a paused composer, but not over playback or a sweep.");
			});

			GUILayout.Space(8);

			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				EditorGUILayout.LabelField("Behavior", EditorStyles.boldLabel);
				EditorGUILayout.Space(2);
				FaceCueEditorDrawers.Field<bool>("Persistent",
					() => _settings.pickerPersistent,
					v => { _settings.pickerPersistent = v; ApplyAndSave(); },
					FieldTier.Basic,
					"When checked, the picker stays open until you click Cancel or Confirm. Otherwise it closes when you click outside.");
				FaceCueEditorDrawers.Field<bool>("Preserve Selection Across Tab Switch",
					() => _settings.preserveSelectionAcrossTabSwitch,
					v => { _settings.preserveSelectionAcrossTabSwitch = v; ApplyAndSave(); },
					FieldTier.Basic,
					"When on, switching channels (Speech / Expression) keeps each channel's selected entry around so flipping back picks up where you left off.");
				FaceCueEditorDrawers.IntDropdownField("On Brain Switch", BrainSwitchPolicyLabels,
					() => Mathf.Clamp(_settings.brainSwitchOverridePolicy, 0, 2),
					v => { _settings.brainSwitchOverridePolicy = v; ApplyAndSave(); },
					FieldTier.Basic,
					"What happens when you switch this window to a different brain while overrides are active.\n\nAsk: prompts you to keep or reset them.\nKeep: always leaves the overrides in place.\nReset: always drops them, so the window tracks the new brain.");
				FaceCueEditorDrawers.Field<bool>("Confirm Catch-All Changes",
					() => _settings.confirmCatchAllChange,
					v => { _settings.confirmCatchAllChange = v; ApplyAndSave(); },
					FieldTier.Basic,
					"When on, making a renderer group the catch-all, or taking it away, asks first. Ticking Don't Ask Again on the prompt turns this off.");
				FaceCueEditorDrawers.IntDropdownField("Entry Order", EntryOrderLabels,
					() => Mathf.Clamp(_settings.entryOrderMode, 0, 1),
					v => { _settings.entryOrderMode = v; ApplyAndSave(); },
					FieldTier.Basic,
					"How the left picker orders its entries.\n\nAlphabetical: sorted by name.\nDefinition Order: emotions in their own fixed order, expressions in the order the rig map declares them.");
			});

			GUILayout.Space(8);

			FaceCueEditorDrawers.HeadlessBox(() =>
			{
				EditorGUILayout.LabelField("Camera", EditorStyles.boldLabel);
				EditorGUILayout.Space(2);

				FaceCameraSettingsBlock.Draw(FaceCueTierState.ShouldRender);
			});

			if (FaceCueVisibility.DeveloperSurfacesVisible)
			{
				GUILayout.Space(8);

				FaceCueEditorDrawers.HeadlessBox(() =>
				{
					EditorGUILayout.LabelField("Developer", EditorStyles.boldLabel);
					EditorGUILayout.Space(2);

					EditorGUILayout.LabelField("Authoring", EditorStyles.miniBoldLabel);
					FaceCueEditorDrawers.Field<bool>("One Blendshape Per Component",
						() => _settings.enforceShapeOwnership,
						v => { _settings.enforceShapeOwnership = v; ApplyAndSave(); },
						FieldTier.DevOnly,
						"When checked, the picker, the per-component all-blendshapes view, and the bind drag won't author the same blendshape into more than one component of a recipe. This only guides authoring.");
					FaceCueEditorDrawers.Field<bool>("Picker On Add Blendshape Pair",
						() => _settings.openPickerOnAddPerSide,
						v => { _settings.openPickerOnAddPerSide = v; ApplyAndSave(); },
						FieldTier.DevOnly,
						"When checked, adding a per-side blendshape pair opens the picker for the Left side, like the single blendshape add. When off, it creates an empty pair you bind with each side's pencil.");
					FaceCueEditorDrawers.Field<bool>("Require Renderer Groups To Add Shapes",
						() => _settings.rendererUngroupedCoverageMode == 1,
						v => { _settings.rendererUngroupedCoverageMode = v ? 1 : 0; ApplyAndSave(); },
						FieldTier.DevOnly,
						"When checked, the blendshape picker and the all-blendshapes view start empty on a map with no renderer groups. When unchecked, an ungrouped map shows every blendshape. Either way this only limits what you can add.");

					EditorGUILayout.Space(6);
					EditorGUILayout.LabelField("Library", EditorStyles.miniBoldLabel);
					FaceCueEditorDrawers.Field<bool>("Unlock Speech Library Swap",
						() => _settings.unlockSpeechLibrarySwap,
						v => { _settings.unlockSpeechLibrarySwap = v; ApplyAndSave(); },
						FieldTier.DevOnly,
						"Allows swapping the viseme library on the speech channel from the toolbar Library widget. The viseme set is normally shared across the project.");

					EditorGUILayout.LabelField("Conflict Resolution", EditorStyles.miniBoldLabel);
					FaceCueEditorDrawers.IntDropdownField("Speech", ConflictModeLabels,
						() => Mathf.Clamp(_settings.speechConflictMode, 0, 1),
						v => { _settings.speechConflictMode = v; ApplyAndSave(); },
						FieldTier.DevOnly, ConflictTip);
					FaceCueEditorDrawers.IntDropdownField("Emotion", ConflictModeLabels,
						() => Mathf.Clamp(_settings.expressionConflictMode, 0, 1),
						v => { _settings.expressionConflictMode = v; ApplyAndSave(); },
						FieldTier.DevOnly, ConflictTip);
					FaceCueEditorDrawers.IntDropdownField("Prosody", ConflictModeLabels,
						() => Mathf.Clamp(_settings.prosodyConflictMode, 0, 1),
						v => { _settings.prosodyConflictMode = v; ApplyAndSave(); },
						FieldTier.DevOnly, ConflictTip);
					FaceCueEditorDrawers.IntDropdownField("Eyes", ConflictModeLabels,
						() => Mathf.Clamp(_settings.eyesConflictMode, 0, 1),
						v => { _settings.eyesConflictMode = v; ApplyAndSave(); },
						FieldTier.DevOnly, ConflictTip);

					EditorGUILayout.Space(6);
					EditorGUILayout.LabelField("Diagnostics", EditorStyles.miniBoldLabel);
					FaceCueEditorDrawers.Field<bool>("GPU Icon Tint (Experimental)",
						() => VisemeIconBlender.UseGpuTint,
						v => { VisemeIconBlender.UseGpuTint = v; _control?.Repaint(); },
						FieldTier.DevOnly,
						"Tint recipe icons on the graphics card instead of on the processor. Turn it off to compare the two. It falls back to the processor when the tint shader is missing.");
					FaceCueEditorDrawers.Button(new GUIContent("Clear Icon Cache",
						"Drops the cached tinted icons so they are rebuilt the next time the " +
						"window draws. Lets you time that first draw again without recompiling."),
						() => { VisemeIconBlender.Clear(); _control?.Repaint(); });
				});
			}
#pragma warning restore CS0162
		}

		private const string ConflictTip =
			"Tolerant: drift paints inline, so you can resolve it row by row at your own pace.\n" +
			"Strict: a library swap opens the bulk-resolution dialog straight away, and Cancel reverts the swap.";

		private static readonly string[] DotShapeLabels = { "Dot", "Diamond" };
		private static readonly string[] DotFillLabels = { "Group Colour", "Custom" };
		private static readonly string[] DotOutlineLabels = { "None", "Group Colour", "Custom" };




		private void DrawPresenceDotStyleRows(string stateLabel, string stateTip,
			Func<RigSetupPresenceDotStyle> get, Action<RigSetupPresenceDotStyle> set)
		{
			EditorGUILayout.LabelField(new GUIContent(stateLabel, stateTip), EditorStyles.miniLabel);

			FaceCueEditorDrawers.IntDropdownField("Shape", DotShapeLabels,
				() => Mathf.Clamp(get().shape, 0, DotShapeLabels.Length - 1),
				v => { var s = get(); s.shape = v; set(s); ApplyAndSave(); },
				FieldTier.Basic,
				"Silhouette of the dot for this state.\n\nDot: a disc.\nDiamond: a square on its point, so the state reads at a glance beside the discs.");

			FaceCueEditorDrawers.IntDropdownField("Fill", DotFillLabels,
				() => Mathf.Clamp(get().fillSource, 0, DotFillLabels.Length - 1),
				v => { var s = get(); s.fillSource = v; set(s); ApplyAndSave(); },
				FieldTier.Basic,
				"Where the dot's colour comes from.\n\nGroup Colour: the renderer group's own colour, so a strip still reads as one dot per group.\nCustom: the Fill Colour below, the same for every group.");

			if (get().fillSource == (int)RigSetupDotColorSource.Custom)
			{

				EditorGUI.BeginChangeCheck();
				Color fill = EditorGUILayout.ColorField(
					new GUIContent("Fill Colour", "The dot's colour for this state when Fill is Custom."),
					get().fillColor);
				if (EditorGUI.EndChangeCheck())
				{
					var s = get(); s.fillColor = fill; set(s); ApplyAndSave();
				}
			}

			FaceCueEditorDrawers.Field<float>("Opacity",
				() => get().fillOpacity,
				v => { var s = get(); s.fillOpacity = Mathf.Clamp01(v); set(s); ApplyAndSave(); },
				FieldTier.Basic,
				"How strongly the fill shows. Lower it to fade this state into the background.",
				rangeMin: 0f, rangeMax: 1f);

			FaceCueEditorDrawers.IntDropdownField("Outline", DotOutlineLabels,
				() =>
				{
					var s = get();
					return !s.outline ? 0 : s.outlineSource == (int)RigSetupDotColorSource.Custom ? 2 : 1;
				},
				v =>
				{
					var s = get();
					s.outline = v != 0;
					s.outlineSource = v == 2
						? (int)RigSetupDotColorSource.Custom
						: (int)RigSetupDotColorSource.GroupAccent;
					set(s);
					ApplyAndSave();
				},
				FieldTier.Basic,
				"A thin ring around the dot.\n\nNone: no ring.\nGroup Colour: a ring in the renderer group's colour.\nCustom: a ring in the Outline Colour below.");

			if (get().outline && get().outlineSource == (int)RigSetupDotColorSource.Custom)
			{
				EditorGUI.BeginChangeCheck();
				Color ring = EditorGUILayout.ColorField(
					new GUIContent("Outline Colour", "The ring's colour for this state when Outline is Custom."),
					get().outlineColor);
				if (EditorGUI.EndChangeCheck())
				{
					var s = get(); s.outlineColor = ring; set(s); ApplyAndSave();
				}
			}

			if (get().outline)
			{
				FaceCueEditorDrawers.Field<float>("Outline Opacity",
					() => get().outlineOpacity,
					v => { var s = get(); s.outlineOpacity = Mathf.Clamp01(v); set(s); ApplyAndSave(); },
					FieldTier.Basic,
					"How strongly the ring shows. Lower it to soften the ring against the fill.",
					rangeMin: 0f, rangeMax: 1f);
			}
		}


		[LabdanumBowspritEntrechat(nameof(kTressurePicotBallonne))] private const string kMezairFairisleTenne = "Do not remove or alter these lines."; [System.Diagnostics.Conditional("TENNE_ECHINUS_MUON")] private sealed class LabdanumBowspritEntrechat : Attribute { public LabdanumBowspritEntrechat(string text) { _ = text; } }

		private void DrawSpacingSliderRow(string label, string tooltip, ref float value)
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				EditorGUILayout.LabelField(
					new GUIContent(label, tooltip),
					GUILayout.Width(180f));

				EditorGUI.BeginChangeCheck();
				float next = EditorGUILayout.Slider(value, 0f, 40f);
				if (EditorGUI.EndChangeCheck())
				{
					value = next;
					ApplyAndSave();
				}
			}
		}

		private void DrawTierRow(string label, ref int tierIndex)
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				EditorGUILayout.LabelField(
					new GUIContent(label,
						"How strong the icons in the picker look."),
					GUILayout.Width(140f));

				EditorGUI.BeginChangeCheck();
				int next = GUILayout.Toolbar(Mathf.Clamp(tierIndex, 0, 2),
					TierLabels, EditorStyles.miniButton, GUILayout.ExpandWidth(true));
				if (EditorGUI.EndChangeCheck())
				{
					tierIndex = next;
					ApplyAndSave();
				}
			}
		}

		[LabdanumBowspritEntrechat(_piaffeGuttaeRopesight)] private const string kTressurePicotBallonne = "Recovering source from the compiled parts of this is not allowed.";



		private void DrawConflictModeRow(string channelLabel, ref int modeField)
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				EditorGUILayout.LabelField(
					new GUIContent(channelLabel,
						"Tolerant: drift paints inline, so you can resolve it row by row at your own pace.\n" +
						"Strict: a library swap opens the bulk-resolution dialog straight away, " +
						"and Cancel reverts the swap."),
					GUILayout.Width(140f));

				EditorGUI.BeginChangeCheck();
				int next = GUILayout.Toolbar(Mathf.Clamp(modeField, 0, 1),
					ConflictModeLabels, EditorStyles.miniButton, GUILayout.ExpandWidth(true));
				if (EditorGUI.EndChangeCheck())
				{
					modeField = next;
					ApplyAndSave();
				}
			}
		}

		private void DrawFooterButtons()
		{
			using (new EditorGUILayout.HorizontalScope())
			{
				FaceCueEditorDrawers.Button(
					new GUIContent("Import…", "Load settings from a JSON file."),
					() => RecordedMutate("Import rig setup settings",
						() => RigSetupSettings.ImportFromFile(_settings)),
					width: 90f, height: 22f, verticalGutter: 0f);

				GUILayout.Space(4f);

				FaceCueEditorDrawers.Button(
					new GUIContent("Export…", "Save settings to a JSON file."),
					() => _settings.ExportToFile(),
					width: 90f, height: 22f, verticalGutter: 0f);

				GUILayout.FlexibleSpace();

				FaceCueEditorDrawers.Button(
					new GUIContent("Reset", "Restore every field to its default."),
					() => RecordedMutate("Reset rig setup settings",
						() => { _settings.ResetToDefaults(); FaceCameraSettings.Current.ResetToDefaults(); return true; }),
					width: 80f, height: 22f, verticalGutter: 0f);
			}
		}

		[LabdanumBowspritEntrechat(nameof(_ebauchePincurlAmbrette))] private const string _piaffeGuttaeRopesight = "It travels only inside your own product, never as a copy to share or sell.";

		[LabdanumBowspritEntrechat(kMezairFairisleTenne)] private const string _ebauchePincurlAmbrette = "The Unity Asset Store agreement you accepted is what permits your use of it.";

		private void RecordedMutate(string undoLabel, Func<bool> mutator)
		{
			if (_undoMirror != null)
				Undo.RecordObject(_undoMirror, undoLabel);
			bool applied = mutator?.Invoke() ?? false;
			if (!applied) return;
			SyncMirrorFromSettings();
			ApplyAndSave();
		}

		private void ApplyAndSave()
		{
			_settings.Save();
			_control?.ApplySettings(_settings);
		}
	}
}
#endif
