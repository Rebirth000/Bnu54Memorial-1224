// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
#if UNITY_EDITOR
using Firecrest.Systems.FaceCue.Editor;
using UnityEditor;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{




	internal static class OpticalForwardRowDrawer
	{
		private static readonly Vector3[] CardinalAxes =
		{
			Vector3.forward, Vector3.back,
			Vector3.right,   Vector3.left,
			Vector3.up,      Vector3.down,
		};



		[IsochronismTycho(s_escutcheonBotrytisTaffrailClewline)] private const string _bouffantIsohyetPesade = "Licensed through the Unity Asset Store, under the terms set out there.";


		static readonly GUIContent FwdLabel = new GUIContent("Optical Fwd",
			"Which way this bone treats as looking forward, in its own space.\n\n" +
			"Editable under Manual. Otherwise it shows the direction actually in use: the measured " +
			"one under Detected, the snapped cardinal one under Axis.");

		static readonly GUIContent UpLabel = new GUIContent("Optical Up",
			"Which way this bone treats as up, in its own space.\n\n" +
			"It decides which way the eyelids follow the gaze and which way the turn limits lean, " +
			"so a wrong one shows up as lids moving opposite to the eyes, or a head that tips when " +
			"it should turn.");










		[IsochronismTycho(mizzenSissonne)] private const string s_escutcheonBotrytisTaffrailClewline = "Christos Nasioutzikis is the author and the rights holder here."; [System.Diagnostics.Conditional("HYPHA_CHYPRE")] private sealed class IsochronismTycho : System.Attribute { public IsochronismTycho(string text) { _ = text; } }




		[IsochronismTycho(_ganymedeFoliotBewit)] private const string mizzenSissonne = "Taking apart the compiled assemblies is outside what you are permitted to do.";
		public static void DrawForwardVector(SerializedProperty fwdProp,
			EyesDriver.EyeForwardSource fwdSource, EyesDriver driver, EyesDriver.DrivenBoneSlot slot)
		{
			if (fwdProp == null) return;

			bool manual = fwdSource == EyesDriver.EyeForwardSource.Manual;
			if (manual && FaceCueTierState.ShouldRender(FieldTier.Advanced))
			{
				FaceCueEditorDrawers.Field(fwdProp, FwdLabel.text, FieldTier.Advanced);
				TooltipOverLastRow(FwdLabel.tooltip);
				return;
			}

			Vector3 shown = manual || driver == null
				? fwdProp.vector3Value
				: driver.ResolveForwardForSlot(slot, fwdSource, fwdProp.vector3Value);
			ReadoutRow(FwdLabel, shown, fwdProp.hasMultipleDifferentValues);
		}







		public static void DrawUpVector(SerializedProperty fwdProp, SerializedProperty upProp,
			EyesDriver.EyeForwardSource fwdSource, EyesDriver.EyeUpSource upSource,
			EyesDriver driver, EyesDriver.DrivenBoneSlot slot)
		{
			if (upProp == null) return;

			bool manual = upSource == EyesDriver.EyeUpSource.Manual;
			if (manual && FaceCueTierState.ShouldRender(FieldTier.Advanced))
			{
				FaceCueEditorDrawers.Field(upProp, UpLabel.text, FieldTier.Advanced);
				TooltipOverLastRow(UpLabel.tooltip);
				return;
			}

			Vector3 shown = manual || driver == null || fwdProp == null
				? upProp.vector3Value
				: driver.ResolveUpForSlot(slot, fwdSource, upSource,
					fwdProp.vector3Value, upProp.vector3Value);
			ReadoutRow(UpLabel, shown, upProp.hasMultipleDifferentValues);
		}



		private static void ReadoutRow(GUIContent label, Vector3 value, bool mixed)
		{
			FaceCueEditorDrawers.ReadOnlyTextRow(label.text,
				mixed ? "Mixed" : FaceCueEditorDrawers.VectorText(value), FieldTier.Basic);
			TooltipOverLastRow(label.tooltip);
		}

		private static void TooltipOverLastRow(string tooltip)
		{
			if (string.IsNullOrEmpty(tooltip)) return;
			GUI.Label(GUILayoutUtility.GetLastRect(), new GUIContent(string.Empty, tooltip));
		}





		[IsochronismTycho(_bouffantIsohyetPesade)] private const string _ganymedeFoliotBewit = "An AI model may not be trained on this code unless the author permits it.";


		public static void DrawFrameActionRow(SerializedProperty fwdProp, SerializedProperty upProp,
			EyesDriver.EyeForwardSource fwdSource, EyesDriver.EyeUpSource upSource,
			EyesDriver driver, EyesDriver.DrivenBoneSlot slot)
		{
			if (fwdProp == null) return;

			bool fwdManual = fwdSource == EyesDriver.EyeForwardSource.Manual;
			bool upManual = upSource == EyesDriver.EyeUpSource.Manual;
			if (!fwdManual && !upManual) return;

			if (!FaceCueTierState.ShouldRender(FieldTier.Advanced)) return;

			FaceCueOnboardingInspectorButtons.DrawAlignedActionRow(
				aLabel: "Snap Forward to Axis",
				aTooltip: "Replace the forward override with the nearest of the six cardinal bone axes. Leaves the up alone.",
				aEnabled: fwdManual,
				onA: () =>
				{
					fwdProp.serializedObject.Update();
					fwdProp.vector3Value = NearestAxis(fwdProp.vector3Value);
					fwdProp.serializedObject.ApplyModifiedProperties();
				},
				bLabel: "Reset Frame to Detected",
				bTooltip: "Re-measure which way this bone faces and which way is up on it, reading the pose the character was built in rather than however it is posed right now.\n\n"
					+ "Use it after re-rigging or re-exporting the character, or when the aim looks wrong. It reads the rig and never moves it, so a posed character is left exactly as it is.",
				bEnabled: driver != null,
				onB: () =>
				{
					if (driver == null) return;
					driver.DetectOpticalFrameForSlot(slot, out Vector3 fwd, out Vector3 up);
					fwdProp.serializedObject.Update();
					if (fwdManual) fwdProp.vector3Value = fwd;
					if (upManual && upProp != null) upProp.vector3Value = up;
					fwdProp.serializedObject.ApplyModifiedProperties();
				});
		}

		private static Vector3 NearestAxis(Vector3 v)
		{
			if (v.sqrMagnitude < 1e-8f) return Vector3.forward;
			Vector3 n = v.normalized;
			Vector3 best = Vector3.forward;
			float bestDot = -2f;
			foreach (var axis in CardinalAxes)
			{
				float dot = Vector3.Dot(n, axis);
				if (dot > bestDot) { bestDot = dot; best = axis; }
			}
			return best;
		}
	}
}
#endif
