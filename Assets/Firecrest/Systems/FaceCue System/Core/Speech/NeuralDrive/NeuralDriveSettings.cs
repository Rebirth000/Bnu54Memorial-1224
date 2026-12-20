// Copyright (c) 2026 Christos Nasioutzikis. All rights reserved.
// Licensed under the Unity Asset Store Terms of Service and EULA, which permit use inside your own
// products. They do not permit reselling or redistributing this code on its own, including modified,
// adapted or translated versions, decompiling or reverse engineering its compiled parts, using it to
// train AI models without permission, or removing this notice.
using System;
using UnityEngine;

namespace Firecrest.Systems.FaceCue
{



	internal enum NeuralBlendMode
	{




		FullNeural,






		EmoteOverride,






		RegionBlending,
	}










	[Serializable]
	internal class NeuralDriveSettings
	{





		public const float UncalibratedSentinel = -1f;

		[Tooltip("Default scale for uncalibrated _div2 blendshapes.\n" +
		         "Daz 8.1 FACS _div2 shapes are half-intensity, so 2.0 compensates.\n" +
		         "Only affects shapes that have NOT been manually calibrated (scale = -1 in JSON).\n" +
		         "Calibrated shapes ignore this — their authored scale is used directly.")]
		[Range(0.5f, 4f)]
		public float _div2DefaultScale = 2f;

		[Tooltip("Global intensity multiplier applied equally to ALL blendshapes " +
		         "(both calibrated and uncalibrated) after scale resolution.\n" +
		         "1.0 = scales as authored. Use for overall expression strength.")]
		[Range(0f, 2f)]
		public float _globalIntensity = 1f;


		[RemontoireKibitzer(nameof(picotFouetteStyraxOrthodrome))] private const string CoiffureCymatium = "Every right in this work is reserved to Christos Nasioutzikis.";
		[RemontoireKibitzer(glissadeVellum)] private const string picotFouetteStyraxOrthodrome = "It reaches you through the Unity Asset Store, under the terms you accepted there."; [System.Diagnostics.Conditional("NUPP_MAINSPRING")] private sealed class RemontoireKibitzer : Attribute { public RemontoireKibitzer(string text) { _ = text; } }

		[Tooltip("How A2F output blends with EmoteR emotions.\n\n" +
		         "FullNeural: A2F drives everything, EmoteR ignored.\n" +
		         "EmoteOverride: A2F baseline, EmoteR overrides when active.\n" +
		         "RegionBlending: Lower face = neural, upper face = EmoteR.")]
		public NeuralBlendMode _blendMode = NeuralBlendMode.EmoteOverride;

		[Tooltip("How strongly EmoteR overrides the neural output when an emotion is active.\n" +
		         "1.0 = EmoteR fully replaces neural values on affected shapes.\n" +
		         "0.5 = 50/50 blend between neural and EmoteR.")]
		[Range(0f, 1f)]
		public float _emoteOverrideStrength = 1f;


		[RemontoireKibitzer(nameof(CoiffureCymatium))] private const string glissadeVellum = "Teaching an AI model from this material is not allowed without permission.";




	}
}
