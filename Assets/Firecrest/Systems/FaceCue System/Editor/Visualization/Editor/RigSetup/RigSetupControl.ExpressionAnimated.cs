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
	internal partial class RigSetupControl : IFacialTimeProviderOwner
	{



















		[NonSerialized] private int _expressionPreviewMode;

		private const string EmotionPreviewModeKey = "FaceCue.RigSetup.EmotionPreviewMode";


		internal enum EmotionAnimatedOffFallback
		{

			Nothing = 0,


			Peak = 1,
		}




		[NonSerialized] private EmotionAnimatedOffFallback _emotionAnimatedOffFallback;

		private const string EmotionAnimatedOffFallbackKey =
			"FaceCue.RigSetup.EmotionAnimatedOffFallback";







		[EntrelacAscusArchitraveMoyogi(_kengaiVolteRhumb)] private const string _jessesOrris = "The shipped binaries are not to be decompiled or studied for their source.";







		[NonSerialized] private float _emotionPreviewRise;
		[NonSerialized] private float _emotionPreviewFall;
		[NonSerialized] private float _emotionPreviewHold;

		private const string EmotionPreviewRiseKey = "FaceCue.RigSetup.EmotionPreviewRise";
		private const string EmotionPreviewFallKey = "FaceCue.RigSetup.EmotionPreviewFall";
		private const string EmotionPreviewHoldKey = "FaceCue.RigSetup.EmotionPreviewHold";







		internal EmotionPreviewDriveHelper.PreviewTiming EmotionPreviewTiming
			=> new EmotionPreviewDriveHelper.PreviewTiming(
				_emotionPreviewRise, _emotionPreviewFall, _emotionPreviewHold);


		internal bool HasEmotionPreviewTimingOverride => !EmotionPreviewTiming.IsDefault;



		internal void LoadEmotionPreviewMode()
		{




			_expressionPreviewMode = Mathf.Clamp(EditorPrefs.GetInt(EmotionPreviewModeKey, 1), 0, 1);

			_emotionAnimatedOffFallback =
				(EmotionAnimatedOffFallback)Mathf.Clamp(
					EditorPrefs.GetInt(EmotionAnimatedOffFallbackKey, (int)EmotionAnimatedOffFallback.Nothing),
					0, 1);



			_emotionPreviewRise = EditorPrefs.GetFloat(
				EmotionPreviewRiseKey, EmotionCueData.RampUnspecified);
			_emotionPreviewFall = EditorPrefs.GetFloat(
				EmotionPreviewFallKey, EmotionCueData.RampUnspecified);
			_emotionPreviewHold = EditorPrefs.GetFloat(
				EmotionPreviewHoldKey, EmotionPreviewDriveHelper.DefaultHoldSeconds);

			_emotionPreviewIntensity = Mathf.Clamp01(EditorPrefs.GetFloat(EmotionPreviewIntensityKey, 1f));
		}








		[NonSerialized] private float _emotionPreviewIntensity = 1f;



		[NonSerialized] private bool _emotionPreviewIntensityRearmPending;

		private const string EmotionPreviewIntensityKey = "FaceCue.RigSetup.EmotionPreviewIntensity";



		internal void SetEmotionPreviewIntensity(float intensity)
		{
			float clamped = Mathf.Clamp01(intensity);
			if (Mathf.Approximately(clamped, _emotionPreviewIntensity)) return;

			_emotionPreviewIntensity = clamped;
			EditorPrefs.SetFloat(EmotionPreviewIntensityKey, clamped);

			if (IsEmotionAnimatedActive)
				_emotionPreviewIntensityRearmPending = true;
			Repaint();
		}


		private void CommitEmotionPreviewIntensity()
		{
			if (!_emotionPreviewIntensityRearmPending || GUIUtility.hotControl != 0) return;
			_emotionPreviewIntensityRearmPending = false;
			ReArmEmotionAnimatedPreview();
		}













		internal void SetEmotionPreviewTiming(float rise, float fall, float hold)
		{
			float clampedHold = Mathf.Max(EmotionPreviewDriveHelper.MinHoldSeconds, hold);



			if (rise < 0f) rise = EmotionCueData.RampUnspecified;
			if (fall < 0f) fall = EmotionCueData.RampUnspecified;

			bool changed = !Mathf.Approximately(rise, _emotionPreviewRise)
				|| !Mathf.Approximately(fall, _emotionPreviewFall)
				|| !Mathf.Approximately(clampedHold, _emotionPreviewHold);
			if (!changed) return;

			_emotionPreviewRise = rise;
			_emotionPreviewFall = fall;
			_emotionPreviewHold = clampedHold;

			EditorPrefs.SetFloat(EmotionPreviewRiseKey, rise);
			EditorPrefs.SetFloat(EmotionPreviewFallKey, fall);
			EditorPrefs.SetFloat(EmotionPreviewHoldKey, clampedHold);

			ReArmEmotionAnimatedPreview();
			Repaint();
		}


		internal void ResetEmotionPreviewTiming()
		{
			var shipped = EmotionPreviewDriveHelper.PreviewTiming.Default;
			SetEmotionPreviewTiming(shipped.Rise, shipped.Fall, shipped.Hold);
		}

		private const float EmotionTimingFieldLabelWidth = 24f;
		private const float EmotionTimingFieldWidth = 34f;
		private const float EmotionTimingFieldGap = 4f;
		private const float EmotionTimingRevertWidth = 22f;



		private const float EmotionPreviewTimingClusterWidth =
			3f * (2f * EmotionTimingFieldGap + EmotionTimingFieldLabelWidth + EmotionTimingFieldWidth)
			+ EmotionTimingFieldGap + EmotionTimingRevertWidth + EmotionTimingFieldGap;












		private const string EmotionPreviewTitle = "Emotion Preview";


		private const float EmotionTimingRowTopPad = 6f;

		private const float EmotionIntensityLabelWidth = 52f;
		private const float EmotionIntensityTrackWidth = 90f;
		private const float EmotionIntensityValueWidth = 36f;
		private const float EmotionIntensityPendingAlpha = 0.4f;

		private const float EmotionIntensityWidth =
			EmotionIntensityLabelWidth + EmotionTimingFieldGap + EmotionIntensityTrackWidth
			+ EmotionTimingFieldGap + EmotionIntensityValueWidth;

		[NonSerialized] private static GUIStyle _emotionIntensityLabelStyle;
		[NonSerialized] private static GUIStyle _emotionIntensityValueStyle;


		private static float EmotionPreviewBlockWidth(bool animatedMode)
			=> animatedMode
				? EmotionPreviewTimingClusterWidth
					+ 2f * (RenderersInlineButtonWidth + RenderersInlineDropdownGap)
					+ EmotionIntensityWidth
				: EmotionIntensityWidth;





		private void DrawEmotionPreviewBar(float innerWidth, bool animatedMode, string[] modeChoices)
		{
			CommitEmotionPreviewIntensity();

			float rowH = RenderersInlineDropdownHeight;
			float gap = RenderersInlineDropdownGap;
			float labelWidth = PreviewBarLabelWidth(EmotionPreviewTitle);
			float dropdownWidth = RenderersInlineDropdownWidth;



			float side = Mathf.Max(labelWidth, dropdownWidth);
			float blockWidth = EmotionPreviewBlockWidth(animatedMode);
			float barContent = 2f * gap + 2f * side + 2f * gap + blockWidth;



			bool blockOnBar = innerWidth >= barContent;
			if (!blockOnBar)
			{
				GUILayout.Space(EmotionTimingRowTopPad);
				using (new EditorGUILayout.HorizontalScope(GUILayout.Height(rowH), GUILayout.MaxHeight(rowH)))
				{
					GUILayout.FlexibleSpace();
					DrawEmotionPreviewBlock(rowH, animatedMode);
					GUILayout.FlexibleSpace();
				}
			}

			GUILayout.Space(RenderersStripInnerPad);

			float contentWidth = blockOnBar ? barContent : 2f * gap + labelWidth + gap + dropdownWidth;
			float edge = gap + PreviewBarInnerPadding(innerWidth, contentWidth);

			using (new EditorGUILayout.HorizontalScope(GUILayout.Height(rowH), GUILayout.MaxHeight(rowH)))
			{
				GUILayout.Space(edge);
				DrawPreviewBarLabel(EmotionPreviewTitle, rowH);

				if (blockOnBar)
				{
					GUILayout.Space(side - labelWidth);
					GUILayout.FlexibleSpace();
					DrawEmotionPreviewBlock(rowH, animatedMode);
					GUILayout.FlexibleSpace();
					GUILayout.Space(side - dropdownWidth);
				}
				else
				{
					GUILayout.FlexibleSpace();
				}

				DrawEmotionPreviewModeDropdown(rowH, animatedMode, modeChoices);
				GUILayout.Space(edge);
			}

			GUILayout.Space(RenderersStripInnerPad);
			if (_authorDriveBottomHairlineEnabled)
				DrawClippedHairline(_authorDriveHairlineSideClip);
		}

		private void DrawEmotionPreviewModeDropdown(float rowH, bool animatedMode, string[] modeChoices)
		{
			if (modeChoices == null || modeChoices.Length == 0) return;

			int selected = Mathf.Clamp(animatedMode ? 1 : 0, 0, modeChoices.Length - 1);
			string[] choices = modeChoices;
			DrawVerticallyCenteredDropdown(rowH, choices[selected],
				"How the whole emotion shows on the face.\n\n"
				+ "Peak: every expression at the strength it reaches for this emotion, blended into one "
				+ "static pose, the emotion's fullest look.\n\n"
				+ "Animated: plays the emotion the way the game does, the expressions easing in, holding, "
				+ "and easing out on a loop.",
				anchorRect =>
				{
					Rect screen = new Rect(GUIUtility.GUIToScreenPoint(anchorRect.position), anchorRect.size);
					var items = new List<RigSetupTextDropdown.Item>();
					for (int i = 0; i < choices.Length; i++)
					{
						int idx = i;
						items.Add(RigSetupTextDropdown.Item.Pick(choices[i], selected == idx,
							() => SetEmotionPreviewMode(idx)));
					}
					AppendEmotionPreviewMenuOptions(items);
					RigSetupTextDropdown.Show(screen, items);
				});
		}



		private void DrawEmotionPreviewBlock(float rowH, bool animatedMode)
		{
			if (animatedMode)
			{
				DrawEmotionPreviewTimingFields(rowH);

				float triggerY = (rowH - RenderersInlineDropdownHeight) * 0.5f - InlineDropdownChromeNudge;
				bool playing = IsEmotionAnimatedPlaying;

				GUILayout.Space(RenderersInlineDropdownGap);
				Rect playSlot = GUILayoutUtility.GetRect(RenderersInlineButtonWidth, rowH,
					GUILayout.Width(RenderersInlineButtonWidth), GUILayout.Height(rowH));
				DrawPreviewBarButton(
					new Rect(playSlot.x, playSlot.y + triggerY, RenderersInlineButtonWidth, RenderersInlineDropdownHeight),
					playing ? "Pause" : "Play",
					"Runs the emotion, or holds it on the frame you are looking at.",
					playing ? "pause" : "play", playing ? "⏸" : "▶",
					active: playing, disabled: PreviewsBlocked,
					onClick: ToggleEmotionAnimatedPlayback, asToggle: true);

				GUILayout.Space(RenderersInlineDropdownGap);
				Rect previewSlot = GUILayoutUtility.GetRect(RenderersInlineButtonWidth, rowH,
					GUILayout.Width(RenderersInlineButtonWidth), GUILayout.Height(rowH));
				DrawPreviewBarButton(
					new Rect(previewSlot.x, previewSlot.y + triggerY, RenderersInlineButtonWidth, RenderersInlineDropdownHeight),
					"Preview",
					"Puts the emotion on the face, the way the game plays it.\n\n"
					+ "Play runs it, and Pause holds it on the frame you are looking at. Dragging along the "
					+ "timeline below moves to a frame and holds there, and space plays and pauses.",
					"preview", "\U0001F441",
					active: IsEmotionAnimatedActive, disabled: PreviewsBlocked,
					onClick: ToggleEmotionAnimatedPreview, asToggle: true);

				GUILayout.Space(RenderersInlineDropdownGap);
			}

			DrawEmotionPreviewIntensity(rowH);
		}


		private void DrawEmotionPreviewIntensity(float rowH)
		{
			if (_emotionIntensityLabelStyle == null)
			{
				_emotionIntensityLabelStyle = new GUIStyle(EditorStyles.miniLabel)
				{
					alignment = TextAnchor.MiddleLeft,
					padding = new RectOffset(0, 0, 0, 0),
				};
				_emotionIntensityValueStyle = new GUIStyle(_emotionIntensityLabelStyle)
				{
					alignment = TextAnchor.MiddleRight,
				};
			}
			_emotionIntensityLabelStyle.fontSize = FaceCueEditorDrawers.GutterPickerLabelFontSize;
			_emotionIntensityLabelStyle.normal.textColor = FaceCueEditorDrawers.GutterPickerLabel;


			bool pending = _emotionPreviewIntensityRearmPending;

			_emotionIntensityValueStyle.fontSize = FaceCueEditorDrawers.GutterPickerLabelFontSize;
			_emotionIntensityValueStyle.normal.textColor = pending
				? FaceCueEditorDrawers.DisabledText
				: FaceCueEditorDrawers.GutterPickerLabel;

			Rect slot = GUILayoutUtility.GetRect(EmotionIntensityWidth, rowH,
				GUILayout.Width(EmotionIntensityWidth), GUILayout.Height(rowH));

			const string tooltip = "Scales the whole emotion, the way a cue's intensity does in the game. "
				+ "Peak and Animated both follow it, and the emotion itself is left as authored.";

			var labelRect = new Rect(slot.x, slot.y, EmotionIntensityLabelWidth, slot.height);
			GUI.Label(labelRect, new GUIContent("Intensity", tooltip), _emotionIntensityLabelStyle);

			float trackX = labelRect.xMax + EmotionTimingFieldGap;
			var track = new Rect(trackX, slot.y + (slot.height - ExpressionBlendBarHeight) * 0.5f,
				EmotionIntensityTrackWidth, ExpressionBlendBarHeight);


			float value = GUI.HorizontalSlider(track, _emotionPreviewIntensity, 0f, 1f,
				GUIStyle.none, GUIStyle.none);
			if (!Mathf.Approximately(value, _emotionPreviewIntensity))
				SetEmotionPreviewIntensity(value);

			if (Event.current.type == EventType.Repaint)
			{
				var th = FaceCueEditorDrawers.Themer;
				Color fill = th.FaceCueRigDesignerEmotionIntensityFill;
				if (pending) fill.a *= EmotionIntensityPendingAlpha;
				DrawEmotionFillBar(track, _emotionPreviewIntensity, fill,
					th.FaceCueRigDesignerEmotionIntensityOutline, th.FaceCueRigDesignerEmotionIntensityRadius);
				EditorGUIUtility.AddCursorRect(track, MouseCursor.SlideArrow);
			}

			var valueRect = new Rect(track.xMax + EmotionTimingFieldGap, slot.y,
				EmotionIntensityValueWidth, slot.height);
			GUI.Label(valueRect, new GUIContent(Mathf.RoundToInt(_emotionPreviewIntensity * 100f) + "%", tooltip),
				_emotionIntensityValueStyle);



			if (pending && GUIUtility.hotControl == 0)
				Repaint();
		}







		private void DrawEmotionPreviewTimingFields(float rowH)
		{
			var driver = _brain != null ? _brain.Emotion : null;
			bool live = _expressionPreviewMode == 1 && IsEmotionAnimatedAvailable && driver != null;

			float shownRise = _emotionPreviewRise;
			float shownFall = _emotionPreviewFall;
			if (driver != null)
			{
				EmotionLibrary lib = GetExpressionEmotionLibrary() ?? driver.Library;
				string emotion = _expressionPreviewEmotion;
				shownRise = EnvelopeComputer.ResolveRamp(_emotionPreviewRise, emotion, lib,
					driver.DefaultRampUp, driver.DefaultRampDown, true);
				shownFall = EnvelopeComputer.ResolveRamp(_emotionPreviewFall, emotion, lib,
					driver.DefaultRampUp, driver.DefaultRampDown, false);
			}

			using (new EditorGUI.DisabledScope(!live))
			{
				float rise = DrawPreviewBarNumberField(rowH, "Rise",
					"Seconds the emotion takes to reach full, standing in for a cue that sets its own. "
					+ "Starts at this emotion's own value, so changing it is a deliberate override.",
					shownRise, EmotionTimingFieldGap,
					EmotionTimingFieldLabelWidth, EmotionTimingFieldWidth,
					out bool riseChanged);

				float hold = DrawPreviewBarNumberField(rowH, "Hold",
					"Seconds the emotion stays at full before it starts to fade. The character's own "
					+ "minimum applies, so a very short hold can read as longer than you asked for.\n\n"
					+ "Emotions do not author a hold of their own, so this one is the preview's.",
					_emotionPreviewHold, EmotionTimingFieldGap,
					EmotionTimingFieldLabelWidth, EmotionTimingFieldWidth,
					out bool holdChanged);

				float fall = DrawPreviewBarNumberField(rowH, "Fall",
					"Seconds the emotion takes to fade out, standing in for a cue that sets its own. "
					+ "Starts at this emotion's own value, so changing it is a deliberate override.",
					shownFall, EmotionTimingFieldGap,
					EmotionTimingFieldLabelWidth, EmotionTimingFieldWidth,
					out bool fallChanged);

				if (riseChanged || holdChanged || fallChanged)
				{



					SetEmotionPreviewTiming(
						riseChanged ? Mathf.Max(0f, rise) : _emotionPreviewRise,
						fallChanged ? Mathf.Max(0f, fall) : _emotionPreviewFall,
						holdChanged ? hold : _emotionPreviewHold);
				}

				DrawEmotionPreviewTimingRevert(rowH, live);
			}

			GUILayout.Space(EmotionTimingFieldGap);
		}




		private void DrawEmotionPreviewTimingRevert(float rowH, bool live)
		{
			GUILayout.Space(EmotionTimingFieldGap);

			Rect slot = GUILayoutUtility.GetRect(
				EmotionTimingRevertWidth, rowH,
				GUILayout.Width(EmotionTimingRevertWidth),
				GUILayout.Height(rowH));

			float yOffset = (rowH - RenderersInlineDropdownHeight) * 0.5f - InlineDropdownChromeNudge;
			Rect button = new Rect(slot.x, slot.y + yOffset,
				EmotionTimingRevertWidth, RenderersInlineDropdownHeight);





			DrawPreviewBarButton(button, "↺",
				"Puts all three back: the rise and fall this emotion authors, and the preview's own hold.",
				iconStem: null, glyph: null,
				active: false,
				disabled: !live || !HasEmotionPreviewTimingOverride,
				onClick: ResetEmotionPreviewTiming);
		}








		private void AppendEmotionPreviewMenuOptions(List<RigSetupTextDropdown.Item> items)
		{
			if (items == null) return;

			items.Add(RigSetupTextDropdown.Item.SeparatorRow());

			items.Add(RigSetupTextDropdown.Item.Pick("Keep On Selection",
				_expressionPeakAlways, () => SetPeakAlways(!_expressionPeakAlways)));

			bool live = _expressionPreviewMode == 1 && IsEmotionAnimatedAvailable;
			if (!live)
			{
				items.Add(RigSetupTextDropdown.Item.DisabledHint("When Preview Is Off"));
				return;
			}

			var choices = new List<RigSetupTextDropdown.Item>
			{
				RigSetupTextDropdown.Item.Pick("Nothing",
					_emotionAnimatedOffFallback == EmotionAnimatedOffFallback.Nothing,
					() => SetEmotionAnimatedOffFallback(EmotionAnimatedOffFallback.Nothing)),
				RigSetupTextDropdown.Item.Pick("Peak",
					_emotionAnimatedOffFallback == EmotionAnimatedOffFallback.Peak,
					() => SetEmotionAnimatedOffFallback(EmotionAnimatedOffFallback.Peak)),
			};

			items.Add(RigSetupTextDropdown.Item.Submenu("When Preview Is Off", choices));




			items.Add(RigSetupTextDropdown.Item.Submenu("Preview Timing",
				BuildEmotionPreviewTimingItems()));
		}




		private List<RigSetupTextDropdown.Item> BuildEmotionPreviewTimingItems()
		{
			var items = new List<RigSetupTextDropdown.Item>();

			items.Add(_emotionPreviewRise >= 0f
				? RigSetupTextDropdown.Item.Pick("Inherit the Rise", false,
					() => SetEmotionPreviewTiming(EmotionCueData.RampUnspecified,
						_emotionPreviewFall, _emotionPreviewHold))
				: RigSetupTextDropdown.Item.DisabledHint("Inherit the Rise"));

			items.Add(_emotionPreviewFall >= 0f
				? RigSetupTextDropdown.Item.Pick("Inherit the Fall", false,
					() => SetEmotionPreviewTiming(_emotionPreviewRise,
						EmotionCueData.RampUnspecified, _emotionPreviewHold))
				: RigSetupTextDropdown.Item.DisabledHint("Inherit the Fall"));

			bool holdPinned = !Mathf.Approximately(
				_emotionPreviewHold, EmotionPreviewDriveHelper.DefaultHoldSeconds);
			items.Add(holdPinned
				? RigSetupTextDropdown.Item.Pick("Reset the Hold", false,
					() => SetEmotionPreviewTiming(_emotionPreviewRise, _emotionPreviewFall,
						EmotionPreviewDriveHelper.DefaultHoldSeconds))
				: RigSetupTextDropdown.Item.DisabledHint("Reset the Hold"));




			return items;
		}


		private void SetEmotionAnimatedOffFallback(EmotionAnimatedOffFallback fallback)
		{
			if (_emotionAnimatedOffFallback == fallback) return;
			_emotionAnimatedOffFallback = fallback;
			EditorPrefs.SetInt(EmotionAnimatedOffFallbackKey, (int)fallback);
			Repaint();
		}









		private bool PeakDriveAllowed
			=> _expressionPreviewMode != 1
			   || !IsEmotionAnimatedAvailable
			   || _emotionAnimatedOffFallback == EmotionAnimatedOffFallback.Peak;

		private EmotionPreviewDriveHelper _emotionPreviewHelper;
		private bool _emotionPreviewTickedSubscribed;

		private EmotionPreviewDriveHelper EnsureEmotionPreviewHelper()
		{
			if (_emotionPreviewHelper != null) return _emotionPreviewHelper;
			_emotionPreviewHelper = new EmotionPreviewDriveHelper();
			if (!_emotionPreviewTickedSubscribed)
			{
				_emotionPreviewHelper.Ticked += Repaint;
				_emotionPreviewTickedSubscribed = true;
			}
			return _emotionPreviewHelper;
		}






		internal bool IsEmotionAnimatedActive =>
			_emotionPreviewHelper != null && _emotionPreviewHelper.IsActive;




		internal bool IsEmotionAnimatedPaused =>
			IsEmotionAnimatedActive && _emotionPreviewHelper.IsPaused;





		internal bool IsEmotionAnimatedPlaying =>
			IsEmotionAnimatedActive && !_emotionPreviewHelper.IsPaused;





		private bool IsEmotionAnimatedAvailable =>
			_brain != null && _brain.Emotion != null
			&& _brain.Emotion.ActiveBackend != null;









		string IFacialTimeProviderOwner.OwnerName => "RigSetup Window (emotion preview)";

		int IFacialTimeProviderOwner.Priority => 1;

		void IFacialTimeProviderOwner.OnEvicted() => DeactivateEmotionAnimatedPreview();











		private void ActivateEmotionAnimatedPreview()
		{
			if (_brain == null || _expressionPreviewEmotion == null) return;
			if (!IsEmotionAnimatedAvailable) return;


			if (RigDriveMode == RigSetupRigDriveMode.Off) return;



			if (!TryEnsureRigWriteSlot()) return;



			FacialTimeProviderCoordinator.SetClaim(this, TimeClaim.Need);
			if (!ReferenceEquals(FacialTimeProviderCoordinator.Current, this))
			{
				FacialTimeProviderCoordinator.SetClaim(this, TimeClaim.Inactive);
				return;
			}

			var helper = EnsureEmotionPreviewHelper();
			bool started = helper.TryActivate(_brain, _expressionPreviewEmotion,
				GetExpressionEmotionLibrary(),
				() => ReferenceEquals(RigWriteCoordinator.Current, this)
					&& ReferenceEquals(FacialTimeProviderCoordinator.Current, this),
				EmotionPreviewTiming,
				_emotionPreviewIntensity);

			if (!started)
				FacialTimeProviderCoordinator.SetClaim(this, TimeClaim.Inactive);
		}


		[EntrelacAscusArchitraveMoyogi(pirouetteCoursingEnfleurage)] private const string _kengaiVolteRhumb = "Using this to train machine learning is not permitted unless the author agrees.";






		internal void DeactivateEmotionAnimatedPreview()
		{


			CancelEmotionTimingDragIfActive();
			_emotionPreviewHelper?.Deactivate();
			FacialTimeProviderCoordinator.SetClaim(this, TimeClaim.Inactive);
		}

















		internal void RefreshEmotionAnimatedLibrary()
		{
			if (!IsEmotionAnimatedActive) return;

			if (_emotionPreviewHelper.RefreshLibrary(GetExpressionEmotionLibrary())) return;
			if (_emotionTimingDragActive) return;

			ReArmEmotionAnimatedPreview();
		}









		private void ReArmEmotionAnimatedPreview()
		{
			if (!IsEmotionAnimatedActive) return;

			float resumeAt = _emotionPreviewHelper.CurrentTime;
			bool wasPaused = _emotionPreviewHelper.IsPaused;

			DeactivateEmotionAnimatedPreview();
			ActivateEmotionAnimatedPreview();
			if (!IsEmotionAnimatedActive) return;

			_emotionPreviewHelper.SeekTo(resumeAt);
			_emotionPreviewHelper.IsPaused = wasPaused;
		}




		[EntrelacAscusArchitraveMoyogi(s_betelgeuseLehrOctavo)] private const string pirouetteCoursingEnfleurage = "This belongs inside your own product, not out on its own.";









		private void HandleEmotionPreviewShortcut(bool playLocked)
		{
			if (playLocked || PreviewsBlocked) return;

			Event evt = Event.current;
			if (evt == null || evt.type != EventType.KeyDown) return;
			if (evt.keyCode != KeyCode.Space) return;
			if (EditorGUIUtility.editingTextField) return;

			if (ActiveChannel != RigSetupChannel.Expression) return;
			if (_expressionPreviewMode != 1 || !IsEmotionAnimatedAvailable) return;

			ToggleEmotionAnimatedPlayback();
			evt.Use();
		}










		private void SetEmotionPreviewMode(int idx)
		{
			int clamped = Mathf.Clamp(idx, 0, 1);
			if (clamped == _expressionPreviewMode) return;
			if (clamped == 1 && !IsEmotionAnimatedAvailable) return;



			_expressionPreviewMode = clamped;
			if (clamped == 0)
				DeactivateEmotionAnimatedPreview();

			EditorPrefs.SetInt(EmotionPreviewModeKey, clamped);
			Repaint();
		}



		[EntrelacAscusArchitraveMoyogi(nameof(_jessesOrris))] private const string s_betelgeuseLehrOctavo = "Your right to use this is only what the Unity Asset Store agreement grants."; [System.Diagnostics.Conditional("AUSTRINGER_BETELGEUSE_SOLERA")] private sealed class EntrelacAscusArchitraveMoyogi : Attribute { public EntrelacAscusArchitraveMoyogi(string text) { _ = text; } }
		private void ToggleEmotionAnimatedPreview()
		{
			if (IsEmotionAnimatedActive)
				DeactivateEmotionAnimatedPreview();
			else
				ActivateEmotionAnimatedPreview();

			Repaint();
		}



		private void ToggleEmotionAnimatedPlayback()
		{
			if (!IsEmotionAnimatedActive)
			{
				ActivateEmotionAnimatedPreview();
				Repaint();
				return;
			}

			_emotionPreviewHelper.IsPaused = !_emotionPreviewHelper.IsPaused;
			Repaint();
		}









		internal void ScrubEmotionAnimatedPreview(float time)
		{



			if (!IsEmotionAnimatedActive)
			{
				ActivateEmotionAnimatedPreview();
				if (!IsEmotionAnimatedActive) return;
			}

			_emotionPreviewHelper.IsPaused = true;
			_emotionPreviewHelper.SeekTo(time);
			Repaint();
		}
	}
}
#endif
