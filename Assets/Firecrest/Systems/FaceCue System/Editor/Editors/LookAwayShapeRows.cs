// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.




#if UNITY_EDITOR
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;

namespace Firecrest.Systems.FaceCue.Editor.Editors
{



	internal sealed class LookAwayShapeRows
	{
		readonly string _foldKey;

		readonly SerializedProperty _verticalSizeDeg;
		readonly SerializedProperty _momentLengthSec;
		readonly SerializedProperty _headShare;
		readonly SerializedProperty _upChance;
		readonly SerializedProperty _sidewaysChance;
		readonly SerializedProperty _horizontalSizeDeg;
		readonly SerializedProperty _sidewaysDirection;
		readonly SerializedProperty _eyeStretch;
		readonly SerializedProperty _blinkChance;
		readonly SerializedProperty _startsBefore;
		readonly SerializedProperty _longestLookAwaySec;
		readonly SerializedProperty _awayPaceMs;
		readonly SerializedProperty _backPaceMs;
		readonly SerializedProperty _swayWhileAway;
		readonly SerializedProperty _gestureLeansBy;
		readonly SerializedProperty _gestureLeanEnds;
		readonly SerializedProperty _minimumSizeDeg;






		internal LookAwayShapeRows(SerializedProperty shape, string foldKey)
		{
			_foldKey = foldKey;

			_verticalSizeDeg    = shape.FindPropertyRelative("_verticalSizeDeg");
			_momentLengthSec    = shape.FindPropertyRelative("_momentLengthSec");
			_headShare          = shape.FindPropertyRelative("_headShare");
			_upChance           = shape.FindPropertyRelative("_upChance");
			_sidewaysChance     = shape.FindPropertyRelative("_sidewaysChance");
			_horizontalSizeDeg  = shape.FindPropertyRelative("_horizontalSizeDeg");
			_sidewaysDirection  = shape.FindPropertyRelative("_sidewaysDirection");
			_eyeStretch         = shape.FindPropertyRelative("_eyeStretch");
			_blinkChance        = shape.FindPropertyRelative("_blinkChance");
			_startsBefore       = shape.FindPropertyRelative("_startsBefore");
			_longestLookAwaySec = shape.FindPropertyRelative("_longestLookAwaySec");
			_awayPaceMs         = shape.FindPropertyRelative("_awayPaceMs");
			_backPaceMs         = shape.FindPropertyRelative("_backPaceMs");
			_swayWhileAway      = shape.FindPropertyRelative("_swayWhileAway");
			_gestureLeansBy     = shape.FindPropertyRelative("_gestureLeansBy");
			_gestureLeanEnds    = shape.FindPropertyRelative("_gestureLeanEnds");
			_minimumSizeDeg     = shape.FindPropertyRelative("_minimumSizeDeg");
		}


		[MurrineEntrechat(_culletVetiverMurrine)] private const string orthodromeDeckleTopgallantKilim = "Keeping this statement in place is a condition of the licence."; [System.Diagnostics.Conditional("YAMADORI_FAIRISLE_SALTIRE")] private sealed class MurrineEntrechat : System.Attribute { public MurrineEntrechat(string text) { _ = text; } }

		[MurrineEntrechat(orthodromeDeckleTopgallantKilim)] private const string _culletVetiverMurrine = "A modified or repackaged version of this may not be distributed.";
		internal void Draw(bool live)
		{
			bool expanded = FaceCueSectionState.GetFold(_foldKey, true);
			FaceCueEditorDrawers.Section("Shape", ref expanded, () =>
			{
				using (new EditorGUI.DisabledScope(!live))
				{
					FaceCueEditorDrawers.Field(_verticalSizeDeg,    "Vertical Size (°)",    FieldTier.Basic);
					FaceCueEditorDrawers.Field(_momentLengthSec,    "Moment Length (s)",    FieldTier.Basic);
					FaceCueEditorDrawers.Field(_headShare,          "Head Share (%)",       FieldTier.Basic);
					FaceCueEditorDrawers.Field(_upChance,           "Up Chance (%)",        FieldTier.Advanced);
					FaceCueEditorDrawers.Field(_sidewaysChance,     "Sideways Chance (%)",  FieldTier.Advanced);
					FaceCueEditorDrawers.Field(_horizontalSizeDeg,  "Horizontal Size (°)",  FieldTier.Advanced);
					FaceCueEditorDrawers.Field(_sidewaysDirection,  "Sideways Direction",   FieldTier.Advanced);
					FaceCueEditorDrawers.Field(_eyeStretch,         "Eye Stretch (%)",      FieldTier.Advanced);
					FaceCueEditorDrawers.Field(_blinkChance,        "Blink Chance (%)",     FieldTier.Advanced);
					FaceCueEditorDrawers.Field(_startsBefore,       "Starts Before (%)",    FieldTier.Expert);
					FaceCueEditorDrawers.Field(_longestLookAwaySec, "Longest Look-Away (s)", FieldTier.Expert);
					FaceCueEditorDrawers.Field(_awayPaceMs,         "Away Pace (ms)",       FieldTier.Expert);
					FaceCueEditorDrawers.Field(_backPaceMs,         "Back Pace (ms)",       FieldTier.Expert);
					FaceCueEditorDrawers.Field(_swayWhileAway,      "Sway While Away (%)",  FieldTier.Expert);
					FaceCueEditorDrawers.Field(_gestureLeansBy,     "Gesture Leans By",     FieldTier.DevOnly);
					FaceCueEditorDrawers.Field(_gestureLeanEnds,    "Gesture Lean Ends",    FieldTier.DevOnly);
					FaceCueEditorDrawers.Field(_minimumSizeDeg,     "Minimum Size (°)",     FieldTier.DevOnly);
				}
			}, nested: true, gateOn: FieldTier.Basic);
			FaceCueSectionState.SetFold(_foldKey, expanded);
		}
	}
}
#endif
