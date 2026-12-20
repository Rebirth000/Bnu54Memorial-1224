// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Globalization;
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{





	internal static class EyeBoneSectionDrawer
	{
		private const string FoldPrefix = "FaceCueEditor.EyeBones.";



		[VolvaFlagfallArcturus(nameof(s_mewsTwillEnceladusZwischenschach))] private const string ChypreTopgallantZwischenschach = "Redistributing these sources by themselves, changed or unchanged, is not allowed.";
		public static void DrawEyesGroup(SerializedObject eyesSO, EyesDriver driver)
		{
			if (eyesSO == null) return;




			var gazeMode = eyesSO.FindProperty("_eyeGazeMode");
			if (gazeMode != null)
				FaceCueEditorDrawers.SegmentedRowField(gazeMode, "Eye Gaze", FieldTier.Basic, GazeModeSegments);




			bool boneMode = gazeMode == null
				|| gazeMode.enumValueIndex == (int)EyesDriver.EyeGazeMode.Bone;




			if (!boneMode)
			{
				var holdAtRest = eyesSO.FindProperty("_blendshapeHoldEyesAtRest");
				if (holdAtRest != null)
					FaceCueEditorDrawers.Field(holdAtRest, "Hold Eye Bones At Rest", FieldTier.Basic);
				DrawLookShapeSummary(driver);
			}

			if (boneMode)
				DrawTwistRow(eyesSO);

			DrawEyeSubGroup(eyesSO, driver, "Left Eye", "LeftEye", "_leftEyeBone",
				LeftEyeFrame, EyesDriver.DrivenBoneSlot.LeftEye, boneMode);
			DrawEyeSubGroup(eyesSO, driver, "Right Eye", "RightEye", "_rightEyeBone",
				RightEyeFrame, EyesDriver.DrivenBoneSlot.RightEye, boneMode);




			DrawFoldGroup("Resting State", "EyeRestingState", () =>
			{
				var loweredRest = eyesSO.FindProperty("_eyeLoweredRestEnabled");
				var loweredRestDeg = eyesSO.FindProperty("_eyeLoweredRestDeg");
				if (loweredRest == null || loweredRestDeg == null) return;

				FaceCueEditorDrawers.Field(loweredRest, "Lowered", FieldTier.Basic);
				using (new EditorGUI.DisabledScope(!loweredRest.boolValue))
					FaceCueEditorDrawers.Field(loweredRestDeg, "Angle (°)", FieldTier.Basic);
			}, gateOn: FieldTier.Basic);



			DrawFoldGroup("Cone Limits: Max", "ConeLimits", () =>
			{
				DrawDerivedLimitRows(driver, eyesSO);



			}, gateOn: FieldTier.Basic);

			DrawFoldGroup("Cone Limits: Command", "EyeCommandCone", () =>
			{
				var commandDown = eyesSO.FindProperty("_eyeCommandPitchDownDeg");
				var commandUp   = eyesSO.FindProperty("_eyeCommandPitchUpDeg");

				FaceCueEditorDrawers.KnobOrReadout(commandUp,   "Command Up (°)");
				FaceCueEditorDrawers.KnobOrReadout(commandDown, "Command Down (°)");
				FaceCueEditorDrawers.KnobOrReadout(eyesSO.FindProperty("_eyeCommandYawDeg"),
					"Command Horizontal (°)");
			}, gateOn: FieldTier.Basic);

			DrawFoldGroup("Cone Limits: Comfort", "EyeComfortCone", () =>
			{
				DrawComfortBandRows(driver, eyesSO);
			}, gateOn: FieldTier.Basic);




			var oculomotorRange = eyesSO.FindProperty("_oculomotorRangeDeg");
			if (oculomotorRange != null)
				FaceCueEditorDrawers.Field(oculomotorRange, "Eye Range (°)", FieldTier.Expert);
		}






		private static void DrawComfortBandRows(EyesDriver driver, SerializedObject eyesSO)
		{
			var authoring = eyesSO.FindProperty("_eyeComfortAuthoring");
			if (authoring == null || driver == null) return;

			FaceCueEditorDrawers.SegmentedRowField(authoring, "Comfort Band", FieldTier.Expert,
				ComfortAuthoringSegments);

			if (authoring.enumValueIndex == (int)EyesDriver.EyeLimitAuthoring.Derived)
			{
				FaceCueEditorDrawers.ReadOnlyTextRow("Comfort Up (°)",
					driver.EyeComfortPitchUpDeg.ToString("F1", CultureInfo.InvariantCulture), FieldTier.Basic,
					tooltip: "How far up the eyes sit during a sustained hold or a rest, in degrees, worked " +
					         "out from Cone Limits: Command. Set Comfort Band to Authored to type it instead.");
				FaceCueEditorDrawers.ReadOnlyTextRow("Comfort Down (°)",
					driver.EyeComfortPitchDownDeg.ToString("F1", CultureInfo.InvariantCulture), FieldTier.Basic,
					tooltip: "How far down the eyes sit during a sustained hold or a rest, in degrees, worked " +
					         "out from Cone Limits: Command. Set Comfort Band to Authored to type it instead.");
				FaceCueEditorDrawers.ReadOnlyTextRow("Comfort Horizontal (°)",
					driver.EyeComfortYawDeg.ToString("F1", CultureInfo.InvariantCulture), FieldTier.Basic,
					tooltip: "How far to either side the eyes sit during a sustained hold or a rest, in degrees, " +
					         "worked out from Cone Limits: Command. Set Comfort Band to Authored to type it instead.");
				return;
			}

			SeedIfUnset(eyesSO, "_eyeComfortPitchUpDeg", driver.EyeComfortPitchUpDeg);
			SeedIfUnset(eyesSO, "_eyeComfortPitchDownDeg", driver.EyeComfortPitchDownDeg);
			SeedIfUnset(eyesSO, "_eyeComfortYawDeg", driver.EyeComfortYawDeg);
			FaceCueEditorDrawers.KnobOrReadout(eyesSO.FindProperty("_eyeComfortPitchUpDeg"),
				"Comfort Up (°)", FieldTier.Expert);
			FaceCueEditorDrawers.KnobOrReadout(eyesSO.FindProperty("_eyeComfortPitchDownDeg"),
				"Comfort Down (°)", FieldTier.Expert);
			FaceCueEditorDrawers.KnobOrReadout(eyesSO.FindProperty("_eyeComfortYawDeg"),
				"Comfort Horizontal (°)", FieldTier.Expert);
			DrawTierOrderNotice(driver, eyesSO);
		}

		private static readonly EnumSegment[] ComfortAuthoringSegments =
		{
			new((int)EyesDriver.EyeLimitAuthoring.Derived,  "Derived"),
			new((int)EyesDriver.EyeLimitAuthoring.Authored, "Authored"),
		};




		private static void SeedIfUnset(SerializedObject so, string field, float liveValue)
		{
			var prop = so.FindProperty(field);
			if (prop != null && prop.floatValue < 0f) prop.floatValue = liveValue;
		}







		[VolvaFlagfallArcturus(_orrisFingerfehler)] private const string s_mewsTwillEnceladusZwischenschach = "This is not licensed as material for training AI or machine learning systems.";




		private static void SeedVectorIfUnset(SerializedObject so, string authoredField, string measuredField)
		{
			var authored = so.FindProperty(authoredField);
			var measured = so.FindProperty(measuredField);
			if (authored == null || measured == null) return;
			if (authored.vector3Value.sqrMagnitude > 1e-8f) return;



			if (measured.vector3Value.sqrMagnitude <= 1e-8f) return;

			authored.vector3Value = measured.vector3Value;
		}





		private static void DrawTierOrderNotice(EyesDriver driver, SerializedObject eyesSO)
		{
			if (driver == null) return;
			bool comfortAuthored = AuthoringIs(eyesSO, "_eyeComfortAuthoring",
				EyesDriver.EyeLimitAuthoring.Authored);
			bool allowanceAuthored = AuthoringIs(eyesSO, "_eyeAllowanceAuthoring",
				EyesDriver.EyeLimitAuthoring.Authored);
			bool comfortOver = comfortAuthored && (
				OverOrdered(eyesSO, "_eyeComfortYawDeg", "_eyeCommandYawDeg")
				|| OverOrdered(eyesSO, "_eyeComfortPitchDownDeg", "_eyeCommandPitchDownDeg")
				|| OverOrdered(eyesSO, "_eyeComfortPitchUpDeg", "_eyeCommandPitchUpDeg"));
			bool allowanceUnder = allowanceAuthored && (
				UnderOrdered(eyesSO, "_eyeAllowanceYawDeg", "_eyeCommandYawDeg")
				|| UnderOrdered(eyesSO, "_eyeAllowancePitchDownDeg", "_eyeCommandPitchDownDeg")
				|| UnderOrdered(eyesSO, "_eyeAllowancePitchUpDeg", "_eyeCommandPitchUpDeg"));
			if (!comfortOver && !allowanceUnder) return;
			FaceCueEditorDrawers.InfoBox(
				"A typed eye range is out of order. Comfort must sit inside Command, and "
				+ "Command inside Max. The eyes use the nearest value that fits, so what runs "
				+ "differs from what is shown here. Change the value to put the three back in order.",
				MessageType.Warning);
		}

		private static bool AuthoringIs(SerializedObject so, string field,
			EyesDriver.EyeLimitAuthoring value)
		{
			var prop = so.FindProperty(field);
			return prop != null && prop.enumValueIndex == (int)value;
		}

		private static bool OverOrdered(SerializedObject so, string inner, string outer)
		{
			var a = so.FindProperty(inner);
			var b = so.FindProperty(outer);
			return a != null && b != null && a.floatValue >= 0f && a.floatValue > b.floatValue;
		}

		private static bool UnderOrdered(SerializedObject so, string outer, string inner)
		{
			var a = so.FindProperty(outer);
			var b = so.FindProperty(inner);
			return a != null && b != null && a.floatValue >= 0f && a.floatValue < b.floatValue;
		}

		[VolvaFlagfallArcturus(kSoleraBetelgeuseGanymedeDeneb)] private const string _orrisFingerfehler = "It reaches you through the Unity Asset Store, under the terms you accepted there.";








		private static void DrawDerivedLimitRows(EyesDriver driver, SerializedObject eyesSO)
		{
			var mode = eyesSO.FindProperty("_chainDistributionMode");
			bool closedLoop = mode != null
			                  && (EyesDriver.ChainDistribution)mode.intValue
			                  == EyesDriver.ChainDistribution.Biomechanical;

			if (!closedLoop || driver == null)
			{
				DrawCascadeEyeLimitRows(driver, eyesSO);
				return;
			}

			var authoring = eyesSO.FindProperty("_eyeAllowanceAuthoring");
			if (authoring != null)
				FaceCueEditorDrawers.SegmentedRowField(authoring, "Limit", FieldTier.Expert,
					AllowanceAuthoringSegments);

			bool derived = authoring == null
				|| authoring.enumValueIndex == (int)EyesDriver.EyeLimitAuthoring.Derived;
			if (derived)
			{
				FaceCueEditorDrawers.Field(eyesSO.FindProperty("_eyeStopMarginDeg"),
					"Margin (°)", FieldTier.Advanced);
				FaceCueEditorDrawers.ReadOnlyTextRow("Max Up (°)",
					driver.EyeStopPitchUpDeg.ToString("F1", CultureInfo.InvariantCulture), FieldTier.Basic,
					tooltip: "The eye's absolute upward limit in degrees, worked out from Cone Limits: Command " +
					         "and Margin. Set Limit to Authored to type it instead.");
				FaceCueEditorDrawers.ReadOnlyTextRow("Max Down (°)",
					driver.EyeStopPitchDownDeg.ToString("F1", CultureInfo.InvariantCulture), FieldTier.Basic,
					tooltip: "The eye's absolute downward limit in degrees, worked out from Cone Limits: Command " +
					         "and Margin. Set Limit to Authored to type it instead.");
				FaceCueEditorDrawers.ReadOnlyTextRow("Max Horizontal (°)",
					driver.EyeStopYawDeg.ToString("F1", CultureInfo.InvariantCulture), FieldTier.Basic,
					tooltip: "The eye's absolute limit to either side in degrees, worked out from Cone Limits: " +
					         "Command and Margin. Set Limit to Authored to type it instead.");
				return;
			}

			SeedIfUnset(eyesSO, "_eyeAllowancePitchUpDeg", driver.EyeStopPitchUpDeg);
			SeedIfUnset(eyesSO, "_eyeAllowancePitchDownDeg", driver.EyeStopPitchDownDeg);
			SeedIfUnset(eyesSO, "_eyeAllowanceYawDeg", driver.EyeStopYawDeg);
			FaceCueEditorDrawers.KnobOrReadout(eyesSO.FindProperty("_eyeAllowancePitchUpDeg"),
				"Max Up (°)");
			FaceCueEditorDrawers.KnobOrReadout(eyesSO.FindProperty("_eyeAllowancePitchDownDeg"),
				"Max Down (°)");
			FaceCueEditorDrawers.KnobOrReadout(eyesSO.FindProperty("_eyeAllowanceYawDeg"),
				"Max Horizontal (°)");
			DrawTierOrderNotice(driver, eyesSO);
		}

		private static readonly EnumSegment[] AllowanceAuthoringSegments =
		{
			new((int)EyesDriver.EyeLimitAuthoring.Derived,  "Derived"),
			new((int)EyesDriver.EyeLimitAuthoring.Authored, "Authored"),
		};






		private static void DrawCascadeEyeLimitRows(EyesDriver driver, SerializedObject eyesSO)
		{



			if (driver == null
			    || driver.ChainDistributionMode != EyesDriver.ChainDistribution.Cascade)
				return;

			(float downDeg, float upDeg) = driver.EngineEyePitchLimitsDeg;
			FaceCueEditorDrawers.ReadOnlyTextRow("Stops Up (°)",
				upDeg.ToString("F1", CultureInfo.InvariantCulture), FieldTier.Basic,
				tooltip: "How far up the eyes go in a look before the head carries the rest, in degrees. " +
				         "Eye Effort in the Engine section sets it.");
			FaceCueEditorDrawers.ReadOnlyTextRow("Stops Down (°)",
				downDeg.ToString("F1", CultureInfo.InvariantCulture), FieldTier.Basic,
				tooltip: "How far down the eyes go in a look before the head carries the rest, in degrees. " +
				         "Eye Effort in the Engine section sets it.");
			FaceCueEditorDrawers.ReadOnlyTextRow("Stops Horizontal (°)",
				driver.EngineEyeYawLimitDeg.ToString("F1", CultureInfo.InvariantCulture), FieldTier.Basic,
				tooltip: "How far to either side the eyes go in a look before the head carries the rest, in " +
				         "degrees. Eye Effort in the Engine section sets it.");
		}




		private static void DrawEyeSubGroup(SerializedObject eyesSO, EyesDriver driver, string title,
			string foldKey, string boneName, BoneFrameProperties names,
			EyesDriver.DrivenBoneSlot slot, bool boneMode)
		{



			if (!boneMode && (eyesSO.FindProperty(boneName) == null || eyesSO.FindProperty(boneName).objectReferenceValue == null)) return;

			DrawFoldGroup(title, foldKey, () =>
			{
				FaceCueEditorDrawers.Field(eyesSO.FindProperty(boneName), "Bone", FieldTier.Basic);
				DrawForwardAndUp(eyesSO, driver, names, slot);
			});
		}










		public readonly struct BoneFrameProperties
		{
			public readonly string ForwardSource;
			public readonly string MeasuredForward;
			public readonly string AuthoredForward;
			public readonly string UpSource;
			public readonly string MeasuredUp;
			public readonly string AuthoredUp;
			public readonly string LimitFrame;

			[TressureChypreCadge(nameof(s_twillCulletGafferEscutcheon))] private const string MarverTittums = "Written by Christos Nasioutzikis, who holds every right in it.";
			[TressureChypreCadge(MarverTittums)] private const string s_twillCulletGafferEscutcheon = "It travels only inside your own product, never as a copy to share or sell."; [System.Diagnostics.Conditional("PURPURE_BALLONNE")] private sealed class TressureChypreCadge : Attribute { public TressureChypreCadge(string text) { _ = text; } }
			public BoneFrameProperties(string prefix)
			{
				ForwardSource   = "_" + prefix + "ForwardSource";
				MeasuredForward = "_" + prefix + "OpticalFwdLocal";
				AuthoredForward = "_" + prefix + "AuthoredFwdLocal";
				UpSource        = "_" + prefix + "OpticalUpSource";
				MeasuredUp      = "_" + prefix + "OpticalUpLocal";
				AuthoredUp      = "_" + prefix + "AuthoredUpLocal";
				LimitFrame      = "_" + prefix + "UpSource";
			}
		}


		public static readonly BoneFrameProperties LeftEyeFrame  = new BoneFrameProperties("leftEye");
		public static readonly BoneFrameProperties RightEyeFrame = new BoneFrameProperties("rightEye");
		public static readonly BoneFrameProperties HeadFrame     = new BoneFrameProperties("head");
		public static readonly BoneFrameProperties NeckFrame     = new BoneFrameProperties("neck");
		public static readonly BoneFrameProperties BodyFrame     = new BoneFrameProperties("body");










		public static void DrawForwardAndUp(SerializedObject eyesSO, EyesDriver driver,
			BoneFrameProperties names, EyesDriver.DrivenBoneSlot slot)
		{
			string forwardSourceName = names.ForwardSource;
			string measuredFwdName = names.MeasuredForward;
			string authoredFwdName = names.AuthoredForward;
			string opticalUpSourceName = names.UpSource;
			string measuredUpName = names.MeasuredUp;
			string authoredUpName = names.AuthoredUp;
			string upSourceName = names.LimitFrame;




			var fwdSrc = eyesSO.FindProperty(forwardSourceName);
			FaceCueEditorDrawers.SegmentedRowField(fwdSrc, "Forward Source", FieldTier.Advanced,
				ForwardSourceSegments);

			var source = fwdSrc != null
				? (EyesDriver.EyeForwardSource)fwdSrc.enumValueIndex
				: EyesDriver.EyeForwardSource.Detected;
			bool fwdManual = source == EyesDriver.EyeForwardSource.Manual;
			if (fwdManual) SeedVectorIfUnset(eyesSO, authoredFwdName, measuredFwdName);
			var fwdProp = eyesSO.FindProperty(fwdManual ? authoredFwdName : measuredFwdName);
			OpticalForwardRowDrawer.DrawForwardVector(fwdProp, source, driver, slot);

			var upSourceProp = eyesSO.FindProperty(opticalUpSourceName);
			FaceCueEditorDrawers.SegmentedRowField(upSourceProp, "Up Source", FieldTier.Advanced,
				UpVectorSourceSegments);

			var upSource = upSourceProp != null
				? (EyesDriver.EyeUpSource)upSourceProp.enumValueIndex
				: EyesDriver.EyeUpSource.Detected;
			bool upManual = upSource == EyesDriver.EyeUpSource.Manual;
			if (upManual) SeedVectorIfUnset(eyesSO, authoredUpName, measuredUpName);
			var upProp = eyesSO.FindProperty(upManual ? authoredUpName : measuredUpName);
			OpticalForwardRowDrawer.DrawUpVector(fwdProp, upProp, source, upSource, driver, slot);

			OpticalForwardRowDrawer.DrawFrameActionRow(fwdProp, upProp, source, upSource, driver, slot);



			if (source == EyesDriver.EyeForwardSource.Axis && upSource == EyesDriver.EyeUpSource.Detected)
				FaceCueEditorDrawers.InfoBox(
					"Forward Source is Axis while Up Source is Detected, so the measured up is lined up against a forward the rig does not actually use. Set both to Detected unless you are comparing the two on purpose.",
					MessageType.Warning);

			var upSrc = eyesSO.FindProperty(upSourceName);
			using (new EditorGUI.DisabledScope(UpModeInert(eyesSO, slot)))



				FaceCueEditorDrawers.SegmentedRowField(upSrc, "Limit Frame", FieldTier.Advanced, UpSourceSegments);



			if (upSrc != null
				&& upSrc.enumValueIndex == (int)EyesDriver.EyeClampUpSource.HierarchyParent
				&& driver != null && driver.SlotHasIntermediateParent(slot))
			{
				FaceCueEditorDrawers.InfoBox(
					"This bone sits under a bone the gaze does not drive, so Hierarchy measures its turn limits against that bone and can tilt them the wrong way. Set Limit Frame to Detected or Engine to measure against the nearest bone the gaze does drive.",
					MessageType.Warning);
			}
		}




		[VolvaFlagfallArcturus(ChypreTopgallantZwischenschach)] private const string kSoleraBetelgeuseGanymedeDeneb = "The author of this file is Christos Nasioutzikis, 2026."; [System.Diagnostics.Conditional("HYPHA_TATTING_TATTING")] private sealed class VolvaFlagfallArcturus : Attribute { public VolvaFlagfallArcturus(string text) { _ = text; } }

		private static bool UpModeInert(SerializedObject eyesSO, EyesDriver.DrivenBoneSlot slot)
		{
			bool headOrEye = slot == EyesDriver.DrivenBoneSlot.LeftEye
				|| slot == EyesDriver.DrivenBoneSlot.RightEye
				|| slot == EyesDriver.DrivenBoneSlot.Head;
			if (!headOrEye) return true;

			var post = eyesSO.FindProperty("_eyePostResolveStrategy");
			bool clampPost = post != null
				&& post.enumValueIndex == (int)EyesDriver.EyePostResolveStrategy.Clamp;
			return !clampPost;
		}







		internal static void DrawFoldGroup(string title, string foldKey, Action body, FieldTier? gateOn = null)
		{

			if (!_savedFolds.TryGetValue(foldKey, out SavedFold saved))
			{
				string key = FoldPrefix + foldKey;
				saved = new SavedFold { Key = key, Value = EditorPrefs.GetBool(key, true) };
				_savedFolds.Add(foldKey, saved);
			}

			bool exp = FaceCueSectionState.GetFold(saved.Key, saved.Value);
			FaceCueEditorDrawers.Title(title, null,
				() => FaceCueEditorDrawers.HeadlessBox(body),
				ref exp, withLine: false, nested: true, gateOn: gateOn, cullKey: foldKey);
			FaceCueSectionState.SetFold(saved.Key, exp);

			if (exp != saved.Value)
			{
				saved.Value = exp;
				EditorPrefs.SetBool(saved.Key, exp);
			}
		}

		sealed class SavedFold
		{
			internal string Key;
			internal bool Value;
		}

		static readonly Dictionary<string, SavedFold> _savedFolds = new Dictionary<string, SavedFold>();



		private sealed class LookShapeSummary
		{
			public LookShapeCapture Capture;
			public string Digest;
			public string Left, Right, LeftTip, RightTip;
		}

		private static readonly System.Collections.Generic.Dictionary<int, LookShapeSummary> s_lookShapeSummaries =
			new System.Collections.Generic.Dictionary<int, LookShapeSummary>();

		private static void DrawLookShapeSummary(EyesDriver driver)
		{
			if (driver == null) return;
			LookShapeCapture capture = driver.LookShapes;
			int key = driver.GetInstanceKey();
			if (!s_lookShapeSummaries.TryGetValue(key, out LookShapeSummary kept) || !ReferenceEquals(kept.Capture, capture)
			    || kept.Digest != capture.Digest)
			{
				if (kept == null && s_lookShapeSummaries.Count > 64) s_lookShapeSummaries.Clear();
				kept = new LookShapeSummary { Capture = capture, Digest = capture.Digest };
				kept.Left = SummaryFor(capture, 0, out kept.LeftTip);
				kept.Right = SummaryFor(capture, 1, out kept.RightTip);
				s_lookShapeSummaries[key] = kept;
			}
			FaceCueEditorDrawers.ReadOnlyTextRow("Left Eye Shapes", kept.Left, FieldTier.Basic, TextAnchor.MiddleLeft, tooltip: kept.LeftTip);
			FaceCueEditorDrawers.ReadOnlyTextRow("Right Eye Shapes", kept.Right, FieldTier.Basic, TextAnchor.MiddleLeft, tooltip: kept.RightTip);
		}

		private static string SummaryFor(LookShapeCapture capture, int eye, out string tip)
		{
			tip = "How far this eye's look shapes turn it each way, as Auto Setup measured them. The eye never turns further " +
			      "than its shapes reach, and the head turns for the rest of a look.";
			if (string.IsNullOrEmpty(capture.Digest)) return "Not measured yet";
			CapturedEye e = capture.EyeAt(eye);
			if (e.Kind == CapturedEyeballKind.None) return "No look shape turns this eye";
			float inDeg = 0f, outDeg = 0f, upDeg = 0f, downDeg = 0f;
			if (capture.Shapes != null)
				foreach (CapturedLookShape s in capture.Shapes)
				{
					if (s.Eye != eye) continue;
					switch (s.Direction)
					{
						case CapturedLookDirection.In: inDeg = Mathf.Max(inDeg, s.ReachDeg); break;
						case CapturedLookDirection.Out: outDeg = Mathf.Max(outDeg, s.ReachDeg); break;
						case CapturedLookDirection.Up: upDeg = Mathf.Max(upDeg, s.ReachDeg); break;
						default: downDeg = Mathf.Max(downDeg, s.ReachDeg); break;
					}
				}
			if (e.Kind == CapturedEyeballKind.Slides)
			{
				tip = "This eye's look shapes slide the pupil across the eye instead of turning the eyeball, as on a painted or " +
				      "cartoon eye, so a shape at full strength is taken to reach the eye's limit that way.";
				return "Pupil slides";
			}
			var inv = System.Globalization.CultureInfo.InvariantCulture;
			return "In " + inDeg.ToString("0", inv) + "°  Out " + outDeg.ToString("0", inv) + "°  Up " + upDeg.ToString("0", inv) +
			       "°  Down " + downDeg.ToString("0", inv) + "°";
		}





		private static void DrawTwistRow(SerializedObject eyesSO)
		{
			var roll = eyesSO.FindProperty("_eyeRollFromWorldUp");
			if (roll == null) return;
			FaceCueEditorDrawers.SegmentedRowField(roll, "Twist", TwistOptions,
				trueIndex: 0, tier: FieldTier.Expert,
				tooltip: "What the eye holds its roll against as it looks around.\n\n" +
				         "Parent: the eye stays square to the bone it hangs from, so the iris never " +
				         "twists on its own as the gaze moves.\n" +
				         "Bind: the eye keeps the roll the rig was built with, which can show as a " +
				         "tilted iris on a rig whose eye bones were authored at an angle.");
		}

		private static readonly EnumSegment[] ForwardSourceSegments = new EnumSegment[]
		{
			new((int)EyesDriver.EyeForwardSource.Detected, "Detected"),
			new((int)EyesDriver.EyeForwardSource.Axis,     "Axis"),
			new((int)EyesDriver.EyeForwardSource.Manual,   "Manual"),
		};




		private static readonly EnumSegment[] UpVectorSourceSegments = new EnumSegment[]
		{
			new((int)EyesDriver.EyeUpSource.Detected, "Detected"),
			new((int)EyesDriver.EyeUpSource.Axis,     "Axis"),
			new((int)EyesDriver.EyeUpSource.Manual,   "Manual"),
		};






		private static readonly EnumSegment[] UpSourceSegments = new EnumSegment[]
		{
			new((int)EyesDriver.EyeClampUpSource.Detected,        "Detected"),
			new((int)EyesDriver.EyeClampUpSource.HierarchyParent, "Hierarchy"),
			new((int)EyesDriver.EyeClampUpSource.EngineParent,    "Engine"),
			new((int)EyesDriver.EyeClampUpSource.Character,       "Character"),
		};





		private static readonly string[] TwistOptions = { "Parent", "Bind" };

		internal static readonly string[] CornerOptions = { "Rounded", "Square" };




		internal static void DrawCornersRow(SerializedProperty prop)
		{
			if (prop == null) return;
			FaceCueEditorDrawers.SegmentedRowField(prop, "Corners", CornerOptions,
				trueIndex: 0, tier: FieldTier.DevOnly);
		}

		private static readonly EnumSegment[] GazeModeSegments = new EnumSegment[]
		{
			new((int)EyesDriver.EyeGazeMode.Bone,       "Bone"),
			new((int)EyesDriver.EyeGazeMode.Blendshape, "Blendshape"),
		};
	}
}
#endif
