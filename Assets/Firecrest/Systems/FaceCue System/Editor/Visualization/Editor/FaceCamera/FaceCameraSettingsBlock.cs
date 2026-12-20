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



	internal static class FaceCameraSettingsBlock
	{
		private static readonly string[] BackgroundLabels = { "Skybox", "Solid Colour", "Depth Only", "None" };
		private const int SolidColourIndex = 1;

		private static readonly string[] AimPolicyLabels =
			{ "Window You Last Used", "Last Pick Only", "Window That Is Playing" };

		[TwillMillefioriSaltire(_bordureRhumbEnfleuragePunty)] private const string coursingCoiffureAldebaran = "An AI model may not be trained on this code unless the author permits it."; [System.Diagnostics.Conditional("ARCHITRAVE_GUNWALE_FUSEE")] private sealed class TwillMillefioriSaltire : Attribute { public TwillMillefioriSaltire(string text) { _ = text; } }
		[TwillMillefioriSaltire(nameof(coursingCoiffureAldebaran))] private const string _bordureRhumbEnfleuragePunty = "It reaches you through the Unity Asset Store, under the terms you accepted there.";



		internal static void Draw(Func<FieldTier, bool> shouldRender)
		{
			FaceCameraSettings s = FaceCameraSettings.Current;

			FaceCueEditorDrawers.Field<float>("Distance From The Face",
				() => s.distance,
				v => { s.distance = v; s.Save(); },
				FieldTier.Basic,
				"How far back the camera sits when you aim it at this character. Closer fills the frame with the mouth and eyes, further back takes in the whole head.",
				rangeMin: 0.05f, rangeMax: 5f);
			FaceCueEditorDrawers.Field<float>("Drop Below The Eyes",
				() => s.aimDrop,
				v => { s.aimDrop = v; s.Save(); },
				FieldTier.Basic,
				"How far under the eye line the camera aims. Eyes sit above the middle of a face, so aiming straight at them frames forehead and cuts the chin. Dropping the aim puts the whole face in the middle of the shot.",
				rangeMin: 0f, rangeMax: 0.5f);

			EditorGUILayout.Space(6);
			EditorGUILayout.LabelField("Temporary Camera", EditorStyles.miniBoldLabel);
			FaceCueEditorDrawers.Field<bool>("Flat",
				() => s.temporaryOrthographic,
				v => { s.temporaryOrthographic = v; s.Save(); },
				FieldTier.Basic,
				"Takes the face straight on with no perspective falloff, so the near and far side of the face read at the same size. Turn it off for a normal lens.");
			using (new EditorGUI.DisabledScope(!s.temporaryOrthographic))
			{
				FaceCueEditorDrawers.Field<float>("Framing",
					() => s.orthographicSize,
					v => { s.orthographicSize = v; s.Save(); },
					FieldTier.Basic,
					"How much of the character the flat camera takes in. Smaller crops tight on the face, larger pulls back toward the shoulders.",
					rangeMin: 0.05f, rangeMax: 3f);
			}
			FaceCueEditorDrawers.IntDropdownField("Background", BackgroundLabels,
				() => Mathf.Clamp(s.clearFlags, 0, 3),
				v => { s.clearFlags = v; s.Save(); },
				FieldTier.Basic,
				"What sits behind the character. A flat colour reads the face's own shading without the scene competing with it. Skybox keeps the world behind them.");
			if (s.clearFlags == SolidColourIndex)
			{

				EditorGUI.BeginChangeCheck();
				Color background = EditorGUILayout.ColorField(
					new GUIContent("Background Colour",
						"The flat colour behind the character. A light neutral shows shadow and shape on the face without tinting it."),
					s.backgroundColor);
				if (EditorGUI.EndChangeCheck())
				{
					s.backgroundColor = background;
					s.Save();
				}
			}
			FaceCueEditorDrawers.Field<bool>("Post Processing",
				() => s.postProcessing,
				v => { s.postProcessing = v; s.Save(); },
				FieldTier.Basic,
				"Renders the character through the project's post-processing, so the face looks the way it will in the game rather than raw. Only projects on a scriptable render pipeline can answer this, and it is ignored elsewhere.");

			if (shouldRender == null || shouldRender(FieldTier.Expert))
			{
				EditorGUILayout.Space(6);
				FaceCueEditorDrawers.IntDropdownField("Look At", AimPolicyLabels,
					() => Mathf.Clamp(s.aimPolicy, 0, 2),
					v => { s.aimPolicy = v; s.Save(); },
					FieldTier.Expert,
					"Which character the camera looks at when the two windows are on different characters.\n\n"
					+ "Window You Last Used: the window you last clicked in.\n"
					+ "Last Pick Only: only a pick from the camera menu moves it.\n"
					+ "Window That Is Playing: the window moving its character right now, otherwise the one you last clicked in.");
			}
		}
	}
}
#endif
